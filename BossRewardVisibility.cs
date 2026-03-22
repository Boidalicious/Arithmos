using UnityEngine;

public class BossRewardVisibility : MonoBehaviour
{
    [SerializeField] private int bossHealth = 100;
    [SerializeField] private GameObject assetToShow;

    private void Start()
    {
        UpdateAssetVisibility();
    }

    public void TakeDamage(int damage)
    {
        bossHealth -= damage;

        if (bossHealth < 0)
            bossHealth = 0;

        UpdateAssetVisibility();
    }

    private void UpdateAssetVisibility()
    {
        if (assetToShow != null)
        {
            assetToShow.SetActive(bossHealth <= 0);
        }
    }
}
