using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[ExecuteAlways]
public sealed class GameplayHud : MonoBehaviour
{
    private const int MaxObjectiveSlots = 4;
    private const float ObjectiveSlotSpacing = 230f;

    [SerializeField] private GameManager gameManager;
    [SerializeField] private GemVisualLibrary gemLibrary;
    [SerializeField] private ObstacleVisualLibrary obstacleLibrary;
    [SerializeField] private Sprite victoryPanelSprite;
    [SerializeField] private Sprite defeatPanelSprite;
    [SerializeField] private Sprite homeButtonSprite;

    private bool built;
    private bool subscribed;
    private LevelSession boundSession;
    private BoardManager boundBoard;

    private TextMeshProUGUI titleText;
    private TextMeshProUGUI levelText;
    private TextMeshProUGUI movesLabel;
    private TextMeshProUGUI movesValue;
    private TextMeshProUGUI scoreLabel;
    private TextMeshProUGUI scoreValue;
    private TextMeshProUGUI bestScoreText;
    private TextMeshProUGUI comboText;
    private TextMeshProUGUI objectivesTitle;
    private TextMeshProUGUI developmentText;
    private readonly ObjectiveSlot[] objectiveSlots = new ObjectiveSlot[MaxObjectiveSlots];
    private readonly Image[] starImages = new Image[3];

    private GameObject resultRoot;
    private ResultScreenView resultScreen;
    private Button homeButton;
    private bool resultEffectsPlayed;
    private bool lastResultWasVictory;
    private bool homeBound;
    private bool languageBound;

    public int DisplayedMoves { get; private set; }
    public int DisplayedScore { get; private set; }
    public int DisplayedBestScore { get; private set; }
    public int DisplayedStars { get; private set; }
    public int DisplayedObjectiveCount { get; private set; }
    public string DisplayedLevelName { get; private set; }
    public bool IsBound => subscribed;
    public int VisibleObjectiveSlotCount { get; private set; }
    public bool StarIconsUseSprites
    {
        get
        {
            for (int i = 0; i < starImages.Length; i++)
            {
                if (starImages[i] == null || starImages[i].sprite == null)
                {
                    return false;
                }
            }

            return starImages[0] != null;
        }
    }

    public bool IsResultVisible => resultScreen != null && resultScreen.IsVisible;
    public bool IsVictoryResult => resultScreen != null && resultScreen.IsVictory;
    public int DisplayedResultStars => resultScreen != null ? resultScreen.DisplayedStars : 0;
    public int DisplayedResultScore => resultScreen != null ? resultScreen.DisplayedScore : 0;
    public int DisplayedResultBestScore => resultScreen != null ? resultScreen.DisplayedBestScore : 0;
    public string DisplayedResultTitle => resultScreen != null ? resultScreen.DisplayedTitle : string.Empty;
    public string DisplayedResultDetail => resultScreen != null ? resultScreen.DisplayedDetail : string.Empty;
    public string DisplayedResultObjectives => resultScreen != null ? resultScreen.DisplayedObjectives : string.Empty;
    public string DisplayedResultScoreLabel => resultScreen != null ? resultScreen.DisplayedScoreLabel : string.Empty;
    public string DisplayedResultBestScoreLabel => resultScreen != null ? resultScreen.DisplayedBestScoreLabel : string.Empty;
    public string DisplayedRestartLabel => resultScreen != null ? resultScreen.DisplayedRestartLabel : string.Empty;
    public string DisplayedNextLevelLabel => resultScreen != null ? resultScreen.DisplayedNextLevelLabel : string.Empty;
    public bool IsNextLevelButtonVisible => resultScreen != null && resultScreen.IsNextLevelVisible;
    public bool IsRestartButtonVisible => resultScreen != null && resultScreen.IsRestartVisible;
    public bool ResultArtworkUsesSprite => resultScreen != null && resultScreen.HasArtwork;
    public bool ResultArtworkPreservesAspect => resultScreen != null && resultScreen.PreservesArtworkAspect;
    public int ResultCallbackCount => resultScreen != null ? resultScreen.BoundCallbackCount : 0;
    public int ResultOverlayCount => CountNamedChildren("ResultOverlay");
    public bool HomeButtonUsesSprite => homeButton != null && homeButton.GetComponent<Image>() != null && homeButton.GetComponent<Image>().sprite != null;
    public Sprite AssignedHomeButtonSprite => homeButtonSprite;

