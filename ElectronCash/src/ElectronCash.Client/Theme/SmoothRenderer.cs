using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace ElectronCash.Client.Theming;

/// <summary>
/// Суперсэмплинг для GDI+-рисования.
///
/// Под Wine GDI+ перестаёт сглаживать всё: и контуры (<c>SmoothingMode</c>),
/// и заливки, и даже интерполяцию изображений при масштабировании. Поэтому
/// скруглённые углы, эллипсы и дуги выходят «ступеньками».
///
/// Решение: рисуем фигуру в увеличенном виде, затем усредняем пиксели вручную
/// (<see cref="Downsample"/>) с учётом альфы, а готовый маленький Bitmap
/// накладываем 1:1 через <c>DrawImageUnscaled</c>.
///
/// Производительность: дорогая отрисовка выполняется один раз, результат
/// кэшируется вызывающей стороной (см. <see cref="ThemeCaches"/>). Само
/// рисование ускорено (<see cref="Factor"/> = 4, unsafe downsample).
/// </summary>
internal static class SmoothRenderer
{
    /// <summary>Во сколько раз рендерим крупнее перед усреднением.</summary>
    public const int Factor = 4;

    /// <summary>
    /// Рисует в bitmap размера width×height с логическими координатами
    /// (0..width, 0..height). Фон прозрачный. Возвращает сглаженный
    /// Bitmap width×height (Format32bppArgb) — владение у вызывающего.
    /// </summary>
    public static Bitmap Render(int width, int height, Action<Graphics> drawLogical)
    {
        int w = Math.Max(1, width);
        int h = Math.Max(1, height);
        int hiW = w * Factor;
        int hiH = h * Factor;

        using var big = new Bitmap(hiW, hiH, PixelFormat.Format32bppArgb);
        using (var sg = Graphics.FromImage(big))
        {
            sg.Clear(Color.Transparent);
            sg.SmoothingMode = SmoothingMode.AntiAlias; // под Wine игнорируется
            sg.PixelOffsetMode = PixelOffsetMode.HighQuality;
            sg.ScaleTransform(Factor, Factor);
            drawLogical(sg);
        }

        return Downsample(big, Factor);
    }

    /// <summary>
    /// Усреднение блоков factor×factor с корректной работой с прозрачностью
    /// (пре-умноженное суммирование). Быстрый unsafe-вариант.
    /// </summary>
    public static unsafe Bitmap Downsample(Bitmap src, int factor)
    {
        int w = Math.Max(1, src.Width / factor);
        int h = Math.Max(1, src.Height / factor);
        var dst = new Bitmap(w, h, PixelFormat.Format32bppArgb);

        var srcData = src.LockBits(new Rectangle(0, 0, src.Width, src.Height),
            ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        var dstData = dst.LockBits(new Rectangle(0, 0, w, h),
            ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

        try
        {
            byte* srcBase = (byte*)srcData.Scan0;
            byte* dstBase = (byte*)dstData.Scan0;
            int srcStride = srcData.Stride;
            int dstStride = dstData.Stride;
            int n = factor * factor;

            for (int y = 0; y < h; y++)
            {
                byte* dRow = dstBase + y * dstStride;
                for (int x = 0; x < w; x++)
                {
                    long sumA = 0, sumB = 0, sumG = 0, sumR = 0;
                    int bx = x * factor;
                    for (int yy = 0; yy < factor; yy++)
                    {
                        byte* sRow = srcBase + (y * factor + yy) * srcStride + bx * 4;
                        for (int xx = 0; xx < factor; xx++)
                        {
                            byte a = sRow[3];
                            sumA += a;
                            sumB += (long)sRow[0] * a;
                            sumG += (long)sRow[1] * a;
                            sumR += (long)sRow[2] * a;
                            sRow += 4;
                        }
                    }

                    byte* d = dRow + x * 4;
                    d[3] = (byte)(sumA / n);
                    if (sumA > 0)
                    {
                        d[0] = (byte)(sumB / sumA);
                        d[1] = (byte)(sumG / sumA);
                        d[2] = (byte)(sumR / sumA);
                    }
                    else
                    {
                        d[0] = d[1] = d[2] = 0;
                    }
                }
            }
        }
        finally
        {
            src.UnlockBits(srcData);
            dst.UnlockBits(dstData);
        }

        return dst;
    }

    /// <summary>
    /// Накладывает готовый сглаженный Bitmap в точку 1:1, не давая GDI+
    /// масштабировать (иначе под Wine появятся артефакты).
    /// </summary>
    public static void Blit(Graphics g, Bitmap bitmap, int x, int y)
    {
        var state = g.Save();
        try
        {
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.SmoothingMode = SmoothingMode.None;
            g.CompositingMode = CompositingMode.SourceOver;
            g.DrawImageUnscaled(bitmap, x, y);
        }
        finally
        {
            g.Restore(state);
        }
    }
}