using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class LevelNodeView : MonoBehaviour
{
    private Sprite unlockedSprite;
    private Sprite lockedSprite;
    private Image nodeImage;
    private TextMeshProUGUI numberText;
    private readonly Image[] starImages = new Image[3];
    private Button button;
    private int levelId;
    private bool unlocked;
    private System.Action<int> clicked;

    public int LevelId => levelId;
    public bool IsUnlocked => unlocked;
    public bool IsInteractable => button != null && button.interactable;
    public int DisplayedStars { get; private set; }
    public string DisplayedNumber => numberText != null ? numberText.text : string.Empty;
    public bool UsesLockedArtwork { get; private set; }
    public bool IsHighlighted { get; private set; }

    public static LevelNodeView Ensure(Transform parent, int levelId, Vector2 normalized)
    {
        string name = "LevelNode" + levelId;
        Transform existing = parent.Find(name);
        GameObject nodeObject = existing != null
            ? existing.gameObject
            : new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(MenuPressAnimator), typeof(LevelNodeView));
        nodeObject.transform.SetParent(parent, false);
        LevelNodeView view = nodeObject.GetComponent<LevelNodeView>();
        if (view == null)
        {
            view = nodeObject.AddComponent<LevelNodeView>();
        }

        view.Build(levelId, normalized);
        return view;
    }

    public void AssignArtwork(Sprite unlocked, Sprite locked)
    {
        unlockedSprite = unlocked;
        lockedSprite = locked;
    }

    public void Bind(int id, bool isUnlocked, int stars, bool highlighted, System.Action<int> onClicked)
    {
        CacheComponents();
        levelId = id;
        unlocked = isUnlocked;
        clicked = onClicked;
        DisplayedStars = Mathf.Clamp(stars, 0, 3);
        IsHighlighted = highlighted;
        UsesLockedArtwork = !isUnlocked;

        if (nodeImage != null)
        {
            nodeImage.sprite = isUnlocked
                ? (unlockedSprite != null ? unlockedSprite : MenuArt.LoadLevelNode())
                : (lockedSprite != null ? lockedSprite : MenuArt.LoadLevelNodeLocked());
            nodeImage.preserveAspect = true;
            nodeImage.color = isUnlocked ? Color.white : new Color(0.82f, 0.80f, 0.86f, 1f);
        }

        if (numberText != null)
        {
            numberText.text = id.ToString();
            numberText.gameObject.SetActive(true);
            ApplyNumberLayout(isUnlocked);
        }

        Sprite starSprite = HudFactory.GetStarSprite();
        for (int i = 0; i < starImages.Length; i++)
        {
            if (starImages[i] == null)
            {
                continue;
            }

            starImages[i].sprite = starSprite;
            starImages[i].preserveAspect = true;
            starImages[i].enabled = isUnlocked;
            starImages[i].gameObject.SetActive(isUnlocked);
            starImages[i].color = i < DisplayedStars ? MenuLayout.Gold : new Color(MenuLayout.Gold.r, MenuLayout.Gold.g, MenuLayout.Gold.b, 0.34f);
        }

        if (button != null)
        {
            button.interactable = isUnlocked;
            button.onClick.RemoveListener(HandleClick);
            button.onClick.AddListener(HandleClick);
        }

        transform.localScale = highlighted ? new Vector3(1.08f, 1.08f, 1f) : Vector3.one;
    }

    private void OnEnable()
    {
        CacheComponents();
    }

    private void CacheComponents()
    {
        if (nodeImage == null)
        {
            nodeImage = GetComponent<Image>();
        }

        if (button == null)
        {
            button = GetComponent<Button>();
        }

        if (numberText == null)
        {
            Transform number = transform.Find("Number");
            numberText = number != null ? number.GetComponent<TextMeshProUGUI>() : null;
        }

        for (int i = 0; i < starImages.Length; i++)
        {
            if (starImages[i] != null)
            {
                continue;
            }

            Transform star = transform.Find("Star" + i);
            starImages[i] = star != null ? star.GetComponent<Image>() : null;
        }
    }

    private void Build(int id, Vector2 normalized)
    {
        levelId = id;
        RectTransform rect = GetComponent<RectTransform>();
        rect.anchorMin = normalized;
        rect.anchorMax = normalized;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = MenuLayout.LevelNodeSize;

        nodeImage = GetComponent<Image>();
        nodeImage.raycastTarget = true;
        nodeImage.preserveAspect = true;
        button = GetComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.targetGraphic = nodeImage;
        button.interactable = false;
        button.onClick.RemoveListener(HandleClick);
        button.onClick.AddListener(HandleClick);
        unlocked = false;

        numberText = MenuUiFactory.CreateText(transform, "Number", 48f, FontStyles.Bold, TextAlignmentOptions.Center);
        ApplyNumberLayout(false);
        numberText.gameObject.SetActive(true);
        numberText.text = id.ToString();

        for (int i = 0; i < starImages.Length; i++)
        {
            Image star = MenuUiFactory.CreateImage(transform, "Star" + i, HudFactory.GetStarSprite(), false);
            float x = (i - 1) * MenuLayout.LevelNodeStarSize.x;
            MenuUiFactory.Place(star.rectTransform, new Vector2(0.5f, 0.16f), new Vector2(x, 0f), MenuLayout.LevelNodeStarSize);
            starImages[i] = star;
        }
    }

    private void ApplyNumberLayout(bool isUnlocked)
    {
        if (numberText == null)
        {
            return;
        }

        if (isUnlocked)
        {
            numberText.fontSize = 48f;
            numberText.color = MenuLayout.TextPrimary;
            MenuUiFactory.Place(numberText.rectTransform, new Vector2(0.5f, 0.56f), Vector2.zero, new Vector2(100f, 60f));
        }
        else
        {
            numberText.fontSize = 36f;
            numberText.color = new Color(0.98f, 0.93f, 0.78f, 1f);
            MenuUiFactory.Place(numberText.rectTransform, new Vector2(0.5f, 0.20f), Vector2.zero, new Vector2(88f, 42f));
        }
    }

    private void HandleClick()
    {
        if (!unlocked)
        {
            return;
        }

        clicked?.Invoke(levelId);
    }
}