    public void AssignHomeButtonSprite(Sprite sprite)
    {
        homeButtonSprite = sprite;
    }

    public void Bind(GameManager manager)
    {
        Unbind();
        gameManager = manager;
        BuildIfNeeded();
        Subscribe();
        BindLanguage();
        Refresh();
    }

    public void BuildIfNeeded()
    {
        if (!this)
        {
            return;
        }

        if (built && titleText != null && StarIconsUseSprites && resultScreen != null && homeButton != null)
        {
            return;
        }

        Build();
        built = true;
    }

    public void Rebuild()
    {
        built = false;
        BuildIfNeeded();
        Refresh();
    }

    public void InvokeResultRestart()
    {
        resultScreen?.InvokeRestart();
    }

    public void InvokeResultNextLevel()
    {
        resultScreen?.InvokeNextLevel();
    }

    public bool IsObjectiveComplete(int index)
    {
        if (index < 0 || index >= DisplayedObjectiveCount)
        {
            return false;
        }

        return objectiveSlots[index].Complete;
    }

    public int GetObjectiveRemaining(int index)
    {
        if (index < 0 || index >= DisplayedObjectiveCount)
        {
            return 0;
        }

        return objectiveSlots[index].Remaining;
    }

    public bool IsObjectiveSlotVisible(int index)
    {
        if (index < 0 || index >= MaxObjectiveSlots || objectiveSlots[index] == null || objectiveSlots[index].Root == null)
        {
            return false;
        }

        return objectiveSlots[index].Root.activeSelf;
    }

    public float GetObjectiveSlotAnchoredX(int index)
    {
        if (index < 0 || index >= MaxObjectiveSlots || objectiveSlots[index] == null || objectiveSlots[index].Rect == null)
        {
            return 0f;
        }

        return objectiveSlots[index].Rect.anchoredPosition.x;
    }

    public bool IsCompletionMarkVisible(int index)
    {
        if (index < 0 || index >= DisplayedObjectiveCount || objectiveSlots[index] == null || objectiveSlots[index].CompleteMark == null)
        {
            return false;
        }

        return objectiveSlots[index].CompleteMark.enabled && objectiveSlots[index].CompleteMark.gameObject.activeSelf;
    }

    public string GetObjectiveCountLabel(int index)
    {
        if (index < 0 || index >= DisplayedObjectiveCount || objectiveSlots[index] == null || objectiveSlots[index].Count == null)
        {
            return string.Empty;
        }

        return objectiveSlots[index].Count.text ?? string.Empty;
    }

    public bool IsStarEarned(int index)
    {
        return index >= 0 && index < DisplayedStars;
    }

    private void Awake()
    {
        BuildIfNeeded();
    }

    private void OnEnable()
    {
        BuildIfNeeded();
        if (gameManager == null)
        {
            gameManager = FindAnyObjectByType<GameManager>();
        }

        Subscribe();
        BindLanguage();
        Refresh();
    }

    private void Start()
    {
        if (gameManager == null)
        {
            gameManager = FindAnyObjectByType<GameManager>();
        }

        Subscribe();
        Refresh();
    }

    private void OnDisable()
    {
        UnbindSubscriptions();
        UnbindLanguage();
    }

