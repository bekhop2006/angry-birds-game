using UnityEngine;

/// <summary>Applies day or night look to the background sprite and camera.</summary>
public class SkyController : MonoBehaviour
{
    private static Sprite _daySprite;

    private static readonly Color DayCameraColor = new Color(0.19f, 0.30f, 0.47f, 0f);
    private static readonly Color NightCameraColor = new Color(0.08f, 0.10f, 0.22f, 0f);
    private static readonly Color DayBackgroundTint = Color.white;
    // Same art as day; blue tint keeps hills/clouds visible at night.
    private static readonly Color NightBackgroundTint = new Color(0.55f, 0.62f, 0.88f, 1f);

    /// <summary>Loads the day background sprite from Resources once.</summary>
    private static void EnsureSpritesLoaded()
    {
        if (_daySprite == null)
        {
            _daySprite = Resources.Load<Sprite>("Sky/day_original");
            if (_daySprite == null)
                _daySprite = Resources.Load<Sprite>("Sky/day");
        }
    }

    /// <summary>Subscribes to theme changes when enabled.</summary>
    void OnEnable()
    {
        VisualThemeSettings.OnNightModeChanged += ApplyTheme;
    }

    /// <summary>Unsubscribes from theme changes when disabled.</summary>
    void OnDisable()
    {
        VisualThemeSettings.OnNightModeChanged -= ApplyTheme;
    }

    /// <summary>Applies the saved theme when the scene loads.</summary>
    void Start()
    {
        ApplyTheme(VisualThemeSettings.IsNight());
    }

    /// <summary>Applies the current saved theme (for menu or gameplay).</summary>
    public static void ApplyCurrentTheme()
    {
        ApplyTheme(VisualThemeSettings.IsNight());
    }

    /// <summary>Uses the same background art; night applies a dark blue tint instead of another sprite.</summary>
    public static void ApplyTheme(bool isNight)
    {
        EnsureSpritesLoaded();

        SpriteRenderer background = FindBackgroundRenderer();
        if (background != null)
        {
            if (_daySprite != null)
                background.sprite = _daySprite;
            background.color = isNight ? NightBackgroundTint : DayBackgroundTint;
        }

        Camera camera = Camera.main;
        if (camera != null)
        {
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = isNight ? NightCameraColor : DayCameraColor;
        }
    }

    /// <summary>Finds the environment background sprite in the active scene.</summary>
    private static SpriteRenderer FindBackgroundRenderer()
    {
        GameObject backgroundObject = GameObject.Find("Background");
        if (backgroundObject == null) return null;
        return backgroundObject.GetComponent<SpriteRenderer>();
    }
}
