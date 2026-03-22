using UnityEngine;
using System.Collections.Generic;

public static class GameState
{
    private const string DoubleShotUnlockedKey = "HasDoubleShotUnlocked";
    private const string DoubleShotApplyOnLoadKey = "ApplyDoubleShotOnLoad";
    private const string PendingRewardKey = "PendingQuestionReward";
    private static bool[] storedUnlockedUpgrades;
    private static Sprite[] storedUpgradeIcons;
    private static PlayerUpgradeType[] storedCollectedOrder;
    private static int storedCollectedCount;
    private static bool hasStoredUpgradeState;
    private static PlayerUpgradeType pendingUpgradeType;
    private static Sprite pendingUpgradeIcon;
    private static bool hasPendingUpgradeChoice;
    private static PlayerUpgradeType queuedUpgradeType;
    private static Sprite queuedUpgradeIcon;
    private static bool hasQueuedUpgradeReward;
    private static string queuedUpgradeRewardId;
    private static readonly HashSet<string> sessionCompletedRewards = new HashSet<string>();

    public static void SavePlayerPosition(Vector3 position)
    {
        PlayerPrefs.SetFloat("PlayerX", position.x);
        PlayerPrefs.SetFloat("PlayerY", position.y);
        PlayerPrefs.SetFloat("PlayerZ", position.z);
        PlayerPrefs.SetInt("HasSavedPosition", 1);
        PlayerPrefs.Save();
    }

    public static bool HasSavedPlayerPosition()
    {
        return PlayerPrefs.GetInt("HasSavedPosition", 0) == 1;
    }

    public static Vector3 LoadPlayerPosition()
    {
        float x = PlayerPrefs.GetFloat("PlayerX", 0f);
        float y = PlayerPrefs.GetFloat("PlayerY", 0f);
        float z = PlayerPrefs.GetFloat("PlayerZ", 0f);
        return new Vector3(x, y, z);
    }

    public static void ClearSavedPlayerPosition()
    {
        PlayerPrefs.DeleteKey("PlayerX");
        PlayerPrefs.DeleteKey("PlayerY");
        PlayerPrefs.DeleteKey("PlayerZ");
        PlayerPrefs.DeleteKey("HasSavedPosition");
        PlayerPrefs.Save();
    }

    public static void MarkTeleporterCompleted(string teleporterId)
    {
        PlayerPrefs.SetInt("TeleporterDone_" + teleporterId, 1);
        PlayerPrefs.Save();
    }

    public static bool IsTeleporterCompleted(string teleporterId)
    {
        return PlayerPrefs.GetInt("TeleporterDone_" + teleporterId, 0) == 1;
    }

    public static void SetPendingQuestionReward(string rewardId)
    {
        PlayerPrefs.SetString(PendingRewardKey, rewardId);
        PlayerPrefs.Save();
    }

    public static string GetPendingQuestionReward()
    {
        return PlayerPrefs.GetString(PendingRewardKey, string.Empty);
    }

    public static void ClearPendingQuestionReward()
    {
        PlayerPrefs.DeleteKey(PendingRewardKey);
        PlayerPrefs.Save();
    }

    public static void MarkRewardCompleted(string rewardId)
    {
        PlayerPrefs.SetInt("RewardDone_" + rewardId, 1);
        PlayerPrefs.Save();
    }

    public static bool IsRewardCompleted(string rewardId)
    {
        return PlayerPrefs.GetInt("RewardDone_" + rewardId, 0) == 1;
    }

    public static void ClearRewardCompleted(string rewardId)
    {
        PlayerPrefs.DeleteKey("RewardDone_" + rewardId);
        PlayerPrefs.Save();
    }

