using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class LevelMapController : MonoBehaviour
{
    [SerializeField] private Sprite backgroundSprite;
    [SerializeField] private Sprite unlockedNodeSprite;
    [SerializeField] private Sprite lockedNodeSprite;
    [SerializeField] private Sprite homeSprite;

    private readonly LevelNodeView[] nodes = new LevelNodeView[ProductionProgress.LastLevelId];
    private ProgressSaveService progress;
    private TextMeshProUGUI titleText;
    private TextMeshProUGUI starsText;
    private Image starsIcon;
    private Button homeButton;
    private bool built;
    private bool homeBound;
    private bool languageBound;

    public bool IsBuilt => built;
    public int VisibleNodeCount { get; private set; }
    public int DisplayedTotalStars { get; private set; }
    public string DisplayedTitle => titleText != null ? titleText.text : string.Empty;
    public string DisplayedStars => starsText != null ? starsText.text : string.Empty;
    public int HighlightedLevelId { get; private set; }

    private void Awake()
    {
        progress = new ProgressSaveService(new PlayerPrefsProgressStore());
        BuildIfNeeded();
        GameSession.MarkScreen(MenuScreen.LevelMap);
    }

    private void OnEnable()
    {
        BuildIfNeeded();
        BindLanguage();
        Refresh();
        MenuUiFactory.EnsureAudio();
    }

    private void OnDisable()
    {
        UnbindLanguage();
    }

    public void BuildIfNeeded()
    {
        if (built && titleText != null && starsIcon != null && homeButton != null && nodes[0] != null)
        {
            BindLanguage();
            return;
        }

        Build();
        built = true;
        BindHome();
        BindLanguage();
        Refresh();
    }

    public void Rebuild()
    {
        built = false;
        homeBound = false;
        BuildIfNeeded();
        Refresh();
    }

    public void Refresh()
    {
        if (progress == null)
        {
            progress = new ProgressSaveService(new PlayerPrefsProgressStore());
        }

        progress.LoadOrCreate();
        ProgressData data = progress.Data;
        HighlightedLevelId = ProductionProgress.GetContinueLevel(data);
        DisplayedTotalStars = ProductionProgress.GetTotalStars(data);
        VisibleNodeCount = 0;

        if (titleText != null)
        {
            titleText.text = GameLocalization.Get(LocKeys.KingdomJourney);
        }

        if (starsText != null)
        {
            starsText.text = GameLocalization.Format(LocKeys.StarsOutOf, DisplayedTotalStars, ProductionProgress.MaxTotalStars);
        }

        for (int i = 0; i < nodes.Length; i++)
        {
            int levelId = i + 1;
            if (nodes[i] == null)
            {
                continue;
            }

            bool unlocked = ProductionProgress.CanStart(levelId, data);
            int stars = ProductionProgress.GetBestStars(data, levelId);
            bool highlighted = unlocked && levelId == HighlightedLevelId;
            nodes[i].Bind(levelId, unlocked, stars, highlighted, HandleNodeClicked);
            VisibleNodeCount++;
        }
    }

    public bool TryStartLevel(int levelId)
    {
        if (progress == null)
        {
            progress = new ProgressSaveService(new PlayerPrefsProgressStore());
        }

        progress.LoadOrCreate();
        if (!ProductionProgress.CanStart(levelId, progress.Data))
        {
            return false;
        }

        AudioManager.Instance?.PlaySfx(AudioSfxId.UiClick);
        return SceneNavigator.GoToGameplay(levelId, progress.Data);
    }

    public void InvokeHome()
    {
        HandleHome();
    }

    public LevelNodeView GetNode(int levelId)
    {
        if (levelId < 1 || levelId > nodes.Length)
        {
            return null;
        }

        return nodes[levelId - 1];
    }

    public static int CountControllers()
    {
        return FindObjectsByType<LevelMapController>(FindObjectsInactive.Include).Length;
    }

    private void Build()
    {
        MenuUiFactory.EnsureCamera();
        MenuUiFactory.EnsureEventSystem();
        Canvas canvas = MenuUiFactory.EnsureCanvas(MenuLayout.LevelMapCanvasName);
        RectTransform safeArea = MenuUiFactory.EnsureSafeArea(canvas.transform);
        RectTransform root = MenuUiFactory.EnsureNamedRoot(safeArea, MenuLayout.LevelMapRootName);

        Image background = MenuUiFactory.CreateImage(canvas.transform, "LevelMapBackground", ResolveBackground(), false);
        background.transform.SetAsFirstSibling();
        MenuBackgroundFitter fitter = background.GetComponent<MenuBackgroundFitter>();
        if (fitter == null)
        {
            fitter = background.gameObject.AddComponent<MenuBackgroundFitter>();
        }

        fitter.Bind(ResolveBackground());

        titleText = MenuUiFactory.CreateText(root, "MapTitle", 48f, FontStyles.Bold, TextAlignmentOptions.Center);
        MenuUiFactory.Place(titleText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -58f), new Vector2(760f, 64f));

        starsIcon = MenuUiFactory.CreateImage(root, "MapStarIcon", HudFactory.GetStarSprite(), false);
        MenuUiFactory.Place(starsIcon.rectTransform, new Vector2(0.5f, 1f), new Vector2(-78f, -112f), new Vector2(36f, 36f));
        starsIcon.color = MenuLayout.Gold;
        starsIcon.preserveAspect = true;

        starsText = MenuUiFactory.CreateText(root, "MapStars", 32f, FontStyles.Bold, TextAlignmentOptions.Left);
        MenuUiFactory.Place(starsText.rectTransform, new Vector2(0.5f, 1f), new Vector2(36f, -112f), new Vector2(220f, 44f));
        starsText.color = MenuLayout.GoldSoft;

        homeButton = MenuUiFactory.CreateSpriteButton(root, "HomeButton", ResolveHome());
        MenuUiFactory.Place(homeButton.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(78f, -78f), new Vector2(112f, 112f));

        RectTransform nodeRoot = MenuUiFactory.EnsureNamedRoot(root, "LevelNodes");
        for (int i = 0; i < nodes.Length; i++)
        {
            int levelId = i + 1;
            nodes[i] = LevelNodeView.Ensure(nodeRoot, levelId, MenuLayout.LevelNodeNormalizedPositions[i]);
            nodes[i].AssignArtwork(ResolveUnlockedNode(), ResolveLockedNode());
        }
    }

    public void AssignArtwork(Sprite background, Sprite unlockedNode, Sprite lockedNode, Sprite home)
    {
        backgroundSprite = background;
        unlockedNodeSprite = unlockedNode;
        lockedNodeSprite = lockedNode;
        homeSprite = home;
    }

    private Sprite ResolveBackground() => backgroundSprite != null ? backgroundSprite : MenuArt.LoadLevelMapBackground();
    private Sprite ResolveUnlockedNode() => unlockedNodeSprite != null ? unlockedNodeSprite : MenuArt.LoadLevelNode();
    private Sprite ResolveLockedNode() => lockedNodeSprite != null ? lockedNodeSprite : MenuArt.LoadLevelNodeLocked();
    private Sprite ResolveHome() => homeSprite != null ? homeSprite : MenuArt.LoadHomeButton();

    private void BindLanguage()
    {
        if (languageBound)
        {
            return;
        }

        GameLocalization.LanguageChanged += Refresh;
        languageBound = true;
    }

    private void UnbindLanguage()
    {
        if (!languageBound)
        {
            return;
        }

        GameLocalization.LanguageChanged -= Refresh;
        languageBound = false;
    }

    private void BindHome()
    {
        if (homeBound || homeButton == null)
        {
            return;
        }

        homeButton.onClick.RemoveListener(HandleHome);
        homeButton.onClick.AddListener(HandleHome);
        homeBound = true;
    }

    private void HandleHome()
    {
        AudioManager.Instance?.PlaySfx(AudioSfxId.UiClick);
        SceneNavigator.GoToMainMenu();
    }

    private void HandleNodeClicked(int levelId)
    {
        TryStartLevel(levelId);
    }
}
