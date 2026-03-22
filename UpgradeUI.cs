using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeUI : MonoBehaviour
{
    [SerializeField] private PlayerUpgrades targetUpgrades;
    [SerializeField] private Sprite[] slotIcons = new Sprite[5];
    [SerializeField] private Sprite slotBackground;
    [SerializeField] private bool showFallbackLabels = false;
    [SerializeField] private Color slotFillColor = new Color(0.08f, 0.08f, 0.08f, 0.95f);
    [SerializeField] private Color lockedBorderColor = new Color(0.55f, 0.55f, 0.55f, 1f);
    [SerializeField] private Color unlockedBorderColor = new Color(1f, 0.95f, 0.65f, 1f);
    [SerializeField] private Color lockedIconColor = new Color(1f, 1f, 1f, 0.45f);
    [SerializeField] private Color unlockedIconColor = new Color(1f, 1f, 1f, 1f);

    private readonly string[] slotLabels = { "DS", "RF", "HP", "MV", "SH" };
    private readonly Image[] slotImages = new Image[5];
    private readonly Image[] iconImages = new Image[5];
    private readonly TMP_Text[] slotTexts = new TMP_Text[5];
    private readonly Outline[] slotOutlines = new Outline[5];
    private Sprite fallbackSlotSprite;
    private const float RootWidth = 520f;
    private const float RootHeight = 76f;
    private const float SlotSize = 68f;
    private const float IconSize = 30f;
    private const float SlotSpacing = 34f;

    private void Awake()
    {
        LoadFallbackSprite();
        EnsureCanvas();
        BuildUi();
        FindPlayerUpgrades();
    }

    private void OnEnable()
    {
        if (targetUpgrades != null)
        {
            targetUpgrades.UpgradesChanged += Refresh;
        }
    }

    private void OnDisable()
    {
        if (targetUpgrades != null)
        {
            targetUpgrades.UpgradesChanged -= Refresh;
        }
    }

    private void Start()
    {
        Refresh();
    }

    private void Update()
    {
        if (targetUpgrades == null)
        {
            FindPlayerUpgrades();
            Refresh();
        }
    }

    private void EnsureCanvas()
    {
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = FindObjectOfType<Canvas>();
        }

        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("UpgradeCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
        }

        if (transform.parent == null)
        {
            transform.SetParent(canvas.transform, false);
        }
    }

    private void BuildUi()
    {
        RectTransform root = gameObject.GetComponent<RectTransform>();
        if (root == null)
        {
            root = gameObject.AddComponent<RectTransform>();
        }

        root.anchorMin = new Vector2(0f, 1f);
        root.anchorMax = new Vector2(0f, 1f);
        root.pivot = new Vector2(0f, 1f);
        root.anchoredPosition = new Vector2(24f, -24f);
        root.sizeDelta = new Vector2(RootWidth, RootHeight);

        HorizontalLayoutGroup layout = gameObject.GetComponent<HorizontalLayoutGroup>();
        if (layout == null)
        {
            layout = gameObject.AddComponent<HorizontalLayoutGroup>();
        }

        layout.spacing = SlotSpacing;
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.childForceExpandHeight = false;
        layout.childForceExpandWidth = false;
        layout.padding = new RectOffset(0, 0, 0, 0);

        if (transform.childCount > 0)
        {
            CacheExistingSlots();
            NormalizeExistingSlots();
            ApplySlotBackgrounds();
            return;
        }

        for (int i = 0; i < 5; i++)
        {
            GameObject slot = new GameObject($"UpgradeSlot_{i}", typeof(RectTransform), typeof(Image), typeof(Outline));
            slot.transform.SetParent(transform, false);

            RectTransform slotRect = slot.GetComponent<RectTransform>();
            slotRect.sizeDelta = new Vector2(SlotSize, SlotSize);

            Image slotImage = slot.GetComponent<Image>();
            slotImage.color = slotFillColor;
            slotImages[i] = slotImage;

            Outline outline = slot.GetComponent<Outline>();
            outline.effectColor = lockedBorderColor;
            outline.effectDistance = new Vector2(2f, -2f);
            outline.useGraphicAlpha = false;
            slotOutlines[i] = outline;

            GameObject iconObject = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iconObject.transform.SetParent(slot.transform, false);

            RectTransform iconRect = iconObject.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.5f, 0.5f);
            iconRect.anchorMax = new Vector2(0.5f, 0.5f);
            iconRect.pivot = new Vector2(0.5f, 0.5f);
            iconRect.sizeDelta = new Vector2(IconSize, IconSize);
            iconRect.anchoredPosition = Vector2.zero;

            Image iconImage = iconObject.GetComponent<Image>();
            iconImage.preserveAspect = true;
            iconImage.enabled = false;
            iconImage.color = lockedIconColor;
            iconImage.raycastTarget = false;
            iconImages[i] = iconImage;

            GameObject label = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            label.transform.SetParent(slot.transform, false);

            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            TMP_Text text = label.GetComponent<TextMeshProUGUI>();
            text.text = slotLabels[i];
            text.alignment = TextAlignmentOptions.Center;
            text.fontSize = 20f;
            text.color = Color.black;
            slotTexts[i] = text;
        }

        ApplySlotBackgrounds();
    }

    private void CacheExistingSlots()
    {
        for (int i = 0; i < Mathf.Min(5, transform.childCount); i++)
        {
            Transform child = transform.GetChild(i);
            slotImages[i] = child.GetComponent<Image>();
            slotOutlines[i] = child.GetComponent<Outline>();
            Transform iconChild = child.Find("Icon");
            if (iconChild != null)
            {
                iconImages[i] = iconChild.GetComponent<Image>();
            }
            Transform labelChild = child.Find("Label");
            if (labelChild != null)
            {
                slotTexts[i] = labelChild.GetComponent<TMP_Text>();
            }
        }
    }

    private void NormalizeExistingSlots()
    {
        for (int i = 0; i < Mathf.Min(5, transform.childCount); i++)
        {
            Transform child = transform.GetChild(i);
            RectTransform slotRect = child as RectTransform;
            if (slotRect != null)
            {
                slotRect.sizeDelta = new Vector2(SlotSize, SlotSize);
            }

            Transform iconChild = child.Find("Icon");
            if (iconChild != null)
            {
                RectTransform iconRect = iconChild as RectTransform;
                if (iconRect != null)
                {
                    iconRect.anchorMin = new Vector2(0.5f, 0.5f);
                    iconRect.anchorMax = new Vector2(0.5f, 0.5f);
                    iconRect.pivot = new Vector2(0.5f, 0.5f);
                    iconRect.sizeDelta = new Vector2(IconSize, IconSize);
                    iconRect.anchoredPosition = Vector2.zero;
                }
            }
        }
    }

    private void FindPlayerUpgrades()
    {
        PlayerUpgrades upgrades = null;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            upgrades = playerObject.GetComponent<PlayerUpgrades>();
            if (upgrades == null)
            {
                upgrades = playerObject.GetComponentInParent<PlayerUpgrades>();
            }
        }

        if (upgrades == null)
        {
            upgrades = FindObjectOfType<PlayerUpgrades>();
        }

        if (upgrades == targetUpgrades)
        {
            return;
        }

        if (targetUpgrades != null)
        {
            targetUpgrades.UpgradesChanged -= Refresh;
        }

        targetUpgrades = upgrades;

        if (targetUpgrades != null)
        {
            targetUpgrades.UpgradesChanged += Refresh;
        }
    }

    private void Refresh()
    {
        for (int i = 0; i < 5; i++)
        {
            if (slotImages[i] == null)
            {
                continue;
            }

            bool unlocked = targetUpgrades != null && targetUpgrades.HasCollectedSlot(i);
            slotImages[i].color = slotFillColor;
            if (slotOutlines[i] != null)
            {
                slotOutlines[i].effectColor = unlocked ? unlockedBorderColor : lockedBorderColor;
            }

            Sprite iconSprite = null;
            if (targetUpgrades != null)
            {
                iconSprite = targetUpgrades.GetCollectedIcon(i);
            }

            if (iconSprite == null && slotIcons != null && i < slotIcons.Length)
            {
                iconSprite = unlocked ? slotIcons[i] : null;
            }

            if (iconImages[i] != null && iconSprite != null)
            {
                iconImages[i].sprite = iconSprite;
                iconImages[i].enabled = true;
                iconImages[i].color = unlocked ? unlockedIconColor : lockedIconColor;
                if (slotTexts[i] != null)
                {
                    slotTexts[i].enabled = false;
                }
            }
            else if (slotTexts[i] != null)
            {
                if (iconImages[i] != null)
                {
                    iconImages[i].enabled = false;
                }

                slotTexts[i].enabled = showFallbackLabels;
                if (showFallbackLabels)
                {
                    slotTexts[i].text = slotLabels[i];
                    slotTexts[i].color = unlocked ? unlockedIconColor : lockedIconColor;
                }
            }
        }
    }

    private void LoadFallbackSprite()
    {
        if (slotBackground != null)
        {
            fallbackSlotSprite = slotBackground;
            return;
        }

        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.name = "UpgradeUiFallback";
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();

        fallbackSlotSprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, 1f, 1f),
            new Vector2(0.5f, 0.5f),
            1f);
        fallbackSlotSprite.name = "UpgradeUiFallback";
    }

    private void ApplySlotBackgrounds()
    {
        Sprite backgroundSprite = slotBackground != null ? slotBackground : fallbackSlotSprite;

        for (int i = 0; i < slotImages.Length; i++)
        {
            if (slotImages[i] == null)
            {
                continue;
            }

            slotImages[i].sprite = backgroundSprite;
            slotImages[i].type = backgroundSprite != null ? Image.Type.Sliced : Image.Type.Simple;
        }
    }
}
