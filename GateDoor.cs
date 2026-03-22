using UnityEngine;

public class GateDoor : MonoBehaviour
{
    [Header("Optional References")]
    [SerializeField] private Collider2D gateCollider;
    [SerializeField] private GameObject gateVisual;
    [SerializeField] private bool hideVisualWhenOpen = false;

    private void Awake()
    {
        CacheReferences();
    }

    private void Reset()
    {
        CacheReferences();
    }

    private void CacheReferences()
    {
        if (gateCollider == null)
        {
            gateCollider = GetComponent<Collider2D>();
        }

        if (gateVisual == null)
        {
            gateVisual = gameObject;
        }
    }

    public void SetClosed(bool closed)
    {
        if (gateCollider != null)
        {
            gateCollider.enabled = closed;
        }

        if (hideVisualWhenOpen && gateVisual != null)
        {
            gateVisual.SetActive(closed);
        }
    }
}
