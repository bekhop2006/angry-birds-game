using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Tracks which level to return to when leaving pause menu with Escape.</summary>
public static class PauseNavigation
{
    public const string PreviousSceneKey = "PausePreviousScene";
    public const string MenuSceneName = "Menu";

    /// <summary>Saves the active level and opens the menu (pause).</summary>
    public static void OpenMenuFromLevel()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene != MenuSceneName)
            PlayerPrefs.SetString(PreviousSceneKey, currentScene);

        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(MenuSceneName);
    }

    /// <summary>Loads the saved level if the player opened the menu from gameplay.</summary>
    public static bool TryResumePreviousLevel()
    {
        if (!PlayerPrefs.HasKey(PreviousSceneKey)) return false;

        string previousScene = PlayerPrefs.GetString(PreviousSceneKey);
        if (string.IsNullOrEmpty(previousScene) || previousScene == MenuSceneName)
            return false;

        PlayerPrefs.DeleteKey(PreviousSceneKey);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(previousScene);
        return true;
    }

    /// <summary>Clears saved level so ESC in the menu does not return to an old scene.</summary>
    public static void ClearReturnScene()
    {
        PlayerPrefs.DeleteKey(PreviousSceneKey);
        PlayerPrefs.Save();
    }

    /// <summary>Returns true if Escape can resume a paused level.</summary>
    public static bool CanResume()
    {
        if (!PlayerPrefs.HasKey(PreviousSceneKey)) return false;

        string previousScene = PlayerPrefs.GetString(PreviousSceneKey);
        return !string.IsNullOrEmpty(previousScene) && previousScene != MenuSceneName;
    }
}
