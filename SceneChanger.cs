using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] private string sceneToLoad;
    [SerializeField] private string teleporterId = "Question1";
    [SerializeField] private bool endOfDemoOnly = false;
    [SerializeField] private string endOfDemoMessage = "End of demo";

    private static GameObject endOfDemoCanvas;
    private static Image endOfDemoBackground;
    private static TMP_Text endOfDemoText;
    private static bool endOfDemoShown;

    private void Start()
    {
        if (endOfDemoOnly)
        {
            return;
        }

        if (GameState.IsTeleporterCompleted(teleporterId))
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (endOfDemoOnly)
        {
            ShowEndOfDemoMessage();
            return;
        }

        GameState.SavePlayerPosition(other.transform.position);
        PlayerPrefs.SetString("CurrentTeleporterId", teleporterId);
        PlayerPrefs.Save();

        SceneManager.LoadScene(sceneToLoad);
    }

    private void ShowEndOfDemoMessage()
    {
        if (endOfDemoShown)
        {
            return;
        }

        endOfDemoShown = true;
        EnsureEndOfDemoUi();

        if (endOfDemoBackground != null)
        {
            endOfDemoBackground.color = Color.black;
        }

        if (endOfDemoText != null)
        {
            endOfDemoText.text = endOfDemoMessage;
        }

        Time.timeScale = 0f;
    }

    private static void EnsureEndOfDemoUi()
    {
        if (endOfDemoCanvas != null && endOfDemoText != null)
        {
            endOfDemoCanvas.SetActive(true);
            return;
        }

        endOfDemoCanvas = new GameObject("EndOfDemoCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

        Canvas canvas = endOfDemoCanvas.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;

        CanvasScaler scaler = endOfDemoCanvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        GameObject backgroundObject = new GameObject("EndOfDemoBackground", typeof(RectTransform), typeof(Image));
        backgroundObject.transform.SetParent(endOfDemoCanvas.transform, false);

        RectTransform backgroundRect = backgroundObject.GetComponent<RectTransform>();
        backgroundRect.anchorMin = Vector2.zero;
        backgroundRect.anchorMax = Vector2.one;
        backgroundRect.offsetMin = Vector2.zero;
        backgroundRect.offsetMax = Vector2.zero;

        endOfDemoBackground = backgroundObject.GetComponent<Image>();
        endOfDemoBackground.color = Color.black;

        GameObject textObject = new GameObject("EndOfDemoText", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(endOfDemoCanvas.transform, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(900f, 200f);
        rect.anchoredPosition = Vector2.zero;

        endOfDemoText = textObject.GetComponent<TextMeshProUGUI>();
        endOfDemoText.alignment = TextAlignmentOptions.Center;
        endOfDemoText.fontSize = 72f;
        endOfDemoText.text = "End of demo";
        endOfDemoText.color = Color.white;
    }
}
