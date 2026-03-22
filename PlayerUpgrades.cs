using System;
using UnityEngine;

public class PlayerUpgrades : MonoBehaviour
{
    public event Action UpgradesChanged;

    private const int UpgradeCount = 11;
    private const int VisibleSlotCount = 5;

    private readonly bool[] unlocked = new bool[UpgradeCount];
    private readonly Sprite[] upgradeIcons = new Sprite[UpgradeCount];
    private readonly PlayerUpgradeType[] collectedOrder = new PlayerUpgradeType[VisibleSlotCount];
    private int collectedCount;

    private shooting playerShooting;
    private movement playerMovement;
    private PlayerHealth playerHealth;

    private void Awake()
    {
        playerShooting = GetComponent<shooting>();
        playerMovement = GetComponent<movement>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    private void Start()
    {
        GameState.RestoreStoredUpgrades(this);
        ApplyQueuedRewardIfNeeded();
    }

    public bool IsUnlocked(PlayerUpgradeType upgradeType)
    {
        return unlocked[(int)upgradeType];
    }

    public Sprite GetUpgradeIcon(PlayerUpgradeType upgradeType)
    {
        return upgradeIcons[(int)upgradeType];
    }

    public Sprite GetCollectedIcon(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= collectedCount || slotIndex >= VisibleSlotCount)
        {
            return null;
        }

        return upgradeIcons[(int)collectedOrder[slotIndex]];
    }

    public bool HasCollectedSlot(int slotIndex)
    {
        return slotIndex >= 0 && slotIndex < collectedCount && slotIndex < VisibleSlotCount;
    }

    public void SaveStateForQuestionReturn()
    {
        bool[] unlockedCopy = new bool[UpgradeCount];
        Sprite[] iconCopy = new Sprite[UpgradeCount];
        PlayerUpgradeType[] orderCopy = new PlayerUpgradeType[VisibleSlotCount];

        Array.Copy(unlocked, unlockedCopy, UpgradeCount);
        Array.Copy(upgradeIcons, iconCopy, UpgradeCount);
        Array.Copy(collectedOrder, orderCopy, VisibleSlotCount);

        GameState.StoreUpgrades(unlockedCopy, iconCopy, orderCopy, collectedCount);
    }

    public void RestoreState(bool[] savedUnlocked, Sprite[] savedIcons, PlayerUpgradeType[] savedOrder, int savedCollectedCount)
    {
        if (savedUnlocked == null || savedIcons == null || savedOrder == null)
        {
            return;
        }

        Array.Clear(unlocked, 0, unlocked.Length);
        Array.Clear(upgradeIcons, 0, upgradeIcons.Length);
        Array.Clear(collectedOrder, 0, collectedOrder.Length);
        collectedCount = 0;

        int copyCount = Mathf.Min(UpgradeCount, savedUnlocked.Length);
        for (int i = 0; i < copyCount; i++)
        {
            unlocked[i] = savedUnlocked[i];
            upgradeIcons[i] = savedIcons[i];
        }

        collectedCount = Mathf.Clamp(savedCollectedCount, 0, VisibleSlotCount);
        for (int i = 0; i < collectedCount && i < savedOrder.Length; i++)
        {
            collectedOrder[i] = savedOrder[i];
        }

        for (int i = 0; i < copyCount; i++)
        {
            if (unlocked[i])
            {
                ApplyUpgrade((PlayerUpgradeType)i);
            }
        }

        UpgradesChanged?.Invoke();
    }

    public void UnlockUpgrade(PlayerUpgradeType upgradeType)
    {
        UnlockUpgrade(upgradeType, null);
    }

    public void UnlockUpgrade(PlayerUpgradeType upgradeType, Sprite iconSprite)
    {
        int index = (int)upgradeType;

        if (iconSprite != null)
        {
            upgradeIcons[index] = iconSprite;
        }

        if (unlocked[index])
        {
            UpgradesChanged?.Invoke();
            return;
        }

        unlocked[index] = true;
        RegisterCollectedUpgrade(upgradeType);
        ApplyUpgrade(upgradeType);
        UpgradesChanged?.Invoke();
    }

    private void ApplyQueuedRewardIfNeeded()
    {
        if (!GameState.TryConsumeQueuedUpgradeReward(out PlayerUpgradeType queuedType, out Sprite queuedIcon))
        {
            return;
        }

        UnlockUpgrade(queuedType, queuedIcon);
    }

    private void RegisterCollectedUpgrade(PlayerUpgradeType upgradeType)
    {
        for (int i = 0; i < collectedCount; i++)
        {
            if (collectedOrder[i] == upgradeType)
            {
                return;
            }
        }

        if (collectedCount >= VisibleSlotCount)
        {
            return;
        }

        collectedOrder[collectedCount] = upgradeType;
        collectedCount++;
    }

    private void ApplyUpgrade(PlayerUpgradeType upgradeType)
    {
        if (upgradeType == PlayerUpgradeType.Upgrade1)
        {
            return;
        }
        else if (upgradeType == PlayerUpgradeType.Upgrade2)
        {
            if (playerHealth != null)
            {
                playerHealth.maxHealth += 1;
                playerHealth.currentHealth = Mathf.Min(playerHealth.currentHealth + 1, playerHealth.maxHealth);
                playerHealth.SendMessage("UpdateUI", SendMessageOptions.DontRequireReceiver);
            }

            if (playerShooting != null)
            {
                playerShooting.bulletDamage += 0.5f;
            }

            if (playerMovement != null)
            {
                playerMovement.moveSpeed = 5f;
            }
        }
        else if (upgradeType == PlayerUpgradeType.Upgrade3)
        {
            if (playerShooting != null)
            {
                playerShooting.bulletDamage += 3f;
            }

            if (playerHealth != null)
            {
                playerHealth.maxHealth += 3;
                playerHealth.currentHealth = Mathf.Min(playerHealth.currentHealth, playerHealth.maxHealth);
                playerHealth.SendMessage("UpdateUI", SendMessageOptions.DontRequireReceiver);
            }
        }
        else if (upgradeType == PlayerUpgradeType.Upgrade5)
        {
            if (playerShooting != null)
            {
                playerShooting.bulletDamage += 2f;
            }
        }
        else if (upgradeType == PlayerUpgradeType.Upgrade9)
        {
            if (playerShooting != null)
            {
                print("Firerate set");
                playerShooting.fireRate = 0.001f;
                playerShooting.bulletDamage = 0.05f;
            }
        }
        else if (upgradeType == PlayerUpgradeType.Upgrade10)
        {
            if (playerMovement != null)
            {
                playerMovement.moveSpeed += 15f;
            }
        }
    }
}