    private void OnDestroy()
    {
        UnbindSubscriptions();
        UnbindLanguage();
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

    private void HandleLanguageChanged()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (!this)
        {
            return;
        }

        BuildIfNeeded();
        Subscribe();
        if (gameManager == null)
        {
            SetText(titleText, GameLocalization.Get(LocKeys.Title));
            SetText(movesLabel, GameLocalization.Get(LocKeys.Moves));
            SetText(scoreLabel, GameLocalization.Get(LocKeys.Score));
            SetText(objectivesTitle, GameLocalization.Get(LocKeys.Objectives));
            resultScreen?.RefreshLocalization();
            return;
        }

        LevelDefinition level = gameManager.GetCurrentLevel();
        BoardManager board = gameManager.Board;
        int moves = board != null ? board.RemainingMoves : 0;
        int score = board != null ? board.Score : 0;
        int combo = board != null ? board.Combo : 0;
        int bestScore = gameManager.BestScore;

        DisplayedMoves = moves;
        DisplayedScore = score;
        DisplayedBestScore = bestScore;
        DisplayedStars = HudLayout.PreviewStars(score, level);
        DisplayedLevelName = level != null
            ? GameLocalization.GetLevelDisplayName(level.levelId, level.levelName)
            : string.Empty;

        SetText(titleText, GameLocalization.Get(LocKeys.Title));
        SetText(levelText, level != null
            ? $"{GameLocalization.Get(LocKeys.Level)} {level.levelId}  ·  {DisplayedLevelName}"
            : GameLocalization.Get(LocKeys.Level));
        SetText(movesLabel, GameLocalization.Get(LocKeys.Moves));
        SetText(movesValue, moves.ToString());
        SetText(scoreLabel, GameLocalization.Get(LocKeys.Score));
        SetText(scoreValue, score.ToString());
        SetText(bestScoreText, bestScore > 0
            ? $"{GameLocalization.Get(LocKeys.BestScore)}  {bestScore}"
            : string.Empty);
        SetText(comboText, combo > 1 ? $"{GameLocalization.Get(LocKeys.Combo)}  {combo}" : string.Empty);
        SetText(objectivesTitle, GameLocalization.Get(LocKeys.Objectives));
        SetText(developmentText, gameManager.IsDevelopmentTestMode ? GameLocalization.Get(LocKeys.DevelopmentTest) : string.Empty);

        RefreshStars(DisplayedStars);
        RefreshObjectives();
        RefreshResult();
    }

    private void RefreshObjectives()
    {
        DisplayedObjectiveCount = 0;
        VisibleObjectiveSlotCount = 0;
        LevelSession session = gameManager != null ? gameManager.Session : null;
        int count = session != null ? session.Objectives.Objectives.Count : 0;
        DisplayedObjectiveCount = Mathf.Min(count, MaxObjectiveSlots);
        VisibleObjectiveSlotCount = DisplayedObjectiveCount;

        float startX = DisplayedObjectiveCount > 0
            ? -((DisplayedObjectiveCount - 1) * ObjectiveSlotSpacing) * 0.5f
            : 0f;

        for (int i = 0; i < MaxObjectiveSlots; i++)
        {
            ObjectiveSlot slot = objectiveSlots[i];
            if (slot == null || slot.Root == null)
            {
                continue;
            }

            bool visible = i < DisplayedObjectiveCount;
            slot.Root.SetActive(visible);
            if (!visible)
            {
                slot.Complete = false;
                slot.Remaining = 0;
                SetCompletionVisual(slot, false);
                continue;
            }

            slot.Rect.anchoredPosition = new Vector2(startX + i * ObjectiveSlotSpacing, 28f);
            ObjectiveProgress objective = session.Objectives.Objectives[i];
            slot.Complete = objective.IsComplete;
            slot.Remaining = objective.Remaining;
            slot.Icon.sprite = ResolveObjectiveSprite(objective.Definition);
            slot.Icon.enabled = slot.Icon.sprite != null;
            SetText(slot.Label, GameLocalization.DescribeObjective(objective.Definition));
            SetText(slot.Count, objective.Remaining.ToString());
            slot.Count.color = objective.IsComplete ? HudLayout.GoldSoft : HudLayout.TextPrimary;
            SetCompletionVisual(slot, objective.IsComplete);
        }
    }

    private static void SetCompletionVisual(ObjectiveSlot slot, bool complete)
    {
        if (slot.Count != null)
        {
            slot.Count.gameObject.SetActive(!complete);
        }

        if (slot.CompleteMark != null)
        {
            slot.CompleteMark.gameObject.SetActive(complete);
            slot.CompleteMark.enabled = complete;
        }
    }

    private void RefreshStars(int stars)
    {
        Sprite starSprite = HudFactory.GetStarSprite();
        for (int i = 0; i < starImages.Length; i++)
        {
            if (starImages[i] == null)
            {
                continue;
            }

            starImages[i].sprite = starSprite;
            starImages[i].preserveAspect = true;
            starImages[i].color = i < stars ? HudLayout.Gold : new Color(HudLayout.Gold.r, HudLayout.Gold.g, HudLayout.Gold.b, 0.28f);
        }
    }

