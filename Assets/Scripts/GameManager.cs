using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private BoardManager boardManager;
    [SerializeField] private LevelCatalog levelCatalog;
    [SerializeField] private bool lockPortraitOrientation = true;
    [SerializeField] private int startingLevelId = 1;

    public BoardManager Board => boardManager;
    public LevelSession Session { get; private set; }
    public ProgressSaveService Progress { get; private set; }
    public GameState State => Session != null ? Session.State : GameState.Initializing;
    public int CurrentLevelId { get; private set; } = 1;
    public int BestScore => GetRecord().bestScore;
    public int BestStars => GetRecord().bestStars;
    public bool IsDevelopmentTestMode { get; private set; }
    private int levelIdBeforeDevelopment = 1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetDevelopmentTestStateForPlayMode()
    {
        GameManager[] managers = FindObjectsByType<GameManager>(FindObjectsInactive.Include);
        for (int i = 0; i < managers.Length; i++)
        {
            managers[i].ResetDevelopmentTestState();
        }
    }

    private void Awake()
    {
        ResetDevelopmentTestState();

        if (lockPortraitOrientation)
        {
            ApplyPortraitLock();
        }

        if (boardManager == null)
        {
            boardManager = FindAnyObjectByType<BoardManager>();
        }

        Session = new LevelSession();
        Progress = new ProgressSaveService(new PlayerPrefsProgressStore());
        CurrentLevelId = GameSession.ResolveGameplayStartLevel(Progress.Data);
        if (!ProductionProgress.IsProductionLevel(CurrentLevelId) || !Progress.Data.IsUnlocked(CurrentLevelId))
        {
            CurrentLevelId = ProductionProgress.GetContinueLevel(Progress.Data);
        }
    }

    private void OnEnable()
    {
        if (boardManager == null)
        {
            return;
        }

        boardManager.SuccessfulActionStarted += HandleSuccessfulActionStarted;
        boardManager.ResolutionCompleted += HandleResolutionCompleted;
        boardManager.ClearWaveStarted += HandleClearWaveStarted;
        boardManager.GemCollected += HandleGemCollected;
        boardManager.SpecialGemActivated += HandleSpecialGemActivated;
        boardManager.IceDestroyed += HandleIceDestroyed;
        boardManager.ScoreChanged += HandleScoreChanged;
        boardManager.ComboChanged += HandleComboChanged;
        boardManager.MovesChanged += HandleMovesChanged;
        boardManager.MatchesCleared += HandleMatchesCleared;
        boardManager.BoardSettled += HandleBoardSettled;
        BindAudio();
    }

    private void BindAudio()
    {
        AudioManager audio = AudioManager.Ensure();
        AudioDirector director = audio.GetComponent<AudioDirector>();
        if (director == null)
        {
            director = audio.gameObject.AddComponent<AudioDirector>();
        }

        director.Bind(this);
        audio.PlayMusic();
    }

    private void Start()
    {
        ResetDevelopmentTestState();
        GameSession.MarkScreen(MenuScreen.Gameplay);
        StartLevel(GameSession.ResolveGameplayStartLevel(Progress.Data));
    }

    private void ResetDevelopmentTestState()
    {
        IsDevelopmentTestMode = false;
        levelIdBeforeDevelopment = Mathf.Max(1, startingLevelId);
    }

    private void OnDisable()
    {
        AudioManager audio = AudioManager.Instance;
        if (audio != null)
        {
            AudioDirector director = audio.GetComponent<AudioDirector>();
            director?.Unbind();
        }

        if (boardManager == null)
        {
            return;
        }

        boardManager.SuccessfulActionStarted -= HandleSuccessfulActionStarted;
        boardManager.ResolutionCompleted -= HandleResolutionCompleted;
        boardManager.ClearWaveStarted -= HandleClearWaveStarted;
        boardManager.GemCollected -= HandleGemCollected;
        boardManager.SpecialGemActivated -= HandleSpecialGemActivated;
        boardManager.IceDestroyed -= HandleIceDestroyed;
        boardManager.ScoreChanged -= HandleScoreChanged;
        boardManager.ComboChanged -= HandleComboChanged;
        boardManager.MovesChanged -= HandleMovesChanged;
        boardManager.MatchesCleared -= HandleMatchesCleared;
        boardManager.BoardSettled -= HandleBoardSettled;
    }

    public void StartLevel(int levelId)
    {
        if (boardManager == null || Session == null)
        {
            return;
        }

        if (!ProductionProgress.IsProductionLevel(levelId))
        {
            levelId = ProductionProgress.ResolveReplayLevel(levelId, GameSession.LastProductionLevelId, Progress.Data);
        }

        LevelDefinition definition = ResolveLevel(levelId);
        if (!ProductionProgress.IsProductionLevel(definition.levelId) || !Progress.Data.IsUnlocked(definition.levelId))
        {
            definition = ResolveLevel(ProductionProgress.FirstLevelId);
        }

        CurrentLevelId = definition.levelId;
        GameSession.RememberProductionLevel(CurrentLevelId);
        Session.Begin(definition);
        boardManager.ReplaceScoreModel(Session.Score);
        boardManager.SetSessionInputLocked(false);
        boardManager.StartLevel(definition);
        Session.Objectives.RegisterScore(Session.Score.Score);
    }

    public void RestartLevel()
    {
        LevelDefinition current = Session != null ? Session.Level : null;
        int currentId = current != null ? current.levelId : CurrentLevelId;
        if (IsDevelopmentTestMode)
        {
            if (currentId == FrozenTileTestLibrary.DevelopmentLevelId)
            {
                StartDevelopmentLevel(FrozenTileTestLibrary.Create());
                return;
            }

            if (current != null && current.IsValid())
            {
                StartDevelopmentLevel(current);
                return;
            }
        }

        int replayId = ProductionProgress.ResolveReplayLevel(CurrentLevelId, GameSession.LastProductionLevelId, Progress != null ? Progress.Data : null);
        StartLevel(replayId);
    }

    public void StartFrozenTileTest()
    {
        StartDevelopmentLevel(FrozenTileTestLibrary.Create());
    }

    public void StartDevelopmentLevel(LevelDefinition definition)
    {
        if (boardManager == null || Session == null || definition == null || !definition.IsValid())
        {
            return;
        }

        if (!IsDevelopmentTestMode)
        {
            levelIdBeforeDevelopment = CurrentLevelId;
        }

        IsDevelopmentTestMode = true;
        if (ProductionProgress.IsProductionLevel(definition.levelId))
        {
            CurrentLevelId = definition.levelId;
            GameSession.RememberProductionLevel(definition.levelId);
        }

        Session.Begin(definition);
        boardManager.ReplaceScoreModel(Session.Score);
        boardManager.SetSessionInputLocked(false);
        boardManager.StartLevel(definition);
        Session.Objectives.RegisterScore(Session.Score.Score);
    }

    public void RestoreNormalGameplay()
    {
        IsDevelopmentTestMode = false;
        StartLevel(ProductionProgress.ResolveReplayLevel(levelIdBeforeDevelopment, GameSession.LastProductionLevelId, Progress != null ? Progress.Data : null));
    }

    public bool TryStartNextLevel()
    {
        int nextLevelId = GetNextLevelId();
        if (State != GameState.Won || nextLevelId <= 0 || !Progress.Data.IsUnlocked(nextLevelId))
        {
            return false;
        }

        StartLevel(nextLevelId);
        return true;
    }

    public int GetNextLevelId()
    {
        if (levelCatalog != null)
        {
            return levelCatalog.GetNextLevelId(CurrentLevelId);
        }

        int next = CurrentLevelId + 1;
        return next <= DefaultLevelLibrary.LevelCount ? next : -1;
    }

    public LevelDefinition GetCurrentLevel()
    {
        return Session != null ? Session.Level : ResolveLevel(CurrentLevelId);
    }

    private LevelDefinition ResolveLevel(int levelId)
    {
        if (levelCatalog != null)
        {
            LevelDefinition fromCatalog = levelCatalog.GetDefinition(levelId);
            if (fromCatalog != null && fromCatalog.IsValid())
            {
                return fromCatalog;
            }
        }

        return DefaultLevelLibrary.Create(levelId);
    }

    private LevelProgressRecord GetRecord()
    {
        if (Progress == null || Progress.Data == null)
        {
            return new LevelProgressRecord { levelId = CurrentLevelId };
        }

        return Progress.Data.GetOrCreate(CurrentLevelId);
    }

    private static void ApplyPortraitLock()
    {
        Screen.autorotateToPortrait = true;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToLandscapeLeft = false;
        Screen.autorotateToLandscapeRight = false;
        Screen.orientation = ScreenOrientation.Portrait;
    }

    private void HandleSuccessfulActionStarted()
    {
        Session?.NotifyResolutionStarted();
        boardManager?.SetSessionInputLocked(true);
    }

    private void HandleResolutionCompleted()
    {
        if (Session == null)
        {
            boardManager?.ReleaseInputLock();
            return;
        }

        Session.Objectives.RegisterScore(Session.Score.Score);
        GameState outcome = Session.EvaluateAfterResolution();
        if (outcome == GameState.Won)
        {
            if (!IsDevelopmentTestMode)
            {
                int nextLevelId = GetNextLevelId();
                Progress.RecordWin(CurrentLevelId, Session.Score.Score, Session.AwardedStars, nextLevelId > 0 ? nextLevelId : CurrentLevelId);
            }

            boardManager.SetSessionInputLocked(true);
        }
        else if (outcome == GameState.Lost)
        {
            boardManager.SetSessionInputLocked(true);
        }
        else
        {
            boardManager.SetSessionInputLocked(false);
        }

        boardManager.ReleaseInputLock();
        if (outcome == GameState.Won || outcome == GameState.Lost)
        {
            boardManager.SetSessionInputLocked(true);
        }
    }

    private void HandleClearWaveStarted()
    {
        Session?.Objectives.ResetWaveDedup();
    }

    private void HandleGemCollected(int cellKey, Gem.GemType color)
    {
        Session?.Objectives.RegisterCollectedGem(cellKey, color);
    }

    private void HandleSpecialGemActivated(int cellKey, SpecialGemType special)
    {
        Session?.Objectives.RegisterSpecialActivation(cellKey, special);
    }

    private void HandleIceDestroyed(int cellKey)
    {
        Session?.Objectives.RegisterClearedIce(cellKey);
    }

    private void HandleMatchesCleared(int clearedCount)
    {
    }

    private void HandleBoardSettled()
    {
    }

    private void HandleScoreChanged(int score)
    {
        Session?.Objectives.RegisterScore(score);
    }

    private void HandleComboChanged(int combo)
    {
    }

    private void HandleMovesChanged(int remainingMoves)
    {
    }
}
