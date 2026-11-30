using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace ElectronCash.Client.Theming;

/// <summary>
/// Включает нормальное сглаживание системного текста (ClearType).
///
/// Под Wine в реестре префикса часто лежит битое значение
/// <c>FontSmoothingGamma = 0</c>. GDI+ (отрисовка в Bitmap) его игнорирует и
/// сглаживает текст, а вот GDI — которым Windows Forms рисует Label, кнопки,
/// DataGridView и т.п. — значение читает. При gamma = 0 сглаживание фактически
/// отключается, и текст выглядит рваными «пиксельными» буквами.
///
/// Правильное значение gamma — около 1400 (0x578), тип — ClearType (2).
/// Метод безопасен: на настоящей Windows значения уже корректны, запись
/// перезапишет их теми же числами; любые ошибки игнорируются.
/// </summary>
internal static class FontSmoothing
{
    private const string DesktopKey = @"Control Panel\Desktop";

    /// <summary>Применяет корректные настройки сглаживания текста.</summary>
    public static void Enable()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(DesktopKey, writable: true);
            if (key == null) return;

            SetIfNeeded(key, "FontSmoothing", "2");            // включено
            SetIfNeeded(key, "FontSmoothingType", 2);          // ClearType
            SetIntIfInvalid(key, "FontSmoothingGamma", 1400);  // валидная гамма
            SetIfNeeded(key, "FontSmoothingOrientation", 1);   // RGB
        }
        catch
        {
            // Реестр недоступен — не критично, продолжаем работу.
        }
    }

    private static void SetIfNeeded(RegistryKey key, string name, string value)
    {
        try
        {
            if (key.GetValue(name)?.ToString() != value)
                key.SetValue(name, value, RegistryValueKind.String);
        }
        catch { }
    }

    private static void SetIfNeeded(RegistryKey key, string name, int value)
    {
        try
        {
            if (key.GetValue(name) is not int current || current != value)
                key.SetValue(name, value, RegistryValueKind.DWord);
        }
        catch { }
    }

    /// <summary>Гамма должна быть в разумных пределах; 0 — битое значение Wine.</summary>
    private static void SetIntIfInvalid(RegistryKey key, string name, int fallback)
    {
        try
        {
            int current = key.GetValue(name) is int v ? v : 0;
            if (current <= 0 || current > 3000)
                key.SetValue(name, fallback, RegistryValueKind.DWord);
        }
        catch { }
    }
}