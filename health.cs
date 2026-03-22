using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    private const string FullHeart = "♥";
    private const string EmptyHeart = "-";

    [Header("Health")]
    public int maxHealth = 5;
    public int currentHealth;

    [Header("UI (Optional)")]
    public TMP_Text healthText;

    [Header("Invincibility")]
    public float invincibleTime = 1f;
    private bool isInvincible = false;
    private int invincibilityStartFrame = -1;
    private Animator animator;
    private SpriteRenderer bodySpriteRenderer;

    void Awake()
    {
        animator = FindBodyAnimator();
        bodySpriteRenderer = FindBodySpriteRenderer();
        TryFindHealthText();
        currentHealth = maxHealth;
    }

    void Start()
    {
        TryFindHealthText();
        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible && Time.frameCount != invincibilityStartFrame) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateUI();

        if (currentHealth <= 0)
        {
            Die();
        }
        else if (!isInvincible)
        {
            if (animator != null)
            {
                animator.SetTrigger("isDamaged");
            }
            invincibilityStartFrame = Time.frameCount;
            StartCoroutine(Invincibility());
        }
    }

    IEnumerator Invincibility()
    {
        isInvincible = true;

        float timer = 0f;
        float flashInterval = 0.1f;

        while (timer < invincibleTime)
        {
            if (bodySpriteRenderer != null)
            {
                bodySpriteRenderer.enabled = !bodySpriteRenderer.enabled;
            }

            yield return new WaitForSeconds(flashInterval);
            timer += flashInterval;
        }

        if (bodySpriteRenderer != null)
            bodySpriteRenderer.enabled = true;

        isInvincible = false;
        invincibilityStartFrame = -1;
    }

    void UpdateUI()
    {
        if (healthText != null)
        {
            System.Text.StringBuilder display = new System.Text.StringBuilder(maxHealth);
            for (int i = 0; i < maxHealth; i++)
            {
                display.Append(i < currentHealth ? FullHeart : EmptyHeart);
            }

            healthText.text = display.ToString();
        }

    }

    void TryFindHealthText()
    {
        if (healthText != null)
        {
            return;
        }

        TMP_Text[] allTexts = FindObjectsOfType<TMP_Text>(true);
        for (int i = 0; i < allTexts.Length; i++)
        {
            if (allTexts[i] != null && allTexts[i].name.ToLower().Contains("health"))
            {
                healthText = allTexts[i];
                return;
            }
        }
    }

    void Die()
    {
        Debug.Log("Player died!");

        if (animator != null)
        {
            animator.SetTrigger("isDead");
            StartCoroutine(DisableAfterDeathAnimation());
            return;
        }

        gameObject.SetActive(false);

    }

    IEnumerator DisableAfterDeathAnimation()
    {
        yield return new WaitForSeconds(0.6f);
        gameObject.SetActive(false);
    }

    private Animator FindBodyAnimator()
    {
        Transform body = transform.Find("body");
        if (body != null)
        {
            Animator bodyAnimator = body.GetComponent<Animator>();
            if (bodyAnimator != null)
            {
                return bodyAnimator;
            }
        }

        return GetComponentInChildren<Animator>();
    }

    private SpriteRenderer FindBodySpriteRenderer()
    {
        Transform body = transform.Find("body");
        if (body != null)
        {
            SpriteRenderer bodyRenderer = body.GetComponent<SpriteRenderer>();
            if (bodyRenderer != null)
            {
                return bodyRenderer;
            }
        }

        return GetComponentInChildren<SpriteRenderer>();
    }
}
