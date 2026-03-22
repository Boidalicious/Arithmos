using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class Timer : MonoBehaviour
{
    public bool questionsEnabled = true;
    public float targetTime = 60f;
    public TextMeshProUGUI timing;
    public GameObject greenScreen;
    public GameObject redScreen;
    public GameObject winImage;
    public GameObject loseImage;

    [Header("Scene Change")]
    public string area1SceneName = "Area 1";
    public string wrongAnswerSceneName = "Area 1.5";
    public float delayBeforeLoad = 2f;

    private bool timerRunning = true;
    private bool answerResolved = false;

    void Start()
    {
        questionsEnabled = true;

        if (greenScreen != null)
            greenScreen.SetActive(false);

        if (redScreen != null)
            redScreen.SetActive(false);

        if (winImage != null)
            winImage.SetActive(false);

        if (loseImage != null)
            loseImage.SetActive(false);

        UpdateTimerDisplay();
    }

    void Update()
    {
        if (!timerRunning)
            return;

        if (targetTime > 0f)
        {
            targetTime -= Time.deltaTime;

            if (targetTime < 0f)
                targetTime = 0f;

            UpdateTimerDisplay();
        }
        else
        {
            timerRunning = false;
            timing.text = "Time's Up!";
        }
    }

    void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(targetTime / 60);
        int seconds = Mathf.FloorToInt(targetTime % 60);
        timing.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void CorrectButtonPressed()
    {
        if (answerResolved)
        {
            return;
        }

        answerResolved = true;
        timerRunning = false;
        timing.text = "Correct!";

        if (greenScreen != null)
            greenScreen.SetActive(true);

        if (redScreen != null)
            redScreen.SetActive(false);

        if (winImage != null)
            winImage.SetActive(true);

        if (loseImage != null)
            loseImage.SetActive(false);

        string teleporterId = PlayerPrefs.GetString("CurrentTeleporterId", string.Empty);
        if (!string.IsNullOrWhiteSpace(teleporterId))
        {
            GameState.MarkTeleporterCompleted(teleporterId);
        }

        string pendingReward = GameState.GetPendingQuestionReward();
        if (pendingReward == "DoubleShot")
        {
            GameState.SetDoubleShotUnlocked(true);
            GameState.SetDoubleShotApplyOnLoad(true);
            GameState.MarkRewardCompleted(pendingReward);
            GameState.ClearPendingQuestionReward();
        }
        else if (!string.IsNullOrWhiteSpace(pendingReward) && pendingReward.StartsWith("Upgrade"))
        {
            GameState.MarkSessionRewardCompleted(pendingReward);
            GameState.QueuePendingUpgradeRewardForLoad();
            GameState.ClearPendingQuestionReward();
        }

        StartCoroutine(LoadArea1AfterDelay());
    }

    public void WrongButtonPressed()
    {
        if (answerResolved)
        {
            return;
        }

        answerResolved = true;
        timerRunning = false;
        timing.text = "Incorrect!";

        if (greenScreen != null)
            greenScreen.SetActive(false);

        if (redScreen != null)
            redScreen.SetActive(true);

        if (winImage != null)
            winImage.SetActive(false);

        if (loseImage != null)
            loseImage.SetActive(true);

        GameState.ClearPendingQuestionReward();
        GameState.ClearPendingUpgradeChoice();
        StartCoroutine(LoadWrongAnswerAfterDelay());
    }

    private IEnumerator LoadArea1AfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeLoad);
        SceneManager.LoadScene(area1SceneName);
    }

    private IEnumerator LoadWrongAnswerAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeLoad);
        SceneManager.LoadScene(wrongAnswerSceneName);
    }
}
