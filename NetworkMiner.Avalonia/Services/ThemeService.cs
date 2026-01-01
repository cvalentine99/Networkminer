using System;
using Avalonia;
using Avalonia.Styling;

namespace NetworkMiner.Services;

public static class ThemeService
{
    public static event EventHandler<string>? ThemeChanged;

    /// <summary>
    /// Gets the current theme mode from settings
    /// </summary>
    public static string CurrentTheme => AppSettings.Instance.ThemeMode;

    /// <summary>
    /// Applies the saved theme from settings
    /// </summary>
    public static void ApplySavedTheme()
    {
        SetTheme(AppSettings.Instance.ThemeMode, saveToSettings: false);
    }

    /// <summary>
    /// Sets the application theme
    /// </summary>
    /// <param name="mode">"System", "Light", or "Dark"</param>
    /// <param name="saveToSettings">Whether to persist to settings</param>
    public static void SetTheme(string mode, bool saveToSettings = true)
    {
        if (Application.Current == null)
            return;

        Application.Current.RequestedThemeVariant = mode switch
        {
            "Dark" => ThemeVariant.Dark,
            "Light" => ThemeVariant.Light,
            _ => ThemeVariant.Default // "System" - follows OS theme
        };

        if (saveToSettings)
        {
            AppSettings.Instance.ThemeMode = mode;
            AppSettings.Instance.Save();
        }

        ThemeChanged?.Invoke(null, mode);
    }

    /// <summary>
    /// Cycles through themes: System -> Light -> Dark -> System
    /// </summary>
    public static void CycleTheme()
    {
        var next = CurrentTheme switch
        {
            "System" => "Light",
            "Light" => "Dark",
            "Dark" => "System",
            _ => "System"
        };
        SetTheme(next);
    }

    /// <summary>
    /// Gets the display name for the current theme
    /// </summary>
    public static string GetThemeDisplayName(string mode) => mode switch
    {
        "Dark" => "Dark",
        "Light" => "Light",
        _ => "System (Auto)"
    };

    /// <summary>
    /// Checks if dark mode is currently active (considering system theme)
    /// </summary>
    public static bool IsDarkModeActive
    {
        get
        {
            if (Application.Current == null)
                return false;

            return Application.Current.ActualThemeVariant == ThemeVariant.Dark;
        }
    }
}
