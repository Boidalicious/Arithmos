using UnityEngine;
using UnityEngine.EventSystems;

public class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [TextArea]
    [SerializeField] private string tooltipMessage;

    [SerializeField] private TooltipUI tooltipUI;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (tooltipUI != null)
            tooltipUI.ShowTooltip(tooltipMessage);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (tooltipUI != null)
            tooltipUI.HideTooltip();
    }
}
