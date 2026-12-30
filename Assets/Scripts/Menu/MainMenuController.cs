using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class MainMenuController : MonoBehaviour
{
    [SerializeField] private Sprite backgroundSprite;
    [SerializeField] private Sprite logoSprite;
    [SerializeField] private Sprite buttonSprite;
    [SerializeField] private Sprite settingsSprite;

    private ProgressSaveService progress;
    private TextMeshProUGUI playLabel;
    private TextMeshProUGUI levelsLabel;
    private Button playButton;
    private Button levelsButton;
    private Button settingsButton;
    private bool built;
    private bool callbacksBound;
    private bool languageBound;

    public bool IsBuilt => built;
    public string DisplayedPlayLabel => playLabel != null ? playLabel.text : string.Empty;
    public string DisplayedLevelsLabel => levelsLabel != null ? levelsLabel.text : string.Empty;
    public bool HasSettingsHook => settingsButton != null;
    public int SettingsRequestCount { get; private set; }

    private void Awake()
    {
        progress = new ProgressSaveService(new PlayerPrefsProgressStore());
        BuildIfNeeded();
        GameSession.MarkScreen(MenuScreen.MainMenu);
    }

    private void OnEnable()
    {
        BuildIfNeeded();
        BindCallbacks();
        BindLanguage();
        RefreshLabels();
        SettleLogo();
        MenuUiFactory.EnsureAudio();
    }

    private void OnDisable()
    {
        UnbindCallbacks();
        UnbindLanguage();
    }

    public void BuildIfNeeded()
    {
        if (built && playButton != null && levelsButton != null && settingsButton != null)
        {
            BindLanguage();
            RefreshLabels();
            SettingsPanelController.Ensure();
            return;
        }

        Build();
        built = true;
        BindCallbacks();
        BindLanguage();
        RefreshLabels();
        SettingsPanelController.Ensure();
    }

    public void Rebuild()
    {
        built = false;
        callbacksBound = false;
        BuildIfNeeded();
    }

    public void InvokePlay()
    {
        HandlePlay();
    }

    public void InvokeLevels()
    {
        HandleLevels();
    }

    public void InvokeSettings()
    {
        HandleSettings();
    }

    public static int CountControllers()
    {
        return FindObjectsByType<MainMenuController>(FindObjectsInactive.Include).Length;
    }

    private void Build()
    {
        MenuUiFactory.EnsureCamera();
        MenuUiFactory.EnsureEventSystem();
        Canvas canvas = MenuUiFactory.EnsureCanvas(MenuLayout.MainMenuCanvasName);
        RectTransform safeArea = MenuUiFactory.EnsureSafeArea(canvas.transform);
        RectTransform root = MenuUiFactory.EnsureNamedRoot(safeArea, MenuLayout.MainMenuRootName);

        Image background = MenuUiFactory.CreateImage(canvas.transform, "MainMenuBackground", ResolveBackground(), false);
        background.transform.SetAsFirstSibling();
        background.preserveAspect = true;
        MenuBackgroundFitter fitter = background.GetComponent<MenuBackgroundFitter>();
        if (fitter == null)
        {
            fitter = background.gameObject.AddComponent<MenuBackgroundFitter>();
        }

        fitter.Bind(ResolveBackground());

        RectTransform particleRoot = MenuUiFactory.EnsureNamedRoot(root, "ParticleField");
        MenuParticleField particles = particleRoot.GetComponent<MenuParticleField>();
        if (particles == null)
        {
            particles = particleRoot.gameObject.AddComponent<MenuParticleField>();
        }

        particles.EnsureBuilt();
        Image particleBlocker = particleRoot.GetComponent<Image>();
        if (particleBlocker != null)
        {
            particleBlocker.raycastTarget = false;
        }

        Sprite logo = ResolveLogo();
        Image logoImage = MenuUiFactory.CreateImage(root, "GemoraLogo", logo, false);
        Vector2 logoSize = logo != null
            ? MenuLayout.FitInside(new Vector2(logo.rect.width, logo.rect.height), MenuLayout.LogoMaxSize)
            : MenuLayout.LogoMaxSize;
        MenuUiFactory.Place(logoImage.rectTransform, new Vector2(0.5f, MenuLayout.LogoAnchorY), Vector2.zero, logoSize);
        MenuLogoAnimator logoAnimator = logoImage.GetComponent<MenuLogoAnimator>();
        if (logoAnimator == null)
        {
            logoAnimator = logoImage.gameObject.AddComponent<MenuLogoAnimator>();
        }

        logoAnimator.Play();

        playButton = MenuUiFactory.CreateSpriteButton(root, "PlayButton", ResolveButton());
        MenuUiFactory.Place(playButton.GetComponent<RectTransform>(), new Vector2(0.5f, MenuLayout.PlayButtonAnchorY), Vector2.zero, MenuLayout.PlayButtonSize);
        playLabel = MenuUiFactory.CreateText(playButton.transform, "Label", 54f, FontStyles.Bold, TextAlignmentOptions.Center);
        MenuUiFactory.Stretch(playLabel.rectTransform);
        playLabel.color = MenuLayout.TextPrimary;

        levelsButton = MenuUiFactory.CreateSpriteButton(root, "LevelsButton", ResolveButton());
        MenuUiFactory.Place(levelsButton.GetComponent<RectTransform>(), new Vector2(0.5f, MenuLayout.LevelsButtonAnchorY), Vector2.zero, MenuLayout.LevelsButtonSize);
        levelsLabel = MenuUiFactory.CreateText(levelsButton.transform, "Label", 44f, FontStyles.Bold, TextAlignmentOptions.Center);
        MenuUiFactory.Stretch(levelsLabel.rectTransform);

        settingsButton = MenuUiFactory.CreateSpriteButton(root, "SettingsButton", ResolveSettings());
        MenuUiFactory.Place(settingsButton.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(-92f, -92f), MenuLayout.SettingsButtonSize);
        settingsButton.gameObject.name = "SettingsButton";
    }

    public void AssignArtwork(Sprite background, Sprite logo, Sprite button, Sprite settings)
    {
        backgroundSprite = background;
        logoSprite = logo;
        buttonSprite = button;
        settingsSprite = settings;
    }

    private Sprite ResolveBackground() => backgroundSprite != null ? backgroundSprite : MenuArt.LoadMainMenuBackground();
    private Sprite ResolveLogo() => logoSprite != null ? logoSprite : MenuArt.LoadLogo();
    private Sprite ResolveButton() => buttonSprite != null ? buttonSprite : MenuArt.LoadMenuButton();
    private Sprite ResolveSettings() => settingsSprite != null ? settingsSprite : MenuArt.LoadSettingsButton();

    private void BindCallbacks()
    {
        if (callbacksBound)
        {
            return;
        }

        if (playButton != null)
        {
            playButton.onClick.RemoveListener(HandlePlay);
            playButton.onClick.AddListener(HandlePlay);
        }

        if (levelsButton != null)
        {
            levelsButton.onClick.RemoveListener(HandleLevels);
            levelsButton.onClick.AddListener(HandleLevels);
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.RemoveListener(HandleSettings);
            settingsButton.onClick.AddListener(HandleSettings);
        }

        callbacksBound = true;
    }

    private void BindLanguage()
    {
        if (languageBound)
        {
            return;
        }

        GameLocalization.LanguageChanged += RefreshLabels;
        languageBound = true;
    }

    private void UnbindLanguage()
    {
        if (!languageBound)
        {
            return;
        }

        GameLocalization.LanguageChanged -= RefreshLabels;
        languageBound = false;
    }

    private void UnbindCallbacks()
    {
        playButton?.onClick.RemoveListener(HandlePlay);
        levelsButton?.onClick.RemoveListener(HandleLevels);
        settingsButton?.onClick.RemoveListener(HandleSettings);
        callbacksBound = false;
    }

    private void SettleLogo()
    {
        if (Application.isPlaying)
        {
            return;
        }

        MenuLogoAnimator animator = FindAnyObjectByType<MenuLogoAnimator>();
        animator?.ShowSettled();
    }

    private void RefreshLabels()
    {
        if (playLabel != null)
        {
            playLabel.text = GameLocalization.Get(LocKeys.Play);
        }

        if (levelsLabel != null)
        {
            levelsLabel.text = GameLocalization.Get(LocKeys.Levels);
        }
    }

    private void HandlePlay()
    {
        AudioManager.Instance?.PlaySfx(AudioSfxId.UiClick);
        if (progress == null)
        {
            progress = new ProgressSaveService(new PlayerPrefsProgressStore());
        }

        progress.LoadOrCreate();
        SceneNavigator.ContinueToGameplay(progress.Data);
    }

    private void HandleLevels()
    {
        AudioManager.Instance?.PlaySfx(AudioSfxId.UiClick);
        SceneNavigator.GoToLevelMap();
    }

    private void HandleSettings()
    {
        AudioManager.Instance?.PlaySfx(AudioSfxId.UiClick);
        SettingsRequestCount++;
        SettingsPanelController.Ensure();
        MenuSettingsHook.Raise();
    }
}
