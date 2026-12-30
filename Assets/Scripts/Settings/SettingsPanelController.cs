using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class SettingsPanelController : MonoBehaviour
{
    [SerializeField] private Sprite doneButtonSprite;
    [SerializeField] private Sprite panelSprite;

    private CanvasGroup canvasGroup;
    private SettingsPanelAnimator animator;
    private Image dimImage;
    private RectTransform cardRect;
    private TextMeshProUGUI titleText;
    private TextMeshProUGUI musicLabel;
    private TextMeshProUGUI sfxLabel;
    private TextMeshProUGUI languageLabel;
    private TextMeshProUGUI turkishLabel;
    private TextMeshProUGUI englishLabel;
    private TextMeshProUGUI doneLabel;
    private TextMeshProUGUI versionText;
    private TextMeshProUGUI musicPercentText;
    private TextMeshProUGUI sfxPercentText;
    private Slider musicSlider;
    private Slider sfxSlider;
    private Button closeButton;
    private Button doneButton;
    private Button musicMuteButton;
    private Button sfxMuteButton;
    private Button turkishButton;
    private Button englishButton;
    private Image musicMuteIcon;
    private Image sfxMuteIcon;
    private Image turkishImage;
    private Image englishImage;
    private bool built;
    private bool hookBound;
    private bool languageBound;
    private bool controlsBound;
    private bool suppressSliderEvents;
    private bool open;

    public bool IsBuilt => built;
    public bool IsOpen => open && gameObject.activeSelf;
    public bool BlocksInput => IsOpen && dimImage != null && dimImage.raycastTarget && canvasGroup != null && canvasGroup.blocksRaycasts;
    public string DisplayedTitle => titleText != null ? titleText.text : string.Empty;
    public string DisplayedMusicLabel => musicLabel != null ? musicLabel.text : string.Empty;
    public string DisplayedSfxLabel => sfxLabel != null ? sfxLabel.text : string.Empty;
    public string DisplayedLanguageLabel => languageLabel != null ? languageLabel.text : string.Empty;
    public string DisplayedDoneLabel => doneLabel != null ? doneLabel.text : string.Empty;
    public string DisplayedVersion => versionText != null ? versionText.text : string.Empty;
    public string DisplayedMusicPercent => musicPercentText != null ? musicPercentText.text : string.Empty;
    public string DisplayedSfxPercent => sfxPercentText != null ? sfxPercentText.text : string.Empty;
    public float DisplayedMusicSlider => musicSlider != null ? musicSlider.value : 0f;
    public float DisplayedSfxSlider => sfxSlider != null ? sfxSlider.value : 0f;
    public bool HasArtwork => cardRect != null && cardRect.GetComponent<Image>() != null && cardRect.GetComponent<Image>().sprite != null;
    public bool PreservesArtworkAspect => cardRect != null && cardRect.GetComponent<Image>() != null && cardRect.GetComponent<Image>().preserveAspect;
    public int BoundHookCount { get; private set; }

    private void Awake()
    {
        BuildIfNeeded();
        if (!open)
        {
            CloseImmediate();
        }
    }

    private void OnEnable()
    {
        BuildIfNeeded();
        BindHook();
        BindLanguage();
        BindControls();
        Refresh();
        if (!open)
        {
            CloseImmediate();
        }
    }

    private void OnDisable()
    {
        UnbindHook();
        UnbindLanguage();
    }

    private void OnDestroy()
    {
        UnbindHook();
        UnbindLanguage();
        UnbindControls();
    }

    public void AssignArtwork(Sprite doneButton)
    {
        doneButtonSprite = doneButton;
    }

    public void AssignPanelArtwork(Sprite panel)
    {
        panelSprite = panel;
    }

    public void BuildIfNeeded()
    {
        if (this == null)
        {
            return;
        }

        if (built && cardRect != null && musicSlider != null && doneButton != null)
        {
            return;
        }

        Build();
        if (this == null)
        {
            return;
        }

        built = true;
        BindControls();
        Refresh();
    }

    public void Rebuild()
    {
        UnbindControls();
        built = false;
        BuildIfNeeded();
        CloseImmediate();
    }

    public void Open()
    {
        if (this == null)
        {
            SettingsPanelController live = Ensure();
            if (live != null)
            {
                live.Open();
            }

            return;
        }

        open = true;
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }

        BuildIfNeeded();
        ApplyCardLayout();
        Refresh();
        transform.SetAsLastSibling();
        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }

        animator?.PlayOpen();
    }

    public void Close()
    {
        if (!open)
        {
            CloseImmediate();
            return;
        }

        open = false;
        if (animator != null)
        {
            animator.PlayClose(CloseImmediate);
            return;
        }

        CloseImmediate();
    }

    public void InvokeClose()
    {
        HandleClose();
    }

    public void InvokeDone()
    {
        HandleDone();
    }

    public void InvokeMusicMute()
    {
        HandleMusicMute();
    }

    public void InvokeSfxMute()
    {
        HandleSfxMute();
    }

    public void InvokeTurkish()
    {
        HandleTurkish();
    }

    public void InvokeEnglish()
    {
        HandleEnglish();
    }

    public void SetMusicSlider(float value)
    {
        HandleMusicSlider(value);
        Refresh();
    }

    public void SetSfxSlider(float value)
    {
        HandleSfxSlider(value);
        Refresh();
    }

    public static SettingsPanelController Ensure()
    {
        SettingsPanelController keeper = ResolveKeeper();
        CullDuplicates(keeper);
        if (keeper == null)
        {
            keeper = ResolveKeeper();
        }

        keeper.BuildIfNeeded();
        keeper.BindHook();
        keeper.BindLanguage();
        if (!keeper.open)
        {
            keeper.Close();
            keeper.BindHook();
            keeper.BindLanguage();
        }

        return keeper;
    }

    public static int CountControllers()
    {
        return FindObjectsByType<SettingsPanelController>(FindObjectsInactive.Include).Length;
    }

    public void Refresh()
    {
        AudioManager manager = AudioManager.Instance != null ? AudioManager.Instance : AudioManager.Ensure();

        SetText(titleText, GameLocalization.Get(LocKeys.SettingsTitle));
        SetText(musicLabel, GameLocalization.Get(LocKeys.Music));
        SetText(sfxLabel, GameLocalization.Get(LocKeys.SoundEffects));
        SetText(languageLabel, GameLocalization.Get(LocKeys.Language));
        SetText(turkishLabel, GameLocalization.Get(LocKeys.LanguageTurkish));
        SetText(englishLabel, GameLocalization.Get(LocKeys.LanguageEnglish));
        SetText(doneLabel, GameLocalization.Get(LocKeys.Done));
        SetText(versionText, GameLocalization.Format(LocKeys.Version, Application.version));
        UpdatePercentLabels(manager);

        suppressSliderEvents = true;
        if (musicSlider != null)
        {
            musicSlider.SetValueWithoutNotify(manager.MusicVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(manager.SfxVolume);
        }

        suppressSliderEvents = false;
        ApplyMuteVisual(musicMuteButton, musicMuteIcon, manager.MusicMuted);
        ApplyMuteVisual(sfxMuteButton, sfxMuteIcon, manager.SfxMuted);
        ApplyLanguageVisual(turkishImage, turkishLabel, GameLocalization.CurrentLanguage == GameLanguage.Turkish);
        ApplyLanguageVisual(englishImage, englishLabel, GameLocalization.CurrentLanguage == GameLanguage.English);
    }

    private void Build()
    {
        if (this == null)
        {
            return;
        }

        Canvas canvas = ResolveCanvas();
        RectTransform canvasRect = canvas.transform as RectTransform;
        if (transform.parent != canvasRect)
        {
            transform.SetParent(canvasRect, false);
        }

        gameObject.name = SettingsLayout.PanelName;

        RectTransform root = GetComponent<RectTransform>();
        if (root == null)
        {
            root = gameObject.AddComponent<RectTransform>();
        }

        MenuUiFactory.Stretch(root);
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        dimImage = EnsureImage(transform, SettingsLayout.DimName, null, true);
        MenuUiFactory.Stretch(dimImage.rectTransform);
        dimImage.color = SettingsLayout.Dim;
        dimImage.preserveAspect = false;
        dimImage.raycastTarget = true;

        RectTransform safeArea = MenuUiFactory.EnsureSafeArea(transform);
        Image card = EnsureImage(safeArea, SettingsLayout.CardName, ResolvePanelSprite(), true);
        card.type = Image.Type.Simple;
        card.color = Color.white;
        card.preserveAspect = true;
        cardRect = card.rectTransform;
        ApplyCardLayout();
        HideLegacyChrome(cardRect);

        titleText = MenuUiFactory.CreateText(cardRect, "SettingsTitle", 52f, FontStyles.Bold, TextAlignmentOptions.Center);
        MenuUiFactory.Place(titleText.rectTransform, SettingsLayout.TitleAnchor, Vector2.zero, new Vector2(520f, 68f));
        titleText.color = SettingsLayout.GoldSoft;

        closeButton = CreateInvisibleButton(cardRect, "SettingsCloseButton");
        MenuUiFactory.Place(closeButton.GetComponent<RectTransform>(), SettingsLayout.CloseAnchor, Vector2.zero, SettingsLayout.CloseButtonSize);
        HideNamedChild(closeButton.transform, "Label");

        CreateAudioRow(cardRect, "MusicRow", SettingsLayout.MusicRowAnchorY, true);
        CreateAudioRow(cardRect, "SfxRow", SettingsLayout.SfxRowAnchorY, false);

        languageLabel = MenuUiFactory.CreateText(cardRect, "LanguageLabel", 30f, FontStyles.Bold, TextAlignmentOptions.Center);
        MenuUiFactory.Place(languageLabel.rectTransform, new Vector2(0.5f, SettingsLayout.LanguageLabelAnchorY), Vector2.zero, new Vector2(560f, 40f));
        languageLabel.color = SettingsLayout.Cream;

        turkishButton = CreateLanguageButton(cardRect, "TurkishButton", new Vector2(0.32f, SettingsLayout.LanguageButtonsAnchorY), out turkishLabel, out turkishImage);
        englishButton = CreateLanguageButton(cardRect, "EnglishButton", new Vector2(0.68f, SettingsLayout.LanguageButtonsAnchorY), out englishLabel, out englishImage);

        doneButton = CreateInvisibleButton(cardRect, "SettingsDoneButton");
        MenuUiFactory.Place(doneButton.GetComponent<RectTransform>(), SettingsLayout.DoneAnchor, Vector2.zero, SettingsLayout.DoneButtonSize);
        doneLabel = MenuUiFactory.CreateText(doneButton.transform, "Label", 40f, FontStyles.Bold, TextAlignmentOptions.Center);
        MenuUiFactory.Stretch(doneLabel.rectTransform);
        doneLabel.color = SettingsLayout.Cream;

        versionText = MenuUiFactory.CreateText(cardRect, "SettingsVersion", 22f, FontStyles.Normal, TextAlignmentOptions.Center);
        MenuUiFactory.Place(versionText.rectTransform, new Vector2(0.5f, SettingsLayout.VersionAnchorY), Vector2.zero, new Vector2(420f, 32f));
        versionText.color = new Color(SettingsLayout.GoldSoft.r, SettingsLayout.GoldSoft.g, SettingsLayout.GoldSoft.b, 0.86f);

        animator = GetComponent<SettingsPanelAnimator>();
        if (animator == null)
        {
            animator = gameObject.AddComponent<SettingsPanelAnimator>();
        }

        animator.Bind(canvasGroup, cardRect);
        transform.SetAsLastSibling();
    }

    private void CreateAudioRow(RectTransform parent, string rowName, float anchorY, bool music)
    {
        RectTransform row = MenuUiFactory.EnsureNamedRoot(parent, rowName);
        MenuUiFactory.Place(row, new Vector2(0.5f, anchorY), Vector2.zero, new Vector2(680f, 128f));

        Image icon = EnsureImage(row, music ? "MusicIcon" : "SfxIcon", music ? SettingsArt.GetMusicIcon() : SettingsArt.GetSfxIcon(), false);
        MenuUiFactory.Place(icon.rectTransform, new Vector2(0f, 0.72f), new Vector2(36f, 0f), SettingsLayout.IconSize);
        icon.color = SettingsLayout.GoldSoft;

        TextMeshProUGUI label = MenuUiFactory.CreateText(row, music ? "MusicLabel" : "SfxLabel", 28f, FontStyles.Bold, TextAlignmentOptions.Left);
        MenuUiFactory.Place(label.rectTransform, new Vector2(0f, 0.72f), new Vector2(210f, 0f), new Vector2(300f, 40f));
        label.color = SettingsLayout.Cream;
        if (music)
        {
            musicLabel = label;
        }
        else
        {
            sfxLabel = label;
        }

        TextMeshProUGUI percent = MenuUiFactory.CreateText(row, music ? "MusicPercent" : "SfxPercent", 26f, FontStyles.Bold, TextAlignmentOptions.Right);
        MenuUiFactory.Place(percent.rectTransform, new Vector2(1f, 0.72f), new Vector2(-118f, 0f), new Vector2(90f, 36f));
        percent.color = SettingsLayout.GoldSoft;
        if (music)
        {
            musicPercentText = percent;
        }
        else
        {
            sfxPercentText = percent;
        }

        Slider slider = EnsureSlider(row, music ? "MusicSlider" : "SfxSlider");
        MenuUiFactory.Place(slider.GetComponent<RectTransform>(), new Vector2(0.40f, 0.28f), Vector2.zero, SettingsLayout.SliderSize);
        if (music)
        {
            musicSlider = slider;
        }
        else
        {
            sfxSlider = slider;
        }

        Button mute = CreateRoundButton(row, music ? "MusicMuteButton" : "SfxMuteButton", string.Empty);
        MenuUiFactory.Place(mute.GetComponent<RectTransform>(), new Vector2(1f, 0.28f), new Vector2(-42f, 0f), SettingsLayout.MuteButtonSize);
        Image muteIcon = EnsureImage(mute.transform, "Icon", SettingsArt.GetSfxIcon(), false);
        MenuUiFactory.Stretch(muteIcon.rectTransform);
        muteIcon.rectTransform.offsetMin = new Vector2(16f, 16f);
        muteIcon.rectTransform.offsetMax = new Vector2(-16f, -16f);
        muteIcon.color = SettingsLayout.Cream;
        if (music)
        {
            musicMuteButton = mute;
            musicMuteIcon = muteIcon;
        }
        else
        {
            sfxMuteButton = mute;
            sfxMuteIcon = muteIcon;
        }
    }

    private void BindHook()
    {
        if (hookBound)
        {
            return;
        }

        MenuSettingsHook.Requested += HandleSettingsRequested;
        hookBound = true;
        BoundHookCount = 1;
    }

    private void UnbindHook()
    {
        if (!hookBound)
        {
            return;
        }

        MenuSettingsHook.Requested -= HandleSettingsRequested;
        hookBound = false;
        BoundHookCount = 0;
    }

    private void BindLanguage()
    {
        if (languageBound)
        {
            return;
        }

        GameLocalization.LanguageChanged += HandleLanguageChanged;
        languageBound = true;
    }

    private void UnbindLanguage()
    {
        if (!languageBound)
        {
            return;
        }

        GameLocalization.LanguageChanged -= HandleLanguageChanged;
        languageBound = false;
    }

    private void BindControls()
    {
        if (controlsBound)
        {
            return;
        }

        closeButton?.onClick.RemoveListener(HandleClose);
        doneButton?.onClick.RemoveListener(HandleDone);
        musicMuteButton?.onClick.RemoveListener(HandleMusicMute);
        sfxMuteButton?.onClick.RemoveListener(HandleSfxMute);
        turkishButton?.onClick.RemoveListener(HandleTurkish);
        englishButton?.onClick.RemoveListener(HandleEnglish);
        musicSlider?.onValueChanged.RemoveListener(HandleMusicSlider);
        sfxSlider?.onValueChanged.RemoveListener(HandleSfxSlider);

        closeButton?.onClick.AddListener(HandleClose);
        doneButton?.onClick.AddListener(HandleDone);
        musicMuteButton?.onClick.AddListener(HandleMusicMute);
        sfxMuteButton?.onClick.AddListener(HandleSfxMute);
        turkishButton?.onClick.AddListener(HandleTurkish);
        englishButton?.onClick.AddListener(HandleEnglish);
        musicSlider?.onValueChanged.AddListener(HandleMusicSlider);
        sfxSlider?.onValueChanged.AddListener(HandleSfxSlider);
        controlsBound = closeButton != null && doneButton != null && musicSlider != null && sfxSlider != null;
    }

    private void UnbindControls()
    {
        closeButton?.onClick.RemoveListener(HandleClose);
        doneButton?.onClick.RemoveListener(HandleDone);
        musicMuteButton?.onClick.RemoveListener(HandleMusicMute);
        sfxMuteButton?.onClick.RemoveListener(HandleSfxMute);
        turkishButton?.onClick.RemoveListener(HandleTurkish);
        englishButton?.onClick.RemoveListener(HandleEnglish);
        musicSlider?.onValueChanged.RemoveListener(HandleMusicSlider);
        sfxSlider?.onValueChanged.RemoveListener(HandleSfxSlider);
        controlsBound = false;
    }

    private void HandleSettingsRequested()
    {
        SettingsPanelController live = Ensure();
        if (live != null)
        {
            live.Open();
        }
    }

    private void HandleLanguageChanged()
    {
        Refresh();
    }

    private void HandleClose()
    {
        PlayUiClick();
        Close();
    }

    private void HandleDone()
    {
        PlayUiClick();
        Close();
    }

    private void HandleMusicMute()
    {
        PlayUiClick();
        AudioManager manager = ResolveAudio();
        manager.SetMusicMuted(!manager.MusicMuted);
        Refresh();
    }

    private void HandleSfxMute()
    {
        AudioManager manager = ResolveAudio();
        bool nextMuted = !manager.SfxMuted;
        if (!nextMuted)
        {
            manager.SetSfxMuted(false);
            PlayUiClick();
        }
        else
        {
            PlayUiClick();
            manager.SetSfxMuted(true);
        }

        Refresh();
    }

    private void HandleTurkish()
    {
        PlayUiClick();
        GameLocalization.SetLanguage(GameLanguage.Turkish);
        Refresh();
    }

    private void HandleEnglish()
    {
        PlayUiClick();
        GameLocalization.SetLanguage(GameLanguage.English);
        Refresh();
    }

    private void HandleMusicSlider(float value)
    {
        if (suppressSliderEvents)
        {
            return;
        }

        ResolveAudio().SetMusicVolume(value);
        UpdatePercentLabels(ResolveAudio());
    }

    private void HandleSfxSlider(float value)
    {
        if (suppressSliderEvents)
        {
            return;
        }

        ResolveAudio().SetSfxVolume(value);
        UpdatePercentLabels(ResolveAudio());
    }

    private void CloseImmediate()
    {
        open = false;
        animator?.ShowClosed();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        if (this == null)
        {
            return;
        }

        if (gameObject.activeSelf)
        {
            gameObject.SetActive(false);
        }

        BindHook();
        BindLanguage();
    }

    private static AudioManager ResolveAudio()
    {
        return AudioManager.Instance != null ? AudioManager.Instance : AudioManager.Ensure();
    }

    private static void PlayUiClick()
    {
        ResolveAudio().PlaySfx(AudioSfxId.UiClick);
    }

    private static void SetText(TextMeshProUGUI text, string value)
    {
        if (text != null)
        {
            text.text = value ?? string.Empty;
        }
    }

    private static void ApplyMuteVisual(Button button, Image icon, bool muted)
    {
        if (icon != null)
        {
            icon.sprite = muted ? SettingsArt.GetMuteIcon() : SettingsArt.GetSfxIcon();
            icon.color = muted ? SettingsLayout.Muted : SettingsLayout.Cream;
        }

        if (button != null)
        {
            Image image = button.GetComponent<Image>();
            if (image != null)
            {
                image.color = muted ? SettingsLayout.Idle : SettingsLayout.Selected;
            }
        }
    }

    private static void ApplyLanguageVisual(Image image, TextMeshProUGUI label, bool selected)
    {
        if (image != null)
        {
            image.color = selected ? SettingsLayout.Selected : SettingsLayout.Idle;
        }

        if (label != null)
        {
            label.color = selected ? SettingsLayout.SelectedText : SettingsLayout.Cream;
        }
    }

    private Sprite ResolvePanelSprite()
    {
        return panelSprite != null ? panelSprite : SettingsPanelArt.LoadPanelSprite();
    }

    private Sprite ResolveDoneSprite()
    {
        return doneButtonSprite != null ? doneButtonSprite : MenuArt.LoadMenuButton();
    }

    private void ApplyCardLayout()
    {
        if (cardRect == null)
        {
            return;
        }

        RectTransform safeArea = cardRect.parent as RectTransform;
        Vector2 safeSize = safeArea != null ? safeArea.rect.size : Vector2.zero;
        if (safeSize.x < 8f || safeSize.y < 8f)
        {
            safeSize = MenuLayout.ReferenceResolution;
        }

        Vector2 fitted = SettingsPanelArt.FitPanelSize(safeSize);
        MenuUiFactory.Place(cardRect, new Vector2(0.5f, 0.5f), Vector2.zero, fitted);
    }

    private static void HideLegacyChrome(RectTransform card)
    {
        HideNamedChild(card, "SettingsBorder");
        HideNamedChild(card, "SettingsInner");
    }

    private static void HideNamedChild(Transform parent, string childName)
    {
        Transform child = parent != null ? parent.Find(childName) : null;
        if (child != null)
        {
            child.gameObject.SetActive(false);
        }
    }

    private void UpdatePercentLabels(AudioManager manager)
    {
        if (manager == null)
        {
            return;
        }

        SetText(musicPercentText, FormatPercent(manager.MusicVolume));
        SetText(sfxPercentText, FormatPercent(manager.SfxVolume));
    }

    private static string FormatPercent(float value)
    {
        return Mathf.RoundToInt(Mathf.Clamp01(value) * 100f) + "%";
    }

    private static Canvas ResolveCanvas()
    {
        Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsInactive.Include);
        for (int i = 0; i < canvases.Length; i++)
        {
            if (canvases[i] != null && canvases[i].name == MenuLayout.MainMenuCanvasName)
            {
                return canvases[i];
            }
        }

        return MenuUiFactory.EnsureCanvas(MenuLayout.MainMenuCanvasName);
    }

    private static SettingsPanelController ResolveKeeper()
    {
        SettingsPanelController[] existing = FindObjectsByType<SettingsPanelController>(FindObjectsInactive.Include);
        SettingsPanelController named = null;
        for (int i = 0; i < existing.Length; i++)
        {
            if (existing[i] == null)
            {
                continue;
            }

            if (existing[i].gameObject.name == SettingsLayout.PanelName)
            {
                return existing[i];
            }

            if (named == null)
            {
                named = existing[i];
            }
        }

        if (named != null)
        {
            return named;
        }

        GameObject host = new GameObject(SettingsLayout.PanelName, typeof(RectTransform), typeof(CanvasGroup), typeof(SettingsPanelController));
        return host.GetComponent<SettingsPanelController>();
    }

    private static void CullDuplicates(SettingsPanelController keeper)
    {
        SettingsPanelController[] existing = FindObjectsByType<SettingsPanelController>(FindObjectsInactive.Include);
        for (int i = 0; i < existing.Length; i++)
        {
            if (existing[i] != null && existing[i] != keeper)
            {
                existing[i].UnbindHook();
                existing[i].UnbindLanguage();
                existing[i].UnbindControls();
                MenuUiFactory.DestroyObject(existing[i].gameObject);
            }
        }
    }

    private static Image EnsureImage(Transform parent, string name, Sprite sprite, bool raycast)
    {
        Image image = MenuUiFactory.CreateImage(parent, name, sprite, raycast);
        image.preserveAspect = sprite != null && sprite != HudFactory.GetRoundedSprite();
        return image;
    }

    private static Button CreateInvisibleButton(Transform parent, string name)
    {
        Transform existing = parent.Find(name);
        GameObject buttonObject = existing != null
            ? existing.gameObject
            : new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(MenuPressAnimator));
        buttonObject.transform.SetParent(parent, false);
        Image image = buttonObject.GetComponent<Image>();
        image.sprite = null;
        image.color = new Color(1f, 1f, 1f, 0f);
        image.raycastTarget = true;
        image.preserveAspect = false;
        Button button = buttonObject.GetComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.targetGraphic = image;
        if (buttonObject.GetComponent<MenuPressAnimator>() == null)
        {
            buttonObject.AddComponent<MenuPressAnimator>();
        }

        return button;
    }

    private static Button CreateRoundButton(Transform parent, string name, string label)
    {
        Transform existing = parent.Find(name);
        GameObject buttonObject = existing != null
            ? existing.gameObject
            : new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(MenuPressAnimator));
        buttonObject.transform.SetParent(parent, false);
        Image image = buttonObject.GetComponent<Image>();
        image.sprite = HudFactory.GetRoundedSprite();
        image.type = Image.Type.Sliced;
        image.preserveAspect = false;
        image.raycastTarget = true;
        image.color = SettingsLayout.Selected;
        Button button = buttonObject.GetComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.targetGraphic = image;
        if (!string.IsNullOrEmpty(label))
        {
            TextMeshProUGUI text = MenuUiFactory.CreateText(buttonObject.transform, "Label", 36f, FontStyles.Bold, TextAlignmentOptions.Center);
            MenuUiFactory.Stretch(text.rectTransform);
            text.text = label;
            text.color = SettingsLayout.Cream;
        }

        return button;
    }

    private static Button CreateLanguageButton(Transform parent, string name, Vector2 anchor, out TextMeshProUGUI label, out Image image)
    {
        Button button = CreateRoundButton(parent, name, string.Empty);
        MenuUiFactory.Place(button.GetComponent<RectTransform>(), anchor, Vector2.zero, SettingsLayout.LanguageButtonSize);
        image = button.GetComponent<Image>();
        label = MenuUiFactory.CreateText(button.transform, "Label", 30f, FontStyles.Bold, TextAlignmentOptions.Center);
        MenuUiFactory.Stretch(label.rectTransform);
        return button;
    }

    private static Slider EnsureSlider(Transform parent, string name)
    {
        Transform existing = parent.Find(name);
        GameObject sliderObject = existing != null
            ? existing.gameObject
            : new GameObject(name, typeof(RectTransform), typeof(Slider));
        sliderObject.transform.SetParent(parent, false);

        Image background = EnsureImage(sliderObject.transform, "Background", HudFactory.GetRoundedSprite(), true);
        background.type = Image.Type.Sliced;
        background.color = SettingsLayout.Track;
        background.preserveAspect = false;
        MenuUiFactory.Stretch(background.rectTransform);

        RectTransform fillArea = MenuUiFactory.EnsureNamedRoot(sliderObject.transform, "Fill Area");
        fillArea.offsetMin = new Vector2(8f, 8f);
        fillArea.offsetMax = new Vector2(-8f, -8f);
        Image fill = EnsureImage(fillArea, "Fill", HudFactory.GetRoundedSprite(), false);
        fill.type = Image.Type.Sliced;
        fill.color = SettingsLayout.Gold;
        fill.preserveAspect = false;
        MenuUiFactory.Stretch(fill.rectTransform);

        RectTransform handleArea = MenuUiFactory.EnsureNamedRoot(sliderObject.transform, "Handle Slide Area");
        handleArea.offsetMin = new Vector2(12f, 0f);
        handleArea.offsetMax = new Vector2(-12f, 0f);
        Image handle = EnsureImage(handleArea, "Handle", SettingsArt.GetGemHandle(), true);
        handle.type = Image.Type.Simple;
        handle.color = SettingsLayout.GoldSoft;
        handle.preserveAspect = true;
        handle.rectTransform.sizeDelta = SettingsLayout.HandleSize;

        Slider slider = sliderObject.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        return slider;
    }
}
