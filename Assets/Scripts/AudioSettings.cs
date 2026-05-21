using UnityEngine;

/// <summary>Persists and applies global music volume via PlayerPrefs.</summary>
public static class AudioSettings
{
    public const string VolumeKey = "MusicVolume";
    public const float DefaultVolume = 0.4f;

    /// <summary>Returns the saved music volume, or the default if none is stored.</summary>
    public static float GetVolume()
    {
        return PlayerPrefs.GetFloat(VolumeKey, DefaultVolume);
    }

    /// <summary>Saves volume and applies it to the active music manager.</summary>
    public static void SetVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(VolumeKey, volume);
        PlayerPrefs.Save();

        if (MusicManager.Instance != null)
            MusicManager.Instance.SetVolume(volume);
    }

    /// <summary>Applies the saved volume to MusicManager when it exists.</summary>
    public static void ApplyToMusicManager()
    {
        if (MusicManager.Instance != null)
            MusicManager.Instance.SetVolume(GetVolume());
    }
}
