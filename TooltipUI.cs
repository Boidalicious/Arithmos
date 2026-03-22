using UnityEngine;
using TMPro;

public class TooltipUI : MonoBehaviour
{
    [SerializeField] private GameObject tooltipBox;
    [SerializeField] private TextMeshProUGUI tooltipText;

    private void Start()
    {
        HideTooltip();
    }

    public void ShowTooltip(string message)
    {
        if (tooltipBox != null)
            tooltipBox.SetActive(true);

        if (tooltipText != null)
            tooltipText.text = message;
    }

    public void HideTooltip()
    {
        if (tooltipBox != null)
            tooltipBox.SetActive(false);
    }
}