    private void RefreshResult()
    {
        bool show = gameManager != null && (gameManager.State == GameState.Won || gameManager.State == GameState.Lost);
        if (!show)
        {
            resultScreen?.Hide();
            resultEffectsPlayed = false;
            return;
        }

        EnsureResultScreen();
        gameManager.Board?.SetSessionInputLocked(true);

        bool won = gameManager.State == GameState.Won;
        bool playEffects = !resultEffectsPlayed || lastResultWasVictory != won;
        if (won)
        {
            int stars = gameManager.Session != null ? gameManager.Session.AwardedStars : 0;
            int score = gameManager.Board != null ? gameManager.Board.Score : DisplayedScore;
            int bestScore = Mathf.Max(gameManager.BestScore, score);
            resultScreen.ShowVictory(stars, score, bestScore, HasNextCampaignLevel(), gameManager.IsDevelopmentTestMode);
        }
        else
        {
            resultScreen.ShowDefeat(BuildObjectiveProgressText(), gameManager.IsDevelopmentTestMode);
        }

        if (playEffects)
        {
            PlayResultEffects(won);
            resultEffectsPlayed = true;
            lastResultWasVictory = won;
        }
    }

    private void PlayResultEffects(bool victory)
    {
        VisualEffectsController effects = gameManager != null && gameManager.Board != null
            ? gameManager.Board.GetComponent<VisualEffectsController>()
            : null;
        if (effects == null)
        {
            return;
        }

        if (victory)
        {
            effects.PlayVictoryCelebration();
            int stars = resultScreen != null ? resultScreen.DisplayedStars : 0;
            for (int i = 0; i < stars; i++)
            {
                effects.PlayStarSparkle(new Vector3((i - 1) * 0.45f, 1.1f, 0f));
            }
        }
        else
        {
            effects.PlayDefeatTransition();
        }
    }

    private string BuildObjectiveProgressText()
    {
        LevelSession session = gameManager != null ? gameManager.Session : null;
        if (session == null || session.Objectives == null)
        {
            return string.Empty;
        }

        System.Text.StringBuilder builder = new System.Text.StringBuilder();
        int count = session.Objectives.Objectives.Count;
        for (int i = 0; i < count; i++)
        {
            ObjectiveProgress objective = session.Objectives.Objectives[i];
            if (i > 0)
            {
                builder.Append('\n');
            }

            builder.Append(GameLocalization.DescribeObjective(objective.Definition));
            builder.Append("  ");
            builder.Append(objective.Current);
            builder.Append('/');
            builder.Append(objective.Target);
        }

        return builder.ToString();
    }

    private void EnsureResultScreen()
    {
        if (resultScreen != null)
        {
            resultScreen.EnsureBuilt(
                ResolveVictorySprite(),
                ResolveDefeatSprite(),
                HandleRestart,
                HandleNextLevel,
                HandleRestore);
            resultScreen.BindMainMenu(HandleHome);
            return;
        }

        CreateResultPanel(GetComponent<RectTransform>());
    }

    private void Subscribe()
    {
        if (!this || gameManager == null)
        {
            return;
        }

        BoardManager board = gameManager.Board;
        LevelSession session = gameManager.Session;
        if (subscribed && boundBoard == board && boundSession == session)
        {
            return;
        }

        UnbindSubscriptions();
        boundBoard = board;
        boundSession = session;

        if (boundBoard != null)
        {
            boundBoard.ScoreChanged += HandleScoreChanged;
            boundBoard.MovesChanged += HandleMovesChanged;
            boundBoard.ComboChanged += HandleComboChanged;
            boundBoard.ResolutionCompleted += HandleResolutionCompleted;
        }

        if (boundSession != null)
        {
            boundSession.StateChanged += HandleStateChanged;
            if (boundSession.Objectives != null)
            {
                boundSession.Objectives.ProgressChanged += HandleObjectiveProgress;
            }
        }

        subscribed = boundBoard != null || boundSession != null;
    }

    private void Unbind()
    {
        UnbindSubscriptions();
        gameManager = null;
    }

    private void UnbindSubscriptions()
    {
        BoardManager board = boundBoard;
        LevelSession session = boundSession;

        if (board != null)
        {
            board.ScoreChanged -= HandleScoreChanged;
            board.MovesChanged -= HandleMovesChanged;
            board.ComboChanged -= HandleComboChanged;
            board.ResolutionCompleted -= HandleResolutionCompleted;
        }

        if (session != null)
        {
            session.StateChanged -= HandleStateChanged;
            if (session.Objectives != null)
            {
                session.Objectives.ProgressChanged -= HandleObjectiveProgress;
            }
        }

        boundBoard = null;
        boundSession = null;
        subscribed = false;
    }

