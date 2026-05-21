using UnityEngine;

/// <summary>Opens the pause menu when the player presses Escape during a level.</summary>
public class LevelEscapeInput : MonoBehaviour
{
    [SerializeField] private KeyCode _menuKey = KeyCode.Escape;

    /// <summary>Opens the pause menu and remembers the current level.</summary>
    void Update()
    {
        if (!Input.GetKeyDown(_menuKey)) return;
        PauseNavigation.OpenMenuFromLevel();
    }
}
