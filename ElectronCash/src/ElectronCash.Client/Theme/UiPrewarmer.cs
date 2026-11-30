using System.Drawing;
using System.Threading;

namespace ElectronCash.Client.Theming;

/// <summary>
/// Заранее заполняет кэши сглаженных элементов (иконки, скругления, тени),
/// чтобы пользователь не ждал первого рендера экрана.
///
/// На слабом железе (а касса — именно такое) холодный рендер даже одной
/// главной заметен. Поэтому весь набор прогревается в фоне, как только
/// приложение запускается и до того, как пользователь откроет окно.
///
/// <see cref="Core"/> — быстрый необходимый минимум (иконки интерфейса),
/// который выполняется сразу и синхронно. <see cref="WarmAll"/> — полный
/// прогрев (все иконки × типовые размеры/цвета, скругления, тени) —
/// в фоновом потоке с низким приоритетом, чтобы не мешать старту.
/// </summary>
public static class UiPrewarmer
{
    private static bool _coreDone;
    private static bool _warmStarted;
    private static readonly object Gate = new();

    // Типовые цвета интерфейса для иконок (акцент/основной/вторичный/опасность).
    private static readonly Color[] IconColors =
    {
        Theme.Accent,
        Theme.TextPrimary,
        Theme.TextSecondary,
        Theme.TextMuted,
        Theme.Danger
    };

    // Размеры иконок, которые реально встречаются в контролах.
    private static readonly int[] IconSizes = { 16, 20, 24, 32, 40, 44, 48, 56 };

    /// <summary>
    /// Иконки первого экрана (окно входа + кнопки заголовка + тосты).
    /// Именно они нужны на самом первом кадре — прогреваем их синхронно.
    /// </summary>
    private static readonly string[] CoreIcons =
    {
        "user", "lock", "eye", "eye-off", "shield-check",
        "x", "square", "minus", "copy", "check"
    };

    /// <summary>Размеры, встречающиеся на первом экране.</summary>
    private static readonly int[] CoreSizes = { 20, 24, 32 };

    // Цвета первого экрана: поля (приглушённый/акцент), кнопка (основной/фон).
    private static readonly Color[] CoreColors =
    {
        Theme.TextMuted, Theme.Accent, Theme.TextSecondary, Theme.Background
    };

    /// <summary>Синхронно прогревает критичный минимум (вызывать на старте).</summary>
    public static void Core()
    {
        lock (Gate)
        {
            if (_coreDone) return;
            _coreDone = true;
        }

        try
        {
            // Только то, что реально на первом кадре: иконки входа + заголовка.
            foreach (var name in CoreIcons)
                foreach (var size in CoreSizes)
                    foreach (var color in CoreColors)
                        IconPainter.Prerender(name, size, color);

            // Окно входа: поле (240×44), логотип-круг (80×80, r=40),
            // кнопки. Немного — укладываемся в десятки миллисекунд.
            using var bmp = new Bitmap(1, 1);
            using var g = Graphics.FromImage(bmp);
            Theme.FillRoundedRect(g, new Rectangle(0, 0, 240, 44), 8, Theme.Surface);
            Theme.FillRoundedRect(g, new Rectangle(0, 0, 240, 44), 8, Theme.SurfaceElevated);
            Theme.FillRoundedRect(g, new Rectangle(0, 0, 80, 80), 40, Theme.Accent, Theme.Info, vertical: true);
            Theme.FillRoundedRect(g, new Rectangle(0, 0, 240, 44), 8, Theme.Accent);
            Theme.DrawRoundedBorder(g, new Rectangle(0, 0, 240, 44), 8, Theme.Border, 1f);
        }
        catch
        {
            // Не критично: если что-то не прогрелось — дорисуется по требованию.
        }
    }

    /// <summary>
    /// Полный прогрев в фоне: все иконки × размеры × цвета, все типовые
    /// скругления и тени. Запускать один раз после показа первого экрана.
    /// </summary>
    public static void WarmAll()
    {
        lock (Gate)
        {
            if (_warmStarted) return;
            _warmStarted = true;
        }

        var thread = new Thread(() =>
        {
            try
            {
                Core(); // на случай, если ещё не прогрето

                foreach (var name in IconPainter.AllIconNames)
                    foreach (var size in IconSizes)
                        foreach (var color in IconColors)
                            IconPainter.Prerender(name, size, color);

                WarmRounded();
                WarmShadows();
            }
            catch
            {
                // Фон — ошибки не должны ничего ломать.
            }
        })
        {
            IsBackground = true,
            Priority = ThreadPriority.BelowNormal,
            Name = "UiPrewarmer"
        };
        thread.Start();
    }

    /// <summary>Частые размеры/радиусы скруглений (кнопка, поле, карточка, чип).</summary>
    private static void WarmRounded()
    {
        // (ширина, высота, радиус) типовых элементов.
        var shapes = new (int W, int H, int R)[]
        {
            (140, 40, 8), (160, 40, 8), (36, 36, 6),     // кнопки
            (240, 44, 8), (362, 44, 8),                   // поля ввода / поиск
            (240, 320, 12), (220, 300, 12),               // плитка товара
            (180, 100, 12),                               // StatCard
            (120, 34, 17), (100, 34, 17),                 // чип
            (240, 44, 6), (420, 64, 8),                   // строки/элементы
        };

        var fills = new[] { Theme.Surface, Theme.SurfaceElevated, Theme.Accent, Theme.SurfaceHover };
        var borders = new[] { Theme.Border, Theme.Accent, Theme.Danger };

        using var bmp = new Bitmap(1, 1);
        using var g = Graphics.FromImage(bmp);

        foreach (var (w, h, r) in shapes)
        {
            foreach (var fill in fills)
                Theme.FillRoundedRect(g, new Rectangle(0, 0, w, h), r, fill);
            foreach (var border in borders)
                Theme.DrawRoundedBorder(g, new Rectangle(0, 0, w, h), r, border, 1f);
        }
    }

    private static void WarmShadows()
    {
        using var bmp = new Bitmap(1, 1);
        using var g = Graphics.FromImage(bmp);
        foreach (var (w, h) in new[] { (240, 320), (180, 100), (420, 64) })
            Theme.DrawShadow(g, new Rectangle(0, 0, w, h));
    }
}