    private bool CanHandleGameplayEvent()
    {
        return this && isActiveAndEnabled;
    }

    private void HandleScoreChanged(int score)
    {
        if (!CanHandleGameplayEvent())
        {
            return;
        }

        Refresh();
    }

    private void HandleMovesChanged(int moves)
    {
        if (!CanHandleGameplayEvent())
        {
            return;
        }

        Refresh();
    }

    private void HandleComboChanged(int combo)
    {
        if (!CanHandleGameplayEvent())
        {
            return;
        }

        Refresh();
    }

    private void HandleResolutionCompleted()
    {
        if (!CanHandleGameplayEvent())
        {
            return;
        }

        Refresh();
    }

    private void HandleStateChanged(GameState state)
    {
        if (!CanHandleGameplayEvent())
        {
            return;
        }

        Refresh();
    }

    private void HandleObjectiveProgress()
    {
        if (!CanHandleGameplayEvent())
        {
            return;
        }

        Refresh();
    }

    private Sprite ResolveObjectiveSprite(ObjectiveDefinition definition)
    {
        if (definition == null)
        {
            return null;
        }

        GemVisualLibrary gems = gemLibrary != null ? gemLibrary : FindGemLibrary();
        ObstacleVisualLibrary ice = obstacleLibrary != null ? obstacleLibrary : FindIceLibrary();
        switch (definition.type)
        {
            case ObjectiveType.CollectColor:
                return gems != null ? gems.GetSprite(definition.color, SpecialGemType.None) : null;
            case ObjectiveType.ActivateSpecialGem:
                if (gems == null)
                {
                    return null;
                }

                if (definition.specialKind == SpecialObjectiveKind.Bomb)
                {
                    return gems.GetSprite(Gem.GemType.Red, SpecialGemType.Bomb);
                }

                if (definition.specialKind == SpecialObjectiveKind.RoyalOrb)
                {
                    return gems.GetSprite(Gem.GemType.Red, SpecialGemType.RoyalOrb);
                }

                return gems.GetSprite(Gem.GemType.Red, SpecialGemType.RocketHorizontal);
            case ObjectiveType.ClearIce:
                return ice != null ? ice.IceLevel1 : null;
            default:
                return gems != null ? gems.GetSprite(Gem.GemType.Yellow, SpecialGemType.None) : null;
        }
    }

    private static GemVisualLibrary FindGemLibrary()
    {
        Gem gem = FindAnyObjectByType<Gem>();
        return gem != null ? gem.VisualLibrary : null;
    }

    private static ObstacleVisualLibrary FindIceLibrary()
    {
        ObstacleVisualRenderer renderer = FindAnyObjectByType<ObstacleVisualRenderer>();
        return renderer != null ? renderer.Library : null;
    }

    private void Build()
    {
        if (!this)
        {
            return;
        }

        ClearBuiltChildren();
        RectTransform root = GetComponent<RectTransform>();
        CreateTopBar(root);
        CreateObjectiveBar(root);
        CreateReservedSlots(root);
        CreateHomeButton(root);
        CreateResultPanel(root);
    }

    private void ClearBuiltChildren()
    {
        if (!this)
        {
            return;
        }

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = transform.GetChild(i).gameObject;
            if (Application.isPlaying)
            {
                Destroy(child);
            }
            else
            {
                DestroyImmediate(child);
            }
        }

        titleText = null;
        resultRoot = null;
        resultScreen = null;
        homeButton = null;
        homeBound = false;
        for (int i = 0; i < starImages.Length; i++)
        {
            starImages[i] = null;
        }

