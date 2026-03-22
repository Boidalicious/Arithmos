using UnityEngine;
using UnityEngine.SceneManagement;

public class pickupdoubleshot : MonoBehaviour
{
    [SerializeField] private string questionSceneName = "Question1";
    [SerializeField] private string rewardId = "DoubleShot";
    [SerializeField] private float pickupDelay = 1f;
    [SerializeField] private Sprite uiSprite;

    private Collider2D pickupCollider;
    private float pickupReadyTime;
    private bool canCollect;

    private void Awake()
    {
        pickupCollider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        pickupReadyTime = Time.time + pickupDelay;
        canCollect = false;

        bool rewardPending = GameState.GetPendingQuestionReward() == rewardId;
        bool rewardApplying = GameState.ShouldApplyDoubleShotOnLoad();

        if (!rewardPending && !rewardApplying)
        {
            GameState.ClearRewardCompleted(rewardId);
            GameState.ClearDoubleShotUnlocked();
        }

        if (rewardPending || rewardApplying || GameState.IsRewardCompleted(rewardId))
        {
            gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (!canCollect && Time.time >= pickupReadyTime && !IsPlayerTouchingPickup())
        {
            canCollect = true;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        TryCollect(collision);
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        TryCollect(collision);
    }

    private void TryCollect(Collider2D collision)
    {
        if (!canCollect)
        {
            return;
        }

        if (!collision.CompareTag("Player"))
        {
            return;
        }

        if (GetComponent<SceneChanger>() != null)
        {
            return;
        }

        shooting shoot = collision.GetComponent<shooting>();
        if (shoot == null)
        {
            shoot = collision.GetComponentInParent<shooting>();
        }

        if (shoot == null)
        {
            return;
        }

        PlayerUpgrades upgrades = shoot.GetComponent<PlayerUpgrades>();
        if (upgrades != null)
        {
            upgrades.SaveStateForQuestionReturn();
        }

        GameState.SavePlayerPosition(collision.transform.position);
        GameState.SetPendingQuestionReward(rewardId);
        SceneManager.LoadScene(questionSceneName);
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
            if (overlap == null)
            {
                continue;
            }

            if (overlap.CompareTag("Player"))
            {
                return true;
            }
        }

        return false;
    }

    private void ApplyUpgrade(shooting shoot)
    {
        shoot.doubleShot = true;

        PlayerUpgrades upgrades = shoot.GetComponent<PlayerUpgrades>();
        if (upgrades != null)
        {
            upgrades.UnlockUpgrade(PlayerUpgradeType.Upgrade1, GetUiSprite(rewardId));
        }
    }

    public static void ApplyStoredReward(shooting shoot)
    {
        if (shoot == null)
        {
            return;
        }

        shoot.doubleShot = true;

        PlayerUpgrades upgrades = shoot.GetComponent<PlayerUpgrades>();
        if (upgrades != null)
        {
            upgrades.UnlockUpgrade(PlayerUpgradeType.Upgrade1, GetUiSprite("DoubleShot"));
        }
    }

    private static Sprite GetUiSprite(string expectedRewardId)
    {
        pickupdoubleshot[] pickups = FindObjectsOfType<pickupdoubleshot>(true);
        for (int i = 0; i < pickups.Length; i++)
        {
            if (pickups[i] == null)
            {
                continue;
            }

            if (pickups[i].GetComponent<SceneChanger>() != null)
            {
                continue;
            }

            if (!string.IsNullOrWhiteSpace(expectedRewardId) && pickups[i].rewardId != expectedRewardId)
            {
                continue;
            }

            if (pickups[i].uiSprite != null)
            {
                return pickups[i].uiSprite;
            }

            SpriteRenderer renderer = pickups[i].GetComponent<SpriteRenderer>();
            if (renderer != null && renderer.sprite != null)
            {
                return renderer.sprite;
            }
        }

        return null;
    }
}