    public static void SetDoubleShotUnlocked(bool unlocked)
    {
        PlayerPrefs.SetInt(DoubleShotUnlockedKey, unlocked ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static bool HasDoubleShotUnlocked()
    {
        return PlayerPrefs.GetInt(DoubleShotUnlockedKey, 0) == 1;
    }

    public static void ClearDoubleShotUnlocked()
    {
        PlayerPrefs.DeleteKey(DoubleShotUnlockedKey);
        PlayerPrefs.Save();
    }

    public static void SetDoubleShotApplyOnLoad(bool shouldApply)
    {
        PlayerPrefs.SetInt(DoubleShotApplyOnLoadKey, shouldApply ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static bool ShouldApplyDoubleShotOnLoad()
    {
        return PlayerPrefs.GetInt(DoubleShotApplyOnLoadKey, 0) == 1;
    }

    public static void ClearDoubleShotApplyOnLoad()
    {
        PlayerPrefs.DeleteKey(DoubleShotApplyOnLoadKey);
        PlayerPrefs.Save();
    }

    public static void SetPendingUpgradeChoice(PlayerUpgradeType upgradeType, Sprite icon)
    {
        pendingUpgradeType = upgradeType;
        pendingUpgradeIcon = icon;
        hasPendingUpgradeChoice = true;
    }

    public static void QueuePendingUpgradeRewardForLoad()
    {
        if (!hasPendingUpgradeChoice)
        {
            return;
        }

        queuedUpgradeType = pendingUpgradeType;
        queuedUpgradeIcon = pendingUpgradeIcon;
        queuedUpgradeRewardId = GetPendingQuestionReward();
        hasQueuedUpgradeReward = true;
        ClearPendingUpgradeChoice();
    }

    public static bool TryConsumeQueuedUpgradeReward(out PlayerUpgradeType upgradeType, out Sprite icon)
    {
        if (!hasQueuedUpgradeReward)
        {
            upgradeType = default;
            icon = null;
            return false;
        }

        upgradeType = queuedUpgradeType;
        icon = queuedUpgradeIcon;
        hasQueuedUpgradeReward = false;
        queuedUpgradeType = default;
        queuedUpgradeIcon = null;
        return true;
    }

    public static bool HasQueuedUpgradeReward(string rewardId)
    {
        return hasQueuedUpgradeReward && !string.IsNullOrWhiteSpace(rewardId) && queuedUpgradeRewardId == rewardId;
    }

    public static void ClearPendingUpgradeChoice()
    {
        hasPendingUpgradeChoice = false;
        pendingUpgradeType = default;
        pendingUpgradeIcon = null;
    }

    public static void ClearQueuedUpgradeReward()
    {
        hasQueuedUpgradeReward = false;
        queuedUpgradeType = default;
        queuedUpgradeIcon = null;
        queuedUpgradeRewardId = null;
    }

    public static void MarkSessionRewardCompleted(string rewardId)
    {
        if (string.IsNullOrWhiteSpace(rewardId))
        {
            return;
        }

        sessionCompletedRewards.Add(rewardId);
    }

    public static bool IsSessionRewardCompleted(string rewardId)
    {
        return !string.IsNullOrWhiteSpace(rewardId) && sessionCompletedRewards.Contains(rewardId);
    }

    public static void ClearSessionRewardCompleted(string rewardId)
    {
        if (string.IsNullOrWhiteSpace(rewardId))
        {
            return;
        }

        sessionCompletedRewards.Remove(rewardId);
    }

    public static void StoreUpgrades(bool[] unlocked, Sprite[] icons, PlayerUpgradeType[] collectedOrder, int collectedCount)
    {
        storedUnlockedUpgrades = unlocked;
        storedUpgradeIcons = icons;
        storedCollectedOrder = collectedOrder;
        storedCollectedCount = collectedCount;
        hasStoredUpgradeState = true;
    }

    public static void RestoreStoredUpgrades(PlayerUpgrades upgrades)
    {
        if (!hasStoredUpgradeState || upgrades == null)
        {
            return;
        }

        upgrades.RestoreState(storedUnlockedUpgrades, storedUpgradeIcons, storedCollectedOrder, storedCollectedCount);
        ClearStoredUpgrades();
    }

    public static void ClearStoredUpgrades()
    {
        storedUnlockedUpgrades = null;
        storedUpgradeIcons = null;
        storedCollectedOrder = null;
        storedCollectedCount = 0;
        hasStoredUpgradeState = false;
    }

    public static void ResetGameData()
    {
        ClearSavedPlayerPosition();
        PlayerPrefs.DeleteKey("CurrentTeleporterId");
        PlayerPrefs.DeleteKey("TeleporterDone_Question1");
        ClearPendingQuestionReward();
        PlayerPrefs.DeleteKey("RewardDone_DoubleShot");
        PlayerPrefs.DeleteKey(DoubleShotUnlockedKey);
        PlayerPrefs.DeleteKey(DoubleShotApplyOnLoadKey);
        ClearStoredUpgrades();
        ClearPendingUpgradeChoice();
        ClearQueuedUpgradeReward();
        sessionCompletedRewards.Clear();
        PlayerPrefs.Save();
    }
}
