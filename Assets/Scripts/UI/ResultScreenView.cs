using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class ResultScreenView : MonoBehaviour
{
    private const float PopupDuration = 0.28f;
    private const float StarDuration = 0.22f;

    private CanvasGroup canvasGroup;
    private RectTransform panelRect;
    private Image overlayImage;
    private Image panelImage;
    private TextMeshProUGUI titleText;
    private TextMeshProUGUI scoreLabel;
    private TextMeshProUGUI scoreValue;
    private TextMeshProUGUI bestScoreLabel;
    private TextMeshProUGUI bestScoreValue;
    private TextMeshProUGUI detailText;
    private TextMeshProUGUI objectivesText;
    private readonly Image[] starImages = new Image[3];
    private readonly Image[] starSparkles = new Image[3];
    private Button restartButton;
    private Button nextLevelButton;
    private Button restoreButton;
    private Button mainMenuButton;
    private TextMeshProUGUI restartLabel;
    private TextMeshProUGUI nextLevelLabel;
    private TextMeshProUGUI restoreLabel;
    private TextMeshProUGUI mainMenuLabel;
    private UnityEngine.Events.UnityAction mainMenuAction;
    private Sprite victorySprite;
    private Sprite defeatSprite;
    private Coroutine popupRoutine;
    private Coroutine starRoutine;
    private bool built;
    private bool callbacksBound;
    private bool showing;
    private bool showingVictory;
    private bool applyingLayout;
    private bool languageBound;
    private bool lastShowNextLevel;
    private bool lastShowRestore;
    private string lastObjectiveProgress;

    public bool IsVisible => showing && gameObject.activeSelf;
    public bool IsVictory => showing && showingVictory;
    public int DisplayedStars { get; private set; }
    public int DisplayedScore { get; private set; }
    public int DisplayedBestScore { get; private set; }
    public string DisplayedTitle => titleText != null ? titleText.text : string.Empty;
    public string DisplayedObjectives => objectivesText != null ? objectivesText.text : string.Empty;
    public bool IsNextLevelVisible => IsVisible && nextLevelButton != null && nextLevelButton.gameObject.activeSelf;
    public bool IsRestartVisible => IsVisible && restartButton != null && restartButton.gameObject.activeSelf;
    public bool HasArtwork => panelImage != null && panelImage.sprite != null;
    public bool PreservesArtworkAspect => panelImage != null && panelImage.preserveAspect;
    public string DisplayedScoreLabel => scoreLabel != null ? scoreLabel.text : string.Empty;
    public string DisplayedBestScoreLabel => bestScoreLabel != null ? bestScoreLabel.text : string.Empty;
    public string DisplayedRestartLabel => restartLabel != null ? restartLabel.text : string.Empty;
    public string DisplayedNextLevelLabel => nextLevelLabel != null ? nextLevelLabel.text : string.Empty;
    public string DisplayedDetail => detailText != null ? detailText.text : string.Empty;
    public int BoundCallbackCount { get; private set; }

    public void EnsureBuilt(Sprite victory, Sprite defeat, UnityEngine.Events.UnityAction onRestart, UnityEngine.Events.UnityAction onNext, UnityEngine.Events.UnityAction onRestore)
    {
        victorySprite = victory != null ? victory : ResultPanelArt.LoadVictorySprite();
        defeatSprite = defeat != null ? defeat : ResultPanelArt.LoadDefeatSprite();
        if (!built)
        {
            Build();
            built = true;
        }
        else
        {
            ApplyPanelSprite(showingVictory);
        }

        BindCallbacks(onRestart, onNext, onRestore);
        BindLanguage();
        ApplyLayout();
    }

    public void BindMainMenu(UnityEngine.Events.UnityAction onMainMenu)
    {
        mainMenuAction = onMainMenu;
        if (mainMenuButton == null)
        {
            return;
        }

        mainMenuButton.onClick.RemoveAllListeners();
        if (onMainMenu != null)
        {
            mainMenuButton.onClick.AddListener(onMainMenu);
        }
    }

    public void ShowVictory(int stars, int score, int bestScore, bool showNextLevel, bool showRestore)
    {
        EnsureReady();
        bool replay = !showing || !showingVictory;
        showing = true;
        showingVictory = true;
        DisplayedStars = Mathf.Clamp(stars, 0, 3);
        DisplayedScore = score;
        DisplayedBestScore = bestScore;
        lastShowNextLevel = showNextLevel;
        lastShowRestore = showRestore;
        lastObjectiveProgress = string.Empty;
        gameObject.SetActive(true);
        ApplyPanelSprite(true);
        ApplyLayout();

        SetText(titleText, GameLocalization.Get(LocKeys.LevelCompleteBanner));
        SetText(scoreLabel, GameLocalization.Get(LocKeys.Score));
        SetText(scoreValue, score.ToString());
        SetText(bestScoreLabel, GameLocalization.Get(LocKeys.BestScore));
        SetText(bestScoreValue, bestScore.ToString());
        SetText(detailText, string.Empty);
        SetText(objectivesText, string.Empty);
        SetActive(scoreLabel, true);
        SetActive(scoreValue, true);
        SetActive(bestScoreLabel, true);
        SetActive(bestScoreValue, true);
        SetActive(detailText, false);
        SetActive(objectivesText, false);
        SetStarsVisible(true);
        RefreshStarVisuals(DisplayedStars, false);
        ConfigureButtons(true, showNextLevel, showRestore);
        if (replay)
        {
            PlayEntrance(true);
        }
        else
        {
            RefreshStarVisuals(DisplayedStars, true);
        }
    }

    public void ShowDefeat(string objectiveProgress, bool showRestore)
    {
        EnsureReady();
        bool replay = !showing || showingVictory;
        showing = true;
        showingVictory = false;
        DisplayedStars = 0;
        lastShowNextLevel = false;
        lastShowRestore = showRestore;
        lastObjectiveProgress = objectiveProgress ?? string.Empty;
        gameObject.SetActive(true);
        ApplyPanelSprite(false);
        ApplyLayout();

        SetText(titleText, GameLocalization.Get(LocKeys.LevelFailed));
        SetText(detailText, GameLocalization.Get(LocKeys.NoMovesLeft));
        SetText(objectivesText, objectiveProgress ?? string.Empty);
        SetText(scoreLabel, string.Empty);
        SetText(scoreValue, string.Empty);
        SetText(bestScoreLabel, string.Empty);
        SetText(bestScoreValue, string.Empty);
        SetActive(scoreLabel, false);
        SetActive(scoreValue, false);
        SetActive(bestScoreLabel, false);
        SetActive(bestScoreValue, false);
        SetActive(detailText, true);
        SetActive(objectivesText, true);
        SetStarsVisible(false);
        ConfigureButtons(false, false, showRestore);
        if (replay)
        {
            PlayEntrance(false);
        }
    }

    public void Hide()
    {
        StopAnimations();
        showing = false;
        showingVictory = false;
        if (gameObject.activeSelf)
        {
            gameObject.SetActive(false);
        }
    }

    public void InvokeRestart()
    {
        restartButton?.onClick.Invoke();
    }

    public void InvokeNextLevel()
    {
        nextLevelButton?.onClick.Invoke();
    }

    public void RefreshLocalization()
    {
        if (!showing)
        {
            return;
        }

        if (showingVictory)
        {
            SetText(titleText, GameLocalization.Get(LocKeys.LevelCompleteBanner));
            SetText(scoreLabel, GameLocalization.Get(LocKeys.Score));
            SetText(bestScoreLabel, GameLocalization.Get(LocKeys.BestScore));
            ConfigureButtons(true, lastShowNextLevel, lastShowRestore);
        }
        else
        {
            SetText(titleText, GameLocalization.Get(LocKeys.LevelFailed));
            SetText(detailText, GameLocalization.Get(LocKeys.NoMovesLeft));
            SetText(objectivesText, lastObjectiveProgress ?? string.Empty);
            ConfigureButtons(false, false, lastShowRestore);
        }
    }

    private void OnEnable()
    {
        BindLanguage();
    }

    private void OnDisable()
    {
        StopAnimations();
        UnbindLanguage();
    }

    private void OnDestroy()
    {
        StopAnimations();
        UnbindCallbacks();
        UnbindLanguage();
    }

    private void BindLanguage()
    {
        if (languageBound)
        {
            return;
        }

        GameLocalization.LanguageChanged += RefreshLocalization;
        languageBound = true;
    }

    private void UnbindLanguage()
    {
        if (!languageBound)
        {
            return;
        }

        GameLocalization.LanguageChanged -= RefreshLocalization;
        languageBound = false;
    }

    private void EnsureReady()
    {
        if (!built)
        {
            Build();
            built = true;
        }
    }

    private void Build()
    {
        canvasGroup = gameObject.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        overlayImage = gameObject.GetComponent<Image>();
        if (overlayImage == null)
        {
            overlayImage = gameObject.AddComponent<Image>();
        }

        overlayImage.color = HudLayout.Overlay;
        overlayImage.raycastTarget = true;

        RectTransform root = GetComponent<RectTransform>();
        root.anchorMin = Vector2.zero;
        root.anchorMax = Vector2.one;
        root.offsetMin = Vector2.zero;
        root.offsetMax = Vector2.zero;

        GameObject panelObject = new GameObject("ResultArtwork", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panelRect = panelObject.GetComponent<RectTransform>();
        panelRect.SetParent(root, false);
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;
        panelImage = panelObject.GetComponent<Image>();
        panelImage.preserveAspect = true;
        panelImage.raycastTarget = true;
        panelImage.color = Color.white;

        titleText = CreateText(panelRect, "ResultTitle", 40f, FontStyles.Bold, new Vector2(0.5f, 0.647f), new Vector2(620f, 64f));
        titleText.color = HudLayout.GoldSoft;
        titleText.enableAutoSizing = true;
        titleText.fontSizeMin = 26f;
        titleText.fontSizeMax = 44f;

        for (int i = 0; i < starImages.Length; i++)
        {
            starImages[i] = CreateStar(panelRect, i);
        }

        scoreLabel = CreateText(panelRect, "ResultScoreLabel", 24f, FontStyles.Normal, new Vector2(0.33f, 0.458f), new Vector2(240f, 34f));
        scoreValue = CreateText(panelRect, "ResultScoreValue", 48f, FontStyles.Bold, new Vector2(0.33f, 0.404f), new Vector2(240f, 58f));
        bestScoreLabel = CreateText(panelRect, "ResultBestScoreLabel", 22f, FontStyles.Normal, new Vector2(0.67f, 0.458f), new Vector2(260f, 34f));
        bestScoreValue = CreateText(panelRect, "ResultBestScoreValue", 40f, FontStyles.Bold, new Vector2(0.67f, 0.404f), new Vector2(260f, 52f));
        bestScoreLabel.enableAutoSizing = true;
        bestScoreLabel.fontSizeMin = 16f;
        bestScoreLabel.fontSizeMax = 24f;
        detailText = CreateText(panelRect, "ResultDetail", 30f, FontStyles.Normal, new Vector2(0.5f, 0.538f), new Vector2(560f, 44f));
        objectivesText = CreateText(panelRect, "ResultObjectives", 24f, FontStyles.Normal, new Vector2(0.5f, 0.448f), new Vector2(560f, 150f));
        objectivesText.alignment = TextAlignmentOptions.Center;

        restartButton = CreateButton(panelRect, "RestartButton", new Vector2(0.34f, 0.222f), Vector2.zero, out restartLabel);
        nextLevelButton = CreateButton(panelRect, "NextLevelButton", new Vector2(0.66f, 0.222f), Vector2.zero, out nextLevelLabel);
        restoreButton = CreateButton(panelRect, "RestoreButton", new Vector2(0.5f, 0.158f), Vector2.zero, out restoreLabel);
        restoreButton.gameObject.SetActive(false);
        mainMenuButton = CreateButton(panelRect, "MainMenuButton", new Vector2(0.5f, 0.118f), Vector2.zero, out mainMenuLabel);
        if (mainMenuAction != null)
        {
            BindMainMenu(mainMenuAction);
        }
        gameObject.SetActive(false);
    }

    private void BindCallbacks(UnityEngine.Events.UnityAction onRestart, UnityEngine.Events.UnityAction onNext, UnityEngine.Events.UnityAction onRestore)
    {
        UnbindCallbacks();
        if (restartButton != null && onRestart != null)
        {
            restartButton.onClick.AddListener(onRestart);
        }

        if (nextLevelButton != null && onNext != null)
        {
            nextLevelButton.onClick.AddListener(onNext);
        }

        if (restoreButton != null && onRestore != null)
        {
            restoreButton.onClick.AddListener(onRestore);
        }

        callbacksBound = true;
        BoundCallbackCount = 0;
        if (restartButton != null && onRestart != null)
        {
            BoundCallbackCount++;
        }

        if (nextLevelButton != null && onNext != null)
        {
            BoundCallbackCount++;
        }

        if (restoreButton != null && onRestore != null)
        {
            BoundCallbackCount++;
        }
    }

    private void UnbindCallbacks()
    {
        if (!callbacksBound)
        {
            return;
        }

        restartButton?.onClick.RemoveAllListeners();
        nextLevelButton?.onClick.RemoveAllListeners();
        restoreButton?.onClick.RemoveAllListeners();
        callbacksBound = false;
        BoundCallbackCount = 0;
    }

    private void ConfigureButtons(bool victory, bool showNextLevel, bool showRestore)
    {
        SetText(restartLabel, GameLocalization.Get(LocKeys.Restart));
        SetText(nextLevelLabel, GameLocalization.Get(LocKeys.NextLevel));
        SetText(restoreLabel, GameLocalization.Get(LocKeys.RestoreGameplay));
        SetText(mainMenuLabel, GameLocalization.Get(LocKeys.MainMenu));
        if (mainMenuButton != null)
        {
            mainMenuButton.gameObject.SetActive(true);
        }

        if (restartButton != null)
        {
            restartButton.gameObject.SetActive(true);
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.gameObject.SetActive(victory && showNextLevel);
            nextLevelButton.interactable = victory && showNextLevel;
        }

        if (restoreButton != null)
        {
            restoreButton.gameObject.SetActive(showRestore);
        }

        ApplyButtonStyles(victory, showNextLevel);
        ApplyContentLayout();
    }

    private void ApplyButtonStyles(bool victory, bool showNextLevel)
    {
        bool nextIsPrimary = victory && showNextLevel;
        StyleButton(nextLevelButton, nextLevelLabel, true);
        StyleButton(restartButton, restartLabel, !nextIsPrimary);
        StyleButton(restoreButton, restoreLabel, false);
        StyleButton(mainMenuButton, mainMenuLabel, false);
    }

    private static void StyleButton(Button button, TextMeshProUGUI label, bool primary)
    {
        if (button == null)
        {
            return;
        }

        Image border = button.GetComponent<Image>();
        Transform fillTransform = button.transform.Find("Fill");
        Image fill = fillTransform != null ? fillTransform.GetComponent<Image>() : null;
        if (border != null)
        {
            border.color = HudLayout.Gold;
        }

        if (fill != null)
        {
            fill.color = primary ? HudLayout.Gold : HudLayout.NavyDeep;
        }

        if (label != null)
        {
            label.color = primary ? HudLayout.NavyDeep : HudLayout.GoldSoft;
        }
    }

    private void ApplyPanelSprite(bool victory)
    {
        if (panelImage == null)
        {
            return;
        }

        panelImage.sprite = victory ? victorySprite : defeatSprite;
        panelImage.preserveAspect = true;
        panelImage.enabled = panelImage.sprite != null;
        if (panelImage.sprite == null)
        {
            panelImage.color = victory ? new Color(0.28f, 0.12f, 0.42f, 0.96f) : new Color(0.32f, 0.08f, 0.16f, 0.96f);
        }
        else
        {
            panelImage.color = Color.white;
        }
    }

    private void ApplyLayout()
    {
        if (panelRect == null || applyingLayout)
        {
            return;
        }

        applyingLayout = true;
        RectTransform root = GetComponent<RectTransform>();
        Vector2 safeSize = root.rect.size;
        if (safeSize.x < 8f || safeSize.y < 8f)
        {
            safeSize = HudLayout.ReferenceResolution;
        }

        panelRect.sizeDelta = ResultPanelArt.FitPanelSize(safeSize);
        ApplyContentLayout();
        applyingLayout = false;
    }

    private void OnRectTransformDimensionsChange()
    {
        if (built)
        {
            ApplyLayout();
        }
    }

    private void ApplyContentLayout()
    {
        if (panelRect == null)
        {
            return;
        }

        Rect panel = panelRect.rect;
        if (panel.width < 8f || panel.height < 8f)
        {
            panel = new Rect(0f, 0f, panelRect.sizeDelta.x, panelRect.sizeDelta.y);
        }

        Sprite sprite = panelImage != null ? panelImage.sprite : null;
        Rect spriteRect = ResultScreenLayout.GetSpriteRect(panel, sprite);
        bool victory = showing ? showingVictory : panelImage != null && panelImage.sprite == victorySprite;
        Rect ribbon = victory ? ResultScreenLayout.VictoryRibbon : ResultScreenLayout.DefeatRibbon;
        Rect content = victory ? ResultScreenLayout.VictoryContent : ResultScreenLayout.DefeatContent;

        PlaceStretch(titleText, spriteRect, panel, ribbon);
        if (titleText != null)
        {
            titleText.fontSizeMax = Mathf.Clamp(spriteRect.height * 0.038f, 28f, 46f);
            titleText.fontSizeMin = 24f;
        }

        float starSize = spriteRect.height * 0.086f;
        float starSpacing = spriteRect.width * 0.092f;
        for (int i = 0; i < starImages.Length; i++)
        {
            if (starImages[i] == null)
            {
                continue;
            }

            PlacePoint(
                starImages[i].rectTransform,
                spriteRect,
                panel,
                0.5f + (i - 1) * (starSpacing / Mathf.Max(1f, spriteRect.width)),
                ResultScreenLayout.VictoryStarsY,
                new Vector2(starSize, starSize));
        }

        float columnWidth = content.width * 0.46f;
        PlacePoint(scoreLabel, spriteRect, panel, content.x + content.width * 0.25f, ResultScreenLayout.VictoryScoreLabelY, new Vector2(spriteRect.width * columnWidth, spriteRect.height * 0.034f));
        PlacePoint(scoreValue, spriteRect, panel, content.x + content.width * 0.25f, ResultScreenLayout.VictoryScoreValueY, new Vector2(spriteRect.width * columnWidth, spriteRect.height * 0.052f));
        PlacePoint(bestScoreLabel, spriteRect, panel, content.x + content.width * 0.75f, ResultScreenLayout.VictoryScoreLabelY, new Vector2(spriteRect.width * columnWidth, spriteRect.height * 0.034f));
        PlacePoint(bestScoreValue, spriteRect, panel, content.x + content.width * 0.75f, ResultScreenLayout.VictoryScoreValueY, new Vector2(spriteRect.width * columnWidth, spriteRect.height * 0.048f));
        ScaleFont(scoreLabel, spriteRect.height * 0.024f, 16f, 28f);
        ScaleFont(scoreValue, spriteRect.height * 0.046f, 28f, 54f);
        ScaleFont(bestScoreLabel, spriteRect.height * 0.022f, 15f, 26f);
        ScaleFont(bestScoreValue, spriteRect.height * 0.038f, 24f, 46f);

        PlacePoint(detailText, spriteRect, panel, 0.5f, ResultScreenLayout.DefeatDetailY, new Vector2(spriteRect.width * content.width, spriteRect.height * 0.042f));
        PlaceStretch(
            objectivesText,
            spriteRect,
            panel,
            new Rect(content.x, ResultScreenLayout.DefeatDividerY + 0.028f, content.width, ResultScreenLayout.DefeatDetailY - ResultScreenLayout.DefeatDividerY - 0.078f));
        ScaleFont(detailText, spriteRect.height * 0.028f, 20f, 34f);
        ScaleFont(objectivesText, spriteRect.height * 0.024f, 16f, 28f);

        bool showNext = nextLevelButton != null && nextLevelButton.gameObject.activeSelf;
        bool showRestore = restoreButton != null && restoreButton.gameObject.activeSelf;
        float buttonY = victory ? ResultScreenLayout.VictoryButtonY : ResultScreenLayout.DefeatButtonY;
        float restoreY = victory ? ResultScreenLayout.VictoryRestoreY : ResultScreenLayout.DefeatRestoreY;
        float mainMenuY = showRestore
            ? (victory ? ResultScreenLayout.VictoryMainMenuRestoreY : ResultScreenLayout.DefeatMainMenuRestoreY)
            : (victory ? ResultScreenLayout.VictoryMainMenuY : ResultScreenLayout.DefeatMainMenuY);
        Vector2 buttonSize = new Vector2(spriteRect.width * 0.30f, spriteRect.height * 0.072f);
        Vector2 restoreSize = new Vector2(spriteRect.width * 0.34f, spriteRect.height * 0.048f);
        Vector2 mainMenuSize = showRestore
            ? new Vector2(spriteRect.width * 0.40f, spriteRect.height * 0.046f)
            : new Vector2(spriteRect.width * 0.42f, spriteRect.height * 0.060f);
        if (showNext)
        {
            PlacePoint(restartButton, spriteRect, panel, 0.34f, buttonY, buttonSize);
            PlacePoint(nextLevelButton, spriteRect, panel, 0.66f, buttonY, buttonSize);
        }
        else
        {
            PlacePoint(restartButton, spriteRect, panel, 0.5f, buttonY, new Vector2(spriteRect.width * 0.36f, buttonSize.y));
            PlacePoint(nextLevelButton, spriteRect, panel, 0.66f, buttonY, buttonSize);
        }

        PlacePoint(restoreButton, spriteRect, panel, 0.5f, restoreY, restoreSize);
        PlacePoint(mainMenuButton, spriteRect, panel, 0.5f, mainMenuY, mainMenuSize);
        ScaleFont(restartLabel, spriteRect.height * 0.026f, 18f, 30f);
        ScaleFont(nextLevelLabel, spriteRect.height * 0.026f, 18f, 30f);
        ScaleFont(restoreLabel, spriteRect.height * 0.020f, 14f, 24f);
        ScaleFont(mainMenuLabel, spriteRect.height * 0.024f, 16f, 28f);
        FitButtonLabel(restartLabel, buttonSize);
        FitButtonLabel(nextLevelLabel, buttonSize);
        FitButtonLabel(restoreLabel, restoreSize);
        FitButtonLabel(mainMenuLabel, mainMenuSize);
    }

    private static void PlaceStretch(Component component, Rect spriteRect, Rect panelRect, Rect normalized)
    {
        if (component == null)
        {
            return;
        }

        RectTransform rect = component.GetComponent<RectTransform>();
        Vector2 min = ResultScreenLayout.NormalizedToPanel(spriteRect, panelRect, normalized.xMin, normalized.yMin);
        Vector2 max = ResultScreenLayout.NormalizedToPanel(spriteRect, panelRect, normalized.xMax, normalized.yMax);
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void PlacePoint(Component component, Rect spriteRect, Rect panelRect, float nx, float ny, Vector2 size)
    {
        if (component == null)
        {
            return;
        }

        RectTransform rect = component as RectTransform ?? component.GetComponent<RectTransform>();
        Vector2 anchor = ResultScreenLayout.NormalizedToPanel(spriteRect, panelRect, nx, ny);
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;
    }

    private static void ScaleFont(TextMeshProUGUI label, float size, float min, float max)
    {
        if (label == null)
        {
            return;
        }

        label.enableAutoSizing = true;
        label.fontSizeMin = min;
        label.fontSizeMax = Mathf.Clamp(size, min, max);
        label.fontSize = label.fontSizeMax;
    }

    private static void FitButtonLabel(TextMeshProUGUI label, Vector2 buttonSize)
    {
        if (label == null)
        {
            return;
        }

        RectTransform rect = label.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(10f, 6f);
        rect.offsetMax = new Vector2(-10f, -6f);
        rect.sizeDelta = Vector2.zero;
    }

    private void PlayEntrance(bool animateStars)
    {
        StopAnimations();
        if (!Application.isPlaying)
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
            }

            if (panelRect != null)
            {
                panelRect.localScale = Vector3.one;
            }

            RefreshStarVisuals(DisplayedStars, true);
            return;
        }

        popupRoutine = StartCoroutine(AnimatePopup(animateStars));
        if (animateStars)
        {
            starRoutine = StartCoroutine(AnimateStars());
        }
    }

    private IEnumerator AnimatePopup(bool victory)
    {
        float duration = victory ? PopupDuration : VfxLayout.DefeatPulseDuration;
        float startScale = victory ? 0.86f : 0.94f;
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }

        if (panelRect != null)
        {
            panelRect.localScale = new Vector3(startScale, startScale, 1f);
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            if (canvasGroup != null)
            {
                canvasGroup.alpha = eased;
            }

            if (panelRect != null)
            {
                float scale = Mathf.Lerp(startScale, 1f, eased);
                panelRect.localScale = new Vector3(scale, scale, 1f);
            }

            yield return null;
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
        }

        if (panelRect != null)
        {
            panelRect.localScale = Vector3.one;
        }

        popupRoutine = null;
    }

    private IEnumerator AnimateStars()
    {
        RefreshStarVisuals(DisplayedStars, false);
        for (int i = 0; i < starImages.Length; i++)
        {
            Image star = starImages[i];
            if (star == null)
            {
                continue;
            }

            bool earned = i < DisplayedStars;
            star.rectTransform.localScale = earned ? Vector3.zero : Vector3.one;
            if (!earned)
            {
                continue;
            }

            float elapsed = 0f;
            while (elapsed < StarDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / StarDuration);
                float scale = t < 0.7f ? Mathf.Lerp(0f, 1.18f, t / 0.7f) : Mathf.Lerp(1.18f, 1f, (t - 0.7f) / 0.3f);
                star.rectTransform.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }

            star.rectTransform.localScale = Vector3.one;
            FlashStarSparkle(i);
        }

        starRoutine = null;
    }

    private void FlashStarSparkle(int index)
    {
        if (index < 0 || index >= starSparkles.Length || starSparkles[index] == null)
        {
            return;
        }

        starSparkles[index].enabled = true;
        starSparkles[index].color = new Color(1f, 0.94f, 0.55f, 0.9f);
        starSparkles[index].rectTransform.localScale = Vector3.one * 1.25f;
    }

    private void RefreshStarVisuals(int stars, bool resetScale)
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
            if (resetScale)
            {
                starImages[i].rectTransform.localScale = Vector3.one;
            }

            if (starSparkles[i] != null)
            {
                bool sparkle = i < stars && resetScale;
                starSparkles[i].enabled = sparkle;
                starSparkles[i].color = new Color(1f, 0.94f, 0.55f, sparkle ? 0.55f : 0f);
            }
        }
    }

    private void SetStarsVisible(bool visible)
    {
        for (int i = 0; i < starImages.Length; i++)
        {
            if (starImages[i] != null)
            {
                starImages[i].gameObject.SetActive(visible);
            }

            if (starSparkles[i] != null && !visible)
            {
                starSparkles[i].enabled = false;
            }
        }
    }

    private void StopAnimations()
    {
        if (popupRoutine != null)
        {
            StopCoroutine(popupRoutine);
            popupRoutine = null;
        }

        if (starRoutine != null)
        {
            StopCoroutine(starRoutine);
            starRoutine = null;
        }
    }

    private Image CreateStar(RectTransform parent, int index)
    {
        GameObject starObject = new GameObject("ResultStar" + index, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform rect = starObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(0.5f, 0.528f);
        rect.anchorMax = new Vector2(0.5f, 0.528f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2((index - 1) * 86f, 0f);
        rect.sizeDelta = new Vector2(84f, 84f);
        Image image = starObject.GetComponent<Image>();
        image.sprite = HudFactory.GetStarSprite();
        image.preserveAspect = true;
        image.raycastTarget = false;
        image.color = HudLayout.Gold;

        GameObject sparkleObject = new GameObject("ResultStarSparkle" + index, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform sparkleRect = sparkleObject.GetComponent<RectTransform>();
        sparkleRect.SetParent(rect, false);
        sparkleRect.anchorMin = new Vector2(0.5f, 0.5f);
        sparkleRect.anchorMax = new Vector2(0.5f, 0.5f);
        sparkleRect.pivot = new Vector2(0.5f, 0.5f);
        sparkleRect.anchoredPosition = Vector2.zero;
        sparkleRect.sizeDelta = new Vector2(108f, 108f);
        Image sparkle = sparkleObject.GetComponent<Image>();
        sparkle.sprite = VfxSpriteFactory.GetSparkleSprite();
        sparkle.preserveAspect = true;
        sparkle.raycastTarget = false;
        sparkle.color = new Color(1f, 0.94f, 0.55f, 0f);
        sparkle.enabled = false;
        starSparkles[index] = sparkle;
        return image;
    }

    private static TextMeshProUGUI CreateText(Transform parent, string name, float size, FontStyles style, Vector2 anchor, Vector2 rectSize)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = rectSize;
        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        TMP_FontAsset font = HudFactory.GetUiFont();
        if (font != null)
        {
            text.font = font;
        }

        text.fontSize = size;
        text.fontStyle = style;
        text.alignment = TextAlignmentOptions.Center;
        text.color = HudLayout.TextPrimary;
        text.raycastTarget = false;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Ellipsis;
        return text;
    }

    private static Button CreateButton(Transform parent, string name, Vector2 anchor, Vector2 position, out TextMeshProUGUI label)
    {
        GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(300f, 84f);
        Image border = buttonObject.GetComponent<Image>();
        border.sprite = HudFactory.GetRoundedSprite();
        border.type = Image.Type.Sliced;
        border.color = HudLayout.Gold;
        border.raycastTarget = true;

        GameObject fillObject = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.SetParent(rect, false);
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(4f, 4f);
        fillRect.offsetMax = new Vector2(-4f, -4f);
        Image fill = fillObject.GetComponent<Image>();
        fill.sprite = HudFactory.GetRoundedSprite();
        fill.type = Image.Type.Sliced;
        fill.color = HudLayout.NavyDeep;
        fill.raycastTarget = false;

        Button button = buttonObject.GetComponent<Button>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = HudLayout.GoldSoft;
        colors.pressedColor = new Color(0.72f, 0.56f, 0.22f, 1f);
        button.colors = colors;
        label = CreateText(rect, "Label", 30f, FontStyles.Bold, new Vector2(0.5f, 0.5f), new Vector2(280f, 68f));
        label.color = HudLayout.GoldSoft;
        label.enableAutoSizing = true;
        label.fontSizeMin = 18f;
        label.fontSizeMax = 32f;
        return button;
    }

    private static void SetText(TextMeshProUGUI label, string value)
    {
        if (label != null)
        {
            label.text = value ?? string.Empty;
        }
    }

    private static void SetActive(Component component, bool active)
    {
        if (component != null)
        {
            component.gameObject.SetActive(active);
        }
    }
}
