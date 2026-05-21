using System;
using UnityEngine;

/// <summary>Day/night sky preference stored in PlayerPrefs.</summary>
public static class VisualThemeSettings
{
    public const string ThemeKey = "SkyTheme";
    public const int DayValue = 0;
    public const int NightValue = 1;

    public static event Action<bool> OnNightModeChanged = delegate { };

    /// <summary>Returns true when night sky is selected.</summary>
    public static bool IsNight()
    {
        return PlayerPrefs.GetInt(ThemeKey, DayValue) == NightValue;
    }

    /// <summary>Saves day or night mode and notifies listeners.</summary>
    public static void SetNightMode(bool isNight)
    {
        PlayerPrefs.SetInt(ThemeKey, isNight ? NightValue : DayValue);
        PlayerPrefs.Save();
        OnNightModeChanged(isNight);
    }
}
