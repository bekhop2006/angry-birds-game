using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Builds the main menu UI with level buttons and a music volume slider.</summary>
public class MenuUI : MonoBehaviour
{
    [SerializeField] private string _level1SceneName = "Level1";
    [SerializeField] private string _level2SceneName = "Level2";

    private Slider _volumeSlider;
    private Text _volumeValueText;

    /// <summary>Creates menu UI and starts background music.</summary>
    void Start()
    {
        EnsureEventSystem();
        EnsureMusicManager();
        EnsureMenuEscapeInput();
        BuildMenuUI();
        AudioSettings.ApplyToMusicManager();
    }

    /// <summary>Adds Escape-to-resume handling when the menu was opened from a level.</summary>
    private void EnsureMenuEscapeInput()
    {
        if (GetComponent<MenuEscapeInput>() == null)
            gameObject.AddComponent<MenuEscapeInput>();
    }

    /// <summary>Creates EventSystem if the scene does not already have one.</summary>
    private void EnsureEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null) return;

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<StandaloneInputModule>();
    }

    /// <summary>Creates a persistent music manager for the menu and gameplay scenes.</summary>
    private void EnsureMusicManager()
    {
        if (MusicManager.Instance != null) return;

        GameObject musicObject = new GameObject("MusicManager");
        musicObject.AddComponent<MusicManager>();
    }

    /// <summary>Builds title, level buttons, and volume controls on a screen-space canvas.</summary>
    private void BuildMenuUI()
    {
        GameObject canvasObject = new GameObject("MenuCanvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(800, 600);
        canvasObject.AddComponent<GraphicRaycaster>();

        RectTransform root = canvasObject.GetComponent<RectTransform>();

        CreateTitle(root, "Angry Birds");
        CreateButton(root, "Уровень 1", new Vector2(0, 80), () => LoadLevel(_level1SceneName));
        CreateButton(root, "Уровень 2", new Vector2(0, 20), () => LoadLevel(_level2SceneName));
        CreateVolumeControls(root);
        CreateDayNightControls(root);
        if (PauseNavigation.CanResume())
            CreateResumeHint(root);
        SkyController.ApplyCurrentTheme();
    }

    /// <summary>Shows a hint that Escape returns to the paused level.</summary>
    private void CreateResumeHint(RectTransform parent)
    {
        GameObject hintObject = CreateUiObject("ResumeHint", parent);
        RectTransform rect = hintObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(500, 30);
        rect.anchoredPosition = new Vector2(0, -220);

        Text hint = hintObject.AddComponent<Text>();
        hint.text = "ESC — продолжить игру";
        hint.font = GetMenuFont();
        hint.fontSize = 18;
        hint.alignment = TextAnchor.MiddleCenter;
        hint.color = new Color(0.85f, 0.9f, 1f, 1f);
    }

    /// <summary>Loads a gameplay scene by name.</summary>
    private void LoadLevel(string sceneName)
    {
        PauseNavigation.ClearReturnScene();
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>Creates the menu title label.</summary>
    private void CreateTitle(RectTransform parent, string title)
    {
        GameObject titleObject = CreateUiObject("Title", parent);
        RectTransform rect = titleObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(500, 80);
        rect.anchoredPosition = new Vector2(0, 180);

        Text text = titleObject.AddComponent<Text>();
        text.text = title;
        text.font = GetMenuFont();
        text.fontSize = 42;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
    }

    /// <summary>Creates a menu button wired to the given click handler.</summary>
    private void CreateButton(RectTransform parent, string label, Vector2 position, UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = CreateUiObject(label + "Button", parent);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(220, 50);
        rect.anchoredPosition = position;

        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.2f, 0.55f, 0.2f, 1f);

        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(onClick);

        GameObject textObject = CreateUiObject("Text", buttonObject.GetComponent<RectTransform>());
        StretchFull(textObject.GetComponent<RectTransform>());

        Text text = textObject.AddComponent<Text>();
        text.text = label;
        text.font = GetMenuFont();
        text.fontSize = 24;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
    }

    /// <summary>Creates the music volume label, slider, and value display.</summary>
    private void CreateVolumeControls(RectTransform parent)
    {
        GameObject rowObject = CreateUiObject("VolumeRow", parent);
        RectTransform row = rowObject.GetComponent<RectTransform>();
        row.anchorMin = new Vector2(0.5f, 0.5f);
        row.anchorMax = new Vector2(0.5f, 0.5f);
        row.sizeDelta = new Vector2(500, 60);
        row.anchoredPosition = new Vector2(0, -90);

        GameObject labelObject = CreateUiObject("VolumeLabel", row);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0, 0.5f);
        labelRect.anchorMax = new Vector2(0, 0.5f);
        labelRect.pivot = new Vector2(0, 0.5f);
        labelRect.sizeDelta = new Vector2(120, 40);
        labelRect.anchoredPosition = new Vector2(0, 0);

        Text label = labelObject.AddComponent<Text>();
        label.text = "Музыка";
        label.font = GetMenuFont();
        label.fontSize = 22;
        label.alignment = TextAnchor.MiddleLeft;
        label.color = Color.white;

        GameObject sliderObject = CreateUiObject("VolumeSlider", row);
        RectTransform sliderRect = sliderObject.GetComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0, 0.5f);
        sliderRect.anchorMax = new Vector2(1, 0.5f);
        sliderRect.pivot = new Vector2(0, 0.5f);
        sliderRect.sizeDelta = new Vector2(-160, 30);
        sliderRect.anchoredPosition = new Vector2(130, 0);

        _volumeSlider = sliderObject.AddComponent<Slider>();
        _volumeSlider.minValue = 0f;
        _volumeSlider.maxValue = 1f;
        _volumeSlider.value = AudioSettings.GetVolume();
        _volumeSlider.onValueChanged.AddListener(OnVolumeChanged);

        GameObject background = CreateUiObject("Background", sliderObject.GetComponent<RectTransform>());
        StretchFull(background.GetComponent<RectTransform>());
        Image bgImage = background.AddComponent<Image>();
        bgImage.color = new Color(0.15f, 0.15f, 0.15f, 1f);

        GameObject fillArea = CreateUiObject("Fill Area", sliderObject.GetComponent<RectTransform>());
        RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
        StretchFull(fillAreaRect);
        fillAreaRect.offsetMin = new Vector2(8, 8);
        fillAreaRect.offsetMax = new Vector2(-8, -8);

        GameObject fill = CreateUiObject("Fill", fillArea.GetComponent<RectTransform>());
        StretchFull(fill.GetComponent<RectTransform>());
        Image fillImage = fill.AddComponent<Image>();
        fillImage.color = new Color(0.3f, 0.75f, 0.35f, 1f);
        _volumeSlider.fillRect = fill.GetComponent<RectTransform>();

        GameObject handleSlideArea = CreateUiObject("Handle Slide Area", sliderObject.GetComponent<RectTransform>());
        StretchFull(handleSlideArea.GetComponent<RectTransform>());

        GameObject handle = CreateUiObject("Handle", handleSlideArea.GetComponent<RectTransform>());
        RectTransform handleRect = handle.GetComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(24, 24);
        Image handleImage = handle.AddComponent<Image>();
        handleImage.color = Color.white;
        _volumeSlider.handleRect = handleRect;
        _volumeSlider.targetGraphic = handleImage;

        GameObject valueObject = CreateUiObject("VolumeValue", row);
        RectTransform valueRect = valueObject.GetComponent<RectTransform>();
        valueRect.anchorMin = new Vector2(1, 0.5f);
        valueRect.anchorMax = new Vector2(1, 0.5f);
        valueRect.pivot = new Vector2(1, 0.5f);
        valueRect.sizeDelta = new Vector2(60, 40);
        valueRect.anchoredPosition = new Vector2(0, 0);

        _volumeValueText = valueObject.AddComponent<Text>();
        _volumeValueText.font = GetMenuFont();
        _volumeValueText.fontSize = 20;
        _volumeValueText.alignment = TextAnchor.MiddleRight;
        _volumeValueText.color = Color.white;
        UpdateVolumeLabel(_volumeSlider.value);
    }

    /// <summary>Creates day/night toggle for sky theme.</summary>
    private void CreateDayNightControls(RectTransform parent)
    {
        GameObject rowObject = CreateUiObject("DayNightRow", parent);
        RectTransform row = rowObject.GetComponent<RectTransform>();
        row.anchorMin = new Vector2(0.5f, 0.5f);
        row.anchorMax = new Vector2(0.5f, 0.5f);
        row.sizeDelta = new Vector2(500, 50);
        row.anchoredPosition = new Vector2(0, -160);

        GameObject labelObject = CreateUiObject("DayNightLabel", row);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0, 0.5f);
        labelRect.anchorMax = new Vector2(0, 0.5f);
        labelRect.pivot = new Vector2(0, 0.5f);
        labelRect.sizeDelta = new Vector2(120, 40);
        labelRect.anchoredPosition = Vector2.zero;

        Text label = labelObject.AddComponent<Text>();
        label.text = "Небо";
        label.font = GetMenuFont();
        label.fontSize = 22;
        label.alignment = TextAnchor.MiddleLeft;
        label.color = Color.white;

        GameObject dayButtonObject = CreateUiObject("DayButton", row);
        RectTransform dayRect = dayButtonObject.GetComponent<RectTransform>();
        dayRect.anchorMin = new Vector2(0, 0.5f);
        dayRect.anchorMax = new Vector2(0, 0.5f);
        dayRect.pivot = new Vector2(0, 0.5f);
        dayRect.sizeDelta = new Vector2(100, 40);
        dayRect.anchoredPosition = new Vector2(130, 0);

        Image dayImage = dayButtonObject.AddComponent<Image>();
        dayImage.color = new Color(0.25f, 0.55f, 0.85f, 1f);
        Button dayButton = dayButtonObject.AddComponent<Button>();
        dayButton.targetGraphic = dayImage;
        dayButton.onClick.AddListener(() => SetDayNight(false));

        GameObject dayTextObject = CreateUiObject("Text", dayButtonObject.GetComponent<RectTransform>());
        StretchFull(dayTextObject.GetComponent<RectTransform>());
        Text dayText = dayTextObject.AddComponent<Text>();
        dayText.text = "День";
        dayText.font = GetMenuFont();
        dayText.fontSize = 20;
        dayText.alignment = TextAnchor.MiddleCenter;
        dayText.color = Color.white;

        GameObject nightButtonObject = CreateUiObject("NightButton", row);
        RectTransform nightRect = nightButtonObject.GetComponent<RectTransform>();
        nightRect.anchorMin = new Vector2(0, 0.5f);
        nightRect.anchorMax = new Vector2(0, 0.5f);
        nightRect.pivot = new Vector2(0, 0.5f);
        nightRect.sizeDelta = new Vector2(100, 40);
        nightRect.anchoredPosition = new Vector2(240, 0);

        Image nightImage = nightButtonObject.AddComponent<Image>();
        nightImage.color = new Color(0.15f, 0.2f, 0.45f, 1f);
        Button nightButton = nightButtonObject.AddComponent<Button>();
        nightButton.targetGraphic = nightImage;
        nightButton.onClick.AddListener(() => SetDayNight(true));

        GameObject nightTextObject = CreateUiObject("Text", nightButtonObject.GetComponent<RectTransform>());
        StretchFull(nightTextObject.GetComponent<RectTransform>());
        Text nightText = nightTextObject.AddComponent<Text>();
        nightText.text = "Ночь";
        nightText.font = GetMenuFont();
        nightText.fontSize = 20;
        nightText.alignment = TextAnchor.MiddleCenter;
        nightText.color = Color.white;

        UpdateDayNightButtons(dayImage, nightImage, VisualThemeSettings.IsNight());
        _dayButtonImage = dayImage;
        _nightButtonImage = nightImage;
    }

    private Image _dayButtonImage;
    private Image _nightButtonImage;

    /// <summary>Switches sky to day or night and refreshes menu preview.</summary>
    private void SetDayNight(bool isNight)
    {
        VisualThemeSettings.SetNightMode(isNight);
        SkyController.ApplyCurrentTheme();
        UpdateDayNightButtons(_dayButtonImage, _nightButtonImage, isNight);
    }

    /// <summary>Highlights the active day/night button.</summary>
    private static void UpdateDayNightButtons(Image dayImage, Image nightImage, bool isNight)
    {
        if (dayImage == null || nightImage == null) return;

        dayImage.color = isNight
            ? new Color(0.2f, 0.4f, 0.6f, 0.6f)
            : new Color(0.35f, 0.7f, 1f, 1f);
        nightImage.color = isNight
            ? new Color(0.25f, 0.3f, 0.65f, 1f)
            : new Color(0.12f, 0.15f, 0.35f, 0.6f);
    }

    /// <summary>Updates saved volume when the slider moves.</summary>
    private void OnVolumeChanged(float value)
    {
        AudioSettings.SetVolume(value);
        UpdateVolumeLabel(value);
    }

    /// <summary>Displays the current volume as a percentage.</summary>
    private void UpdateVolumeLabel(float value)
    {
        if (_volumeValueText != null)
            _volumeValueText.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    /// <summary>Creates a UI GameObject with a RectTransform under the given parent.</summary>
    private static GameObject CreateUiObject(string name, RectTransform parent)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        return obj;
    }

    /// <summary>Returns a built-in UI font, with a safe fallback on newer Unity versions.</summary>
    private static Font GetMenuFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return font;
    }

    /// <summary>Stretches a RectTransform to fill its parent.</summary>
    private static void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
