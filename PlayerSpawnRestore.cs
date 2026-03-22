using UnityEngine;

public class PlayerSpawnRestore : MonoBehaviour
{
    [SerializeField] private Transform defaultSpawnPoint;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Vector3 targetPosition = transform.position;

        if (GameState.HasSavedPlayerPosition())
        {
            targetPosition = GameState.LoadPlayerPosition();
            GameState.ClearSavedPlayerPosition();
        }
        else if (defaultSpawnPoint != null)
        {
            targetPosition = defaultSpawnPoint.position;
        }

        if (rb != null)
            rb.position = targetPosition;
        else
            transform.position = targetPosition;
    }
}