        for (int i = 0; i < objectiveSlots.Length; i++)
        {
            objectiveSlots[i] = null;
        }
    }

    private void CreateTopBar(RectTransform root)
    {
        RectTransform panel = CreatePanel(root, "TopBar", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(-HudLayout.BarHorizontalMargin * 2f, HudLayout.TopBarHeight));
        titleText = CreateText(panel, "Title", 42f, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(640f, 52f));
        levelText = CreateText(panel, "Level", 28f, FontStyles.Normal, TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0f, -68f), new Vector2(900f, 40f));
        developmentText = CreateText(panel, "Development", 22f, FontStyles.Italic, TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0f, -104f), new Vector2(900f, 30f));

        RectTransform movesCard = CreatePanel(panel, "MovesCard", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(HudLayout.SidePadding, 24f), new Vector2(300f, 132f));
        movesLabel = CreateText(movesCard, "MovesLabel", 22f, FontStyles.Normal, TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0f, -12f), new Vector2(280f, 30f));
        movesValue = CreateText(movesCard, "MovesValue", 64f, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 0f), new Vector2(0f, 16f), new Vector2(280f, 78f));

        RectTransform scoreCard = CreatePanel(panel, "ScoreCard", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-HudLayout.SidePadding, 24f), new Vector2(300f, 132f));
        scoreLabel = CreateText(scoreCard, "ScoreLabel", 22f, FontStyles.Normal, TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0f, -12f), new Vector2(280f, 30f));
        scoreValue = CreateText(scoreCard, "ScoreValue", 56f, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 0f), new Vector2(0f, 16f), new Vector2(280f, 78f));

        bestScoreText = CreateText(panel, "BestScore", 22f, FontStyles.Normal, TextAlignmentOptions.Center, new Vector2(0.5f, 0f), new Vector2(0f, 78f), new Vector2(420f, 30f));
        comboText = CreateText(panel, "Combo", 22f, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 0f), new Vector2(0f, 48f), new Vector2(300f, 28f));

        for (int i = 0; i < starImages.Length; i++)
        {
            starImages[i] = CreateStar(panel, i);
        }
    }

    private void CreateObjectiveBar(RectTransform root)
    {
        RectTransform panel = CreatePanel(root, "ObjectiveBar", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 0f), new Vector2(-HudLayout.BarHorizontalMargin * 2f, HudLayout.BottomBarHeight));
        objectivesTitle = CreateText(panel, "ObjectivesTitle", 28f, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0f, -16f), new Vector2(600f, 36f));

        for (int i = 0; i < MaxObjectiveSlots; i++)
        {
            objectiveSlots[i] = CreateObjectiveSlot(panel, i);
        }
    }

    private void CreateReservedSlots(RectTransform root)
    {
        RectTransform lives = CreateEmptySlot(root, "LivesReserved", new Vector2(0f, 1f), new Vector2(24f, -24f), new Vector2(120f, 48f));
        RectTransform settings = CreateEmptySlot(root, "SettingsReserved", new Vector2(1f, 1f), new Vector2(-24f, -24f), new Vector2(120f, 48f));
        lives.gameObject.SetActive(true);
        settings.gameObject.SetActive(true);
    }

    private void CreateHomeButton(RectTransform root)
    {
        GameObject buttonObject = new GameObject("GameplayHomeButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(MenuPressAnimator));
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.SetParent(root, false);
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(78f, -78f);
        rect.sizeDelta = new Vector2(96f, 96f);
        Image image = buttonObject.GetComponent<Image>();
        image.sprite = ResolveHomeButtonSprite();
        image.preserveAspect = true;
        image.raycastTarget = true;
        image.color = Color.white;
        homeButton = buttonObject.GetComponent<Button>();
        homeButton.transition = Selectable.Transition.None;
        BindHomeButton();
    }

    private void BindHomeButton()
    {
        if (homeBound || homeButton == null)
        {
            return;
        }

        homeButton.onClick.RemoveListener(HandleHome);
        homeButton.onClick.AddListener(HandleHome);
        homeBound = true;
    }

    public void InvokeHome()
    {
        HandleHome();
    }

    private void HandleHome()
    {
        AudioManager.Instance?.PlaySfx(AudioSfxId.UiClick);
        SceneNavigator.GoToMainMenu();
    }

    private void CreateResultPanel(RectTransform root)
    {
        DestroyNamedChildren("ResultOverlay");
        resultRoot = new GameObject("ResultOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup), typeof(ResultScreenView));
        RectTransform overlay = resultRoot.GetComponent<RectTransform>();
        overlay.SetParent(root, false);
        overlay.anchorMin = Vector2.zero;
        overlay.anchorMax = Vector2.one;
        overlay.offsetMin = Vector2.zero;
        overlay.offsetMax = Vector2.zero;
        resultScreen = resultRoot.GetComponent<ResultScreenView>();
        resultScreen.EnsureBuilt(
            ResolveVictorySprite(),
            ResolveDefeatSprite(),
            HandleRestart,
            HandleNextLevel,
            HandleRestore);
        resultScreen.BindMainMenu(HandleHome);
        resultRoot.SetActive(false);
    }

    private Sprite ResolveHomeButtonSprite()
    {
        return homeButtonSprite != null ? homeButtonSprite : MenuArt.LoadHomeButton();
    }

    private Sprite ResolveVictorySprite()
    {
        return victoryPanelSprite != null ? victoryPanelSprite : ResultPanelArt.LoadVictorySprite();
    }

    private Sprite ResolveDefeatSprite()
    {
        return defeatPanelSprite != null ? defeatPanelSprite : ResultPanelArt.LoadDefeatSprite();
    }

    private int CountNamedChildren(string objectName)
    {
        int count = 0;
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).name == objectName)
            {
                count++;
            }
        }

        return count;
    }

    private void DestroyNamedChildren(string objectName)
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name != objectName)
            {
                continue;
            }

            if (Application.isPlaying)
            {
                Destroy(child.gameObject);
            }
            else
            {
                DestroyImmediate(child.gameObject);
            }
        }
    }

    private ObjectiveSlot CreateObjectiveSlot(RectTransform parent, int index)
    {
        GameObject containerObject = new GameObject("ObjectiveSlot" + index, typeof(RectTransform));
        RectTransform container = containerObject.GetComponent<RectTransform>();
        container.SetParent(parent, false);
        container.anchorMin = new Vector2(0.5f, 0f);
        container.anchorMax = new Vector2(0.5f, 0f);
        container.pivot = new Vector2(0.5f, 0f);
        container.anchoredPosition = new Vector2(0f, 28f);
        container.sizeDelta = new Vector2(210f, 200f);

        RectTransform slot = CreatePanel(container, "Objective" + index, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(210f, 200f));
        Image icon = CreateImage(slot, "Icon", new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(84f, 84f), Color.white);
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        TextMeshProUGUI label = CreateText(slot, "Label", 20f, FontStyles.Normal, TextAlignmentOptions.Center, new Vector2(0.5f, 0f), new Vector2(0f, 58f), new Vector2(190f, 48f));
        TextMeshProUGUI count = CreateText(slot, "Count", 32f, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 0f), new Vector2(0f, 16f), new Vector2(190f, 40f));
        Image completeMark = CreateImage(slot, "CompleteMark", new Vector2(0.5f, 0f), new Vector2(0f, 18f), new Vector2(36f, 36f), HudLayout.GoldSoft);
        completeMark.sprite = HudFactory.GetCheckSprite();
        completeMark.preserveAspect = true;
        completeMark.raycastTarget = false;
        completeMark.gameObject.SetActive(false);
        completeMark.enabled = false;
        containerObject.SetActive(false);
        return new ObjectiveSlot
        {
            Root = containerObject,
            Rect = container,
            Icon = icon,
            Label = label,
            Count = count,
            CompleteMark = completeMark
        };
    }

    private Image CreateStar(RectTransform parent, int index)
    {
        float x = (index - 1) * 46f;
        Image star = CreateImage(parent, "Star" + index, new Vector2(0.5f, 0f), new Vector2(x, 18f), new Vector2(34f, 34f), HudLayout.Gold);
        star.sprite = HudFactory.GetStarSprite();
        star.preserveAspect = true;
        star.raycastTarget = false;
        return star;
    }

    private RectTransform CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 size)
    {
        GameObject shadowObject = new GameObject(name + "Shadow", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform shadow = shadowObject.GetComponent<RectTransform>();
        shadow.SetParent(parent, false);
        shadow.anchorMin = anchorMin;
        shadow.anchorMax = anchorMax;
        shadow.pivot = pivot;
        shadow.anchoredPosition = anchoredPosition + new Vector2(0f, -6f);
        shadow.sizeDelta = size;
        Image shadowImage = shadowObject.GetComponent<Image>();
        shadowImage.sprite = HudFactory.GetRoundedSprite();
        shadowImage.type = Image.Type.Sliced;
        shadowImage.color = new Color(0f, 0f, 0f, 0.28f);
        shadowImage.raycastTarget = false;

        GameObject borderObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform border = borderObject.GetComponent<RectTransform>();
        border.SetParent(parent, false);
        border.anchorMin = anchorMin;
        border.anchorMax = anchorMax;
        border.pivot = pivot;
        border.anchoredPosition = anchoredPosition;
        border.sizeDelta = size;
        Image borderImage = borderObject.GetComponent<Image>();
        borderImage.sprite = HudFactory.GetRoundedSprite();
        borderImage.type = Image.Type.Sliced;
        borderImage.color = HudLayout.Gold;
        borderImage.raycastTarget = false;

        GameObject fillObject = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform fill = fillObject.GetComponent<RectTransform>();
        fill.SetParent(border, false);
        fill.anchorMin = Vector2.zero;
        fill.anchorMax = Vector2.one;
        fill.offsetMin = new Vector2(4f, 4f);
        fill.offsetMax = new Vector2(-4f, -4f);
        Image fillImage = fillObject.GetComponent<Image>();
        fillImage.sprite = HudFactory.GetRoundedSprite();
        fillImage.type = Image.Type.Sliced;
        fillImage.color = HudLayout.Navy;
        fillImage.raycastTarget = false;
        return fill;
    }

    private RectTransform CreateEmptySlot(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
    {
        GameObject slotObject = new GameObject(name, typeof(RectTransform));
        RectTransform rect = slotObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private TextMeshProUGUI CreateText(Transform parent, string name, float size, FontStyles style, TextAlignmentOptions alignment, Vector2 anchor, Vector2 position, Vector2 rectSize)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = rectSize;
        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        TMP_FontAsset font = HudFactory.GetUiFont();
        if (font != null)
        {
            text.font = font;
        }

        text.fontSize = size;
        text.fontStyle = style;
        text.alignment = alignment;
        text.color = HudLayout.TextPrimary;
        text.raycastTarget = false;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Ellipsis;
        return text;
    }

    private Image CreateImage(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, Color color)
    {
        GameObject imageObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, anchor.y);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        Image image = imageObject.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private Button CreateButton(Transform parent, string name, Vector2 anchor, Vector2 position, out TextMeshProUGUI label)
    {
        GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(280f, 72f);
        Image image = buttonObject.GetComponent<Image>();
        image.sprite = HudFactory.GetRoundedSprite();
        image.type = Image.Type.Sliced;
        image.color = HudLayout.Gold;
        image.raycastTarget = true;
        Button button = buttonObject.GetComponent<Button>();
        label = CreateText(rect, "Label", 28f, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(260f, 60f));
        label.color = HudLayout.NavyDeep;
        return button;
    }

    private void HandleRestart()
    {
        if (!CanHandleGameplayEvent())
        {
            return;
        }

        AudioManager.Instance?.PlaySfx(AudioSfxId.UiClick);
        gameManager?.RestartLevel();
        Refresh();
    }

    private void HandleNextLevel()
    {
        if (!CanHandleGameplayEvent())
        {
            return;
        }

        if (!HasNextCampaignLevel())
        {
            Refresh();
            return;
        }

        AudioManager.Instance?.PlaySfx(AudioSfxId.UiClick);
        gameManager?.TryStartNextLevel();
        Refresh();
    }

    private bool HasNextCampaignLevel()
    {
        if (gameManager == null)
        {
            return false;
        }

        LevelDefinition level = gameManager.GetCurrentLevel();
        int currentId = level != null ? level.levelId : gameManager.CurrentLevelId;
        return currentId >= 1 && currentId < DefaultLevelLibrary.LevelCount;
    }

    private void HandleRestore()
    {
        if (!CanHandleGameplayEvent())
        {
            return;
        }

        AudioManager.Instance?.PlaySfx(AudioSfxId.UiClick);
        gameManager?.RestoreNormalGameplay();
        Refresh();
    }

    private static void SetText(TextMeshProUGUI label, string value)
    {
        if (label != null)
        {
            label.text = value ?? string.Empty;
        }
    }

    private sealed class ObjectiveSlot
    {
        public GameObject Root;
        public RectTransform Rect;
        public Image Icon;
        public TextMeshProUGUI Label;
        public TextMeshProUGUI Count;
        public Image CompleteMark;
        public bool Complete;
        public int Remaining;
    }
}
