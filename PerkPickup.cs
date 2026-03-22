using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PerkPickup : MonoBehaviour
{
    [SerializeField] [Range(1, 11)] private int upgradeNumber = 1;
    [SerializeField] private string questionSceneName = "Question1";
    [SerializeField] private Sprite worldSprite;
    [SerializeField] private Sprite uiSprite;
    [SerializeField] private float pickupDelay = 1f;
    [SerializeField] private float rotateSpeed = 45f;
    [SerializeField] private float bobHeight = 0.12f;
    [SerializeField] private float bobSpeed = 2f;

    private SpriteRenderer spriteRenderer;
    private Collider2D pickupCollider;
    private Vector3 startPosition;
    private float pickupReadyTime;
    private bool canCollect;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        pickupCollider = GetComponent<Collider2D>();
        if (pickupCollider != null)
        {
            pickupCollider.isTrigger = true;
        }

        ApplyVisuals();
        startPosition = transform.position;
    }

    private void Start()
    {
        pickupReadyTime = Time.time + pickupDelay;
        canCollect = false;

        string rewardId = GetRewardId();
        bool rewardPending = GameState.GetPendingQuestionReward() == rewardId;
        bool rewardQueued = GameState.HasQueuedUpgradeReward(rewardId);
        bool rewardCompletedThisRun = GameState.IsSessionRewardCompleted(rewardId);

        if (rewardPending || rewardQueued || rewardCompletedThisRun)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnValidate()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        ApplyVisuals();
    }

    private void Update()
    {
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
        Vector3 bobOffset = Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
        transform.position = startPosition + bobOffset;

        if (!canCollect && Time.time >= pickupReadyTime && !IsPlayerTouchingPickup())
        {
            canCollect = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryCollect(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryCollect(other);
    }

    private void TryCollect(Collider2D other)
    {
        if (!canCollect)
        {
            return;
        }

        if (!other.CompareTag("Player"))
        {
            return;
        }

        PlayerUpgrades upgrades = other.GetComponent<PlayerUpgrades>();
        if (upgrades == null)
        {
            upgrades = other.GetComponentInParent<PlayerUpgrades>();
        }

        if (upgrades != null)
        {
            upgrades.SaveStateForQuestionReturn();
            GameState.SetPendingUpgradeChoice(GetUpgradeType(), ResolveUiSprite());
            GameState.SetPendingQuestionReward(GetRewardId());

            ShopChoiceGroup shopGroup = GetComponentInParent<ShopChoiceGroup>();
            if (shopGroup != null)
            {
                shopGroup.HideUnselectedChoices(gameObject);
            }

            GameState.SavePlayerPosition(other.transform.position);
            SceneManager.LoadScene(questionSceneName);
        }
    }

    private void ApplyVisuals()
    {
        if (spriteRenderer != null && worldSprite != null)
        {
            spriteRenderer.sprite = worldSprite;
        }

        gameObject.name = $"Upgrade {upgradeNumber} Pickup";
    }

    private PlayerUpgradeType GetUpgradeType()
    {
        int clampedNumber = Mathf.Clamp(upgradeNumber, 1, 11);
        return (PlayerUpgradeType)(clampedNumber - 1);
    }

    private string GetRewardId()
    {
        return $"Upgrade{Mathf.Clamp(upgradeNumber, 1, 11)}";
    }

    private Sprite ResolveUiSprite()
    {
        if (uiSprite != null)
        {
            return uiSprite;
        }

        if (spriteRenderer != null)
        {
            return spriteRenderer.sprite;
        }

        return null;
    }

    private bool IsPlayerTouchingPickup()
    {
        if (pickupCollider == null)
        {
            return false;
        }

        Collider2D[] overlaps = Physics2D.OverlapCircleAll(pickupCollider.bounds.center, 0.75f);
        for (int i = 0; i < overlaps.Length; i++)
        {
            Collider2D overlap = overlaps[i];
            if (overlap != null && overlap.CompareTag("Player"))
            {
                return true;
            }
        }

        return false;
    }
}
