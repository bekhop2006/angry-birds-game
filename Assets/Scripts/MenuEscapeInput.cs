using UnityEngine;

/// <summary>Resumes the previous level when Escape is pressed in the pause menu.</summary>
public class MenuEscapeInput : MonoBehaviour
{
    [SerializeField] private KeyCode _resumeKey = KeyCode.Escape;

    /// <summary>Returns to the saved level scene on Escape.</summary>
    void Update()
    {
        if (!Input.GetKeyDown(_resumeKey)) return;
        PauseNavigation.TryResumePreviousLevel();
    }
}
