using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class BossShooter : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float projectileSpeed = 8f;
    [SerializeField] private float fireRate = 1f;
    [SerializeField] private float shootRange = 12f;
    [SerializeField] private int burstCount = 3;
    [SerializeField] private float burstSpread = 12f;

    private Transform player;
    private float nextFireTime;

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void Update()
    {
        if (projectilePrefab == null)
        {
            return;
        }

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
            return;
        }

        if (Time.time < nextFireTime)
        {
            return;
        }

        if (Vector2.Distance(transform.position, player.position) > shootRange)
        {
            return;
        }

        FireBurst();
        nextFireTime = Time.time + fireRate;
    }

    private void FireBurst()
    {
        Transform origin = firePoint != null ? firePoint : transform;
        Vector2 baseDirection = ((Vector2)player.position - (Vector2)origin.position).normalized;

        if (burstCount <= 1)
        {
            SpawnProjectile(origin.position, baseDirection);
            return;
        }

        float startAngle = -burstSpread * 0.5f;
        float step = burstSpread / (burstCount - 1);

        for (int i = 0; i < burstCount; i++)
        {
            float angleOffset = startAngle + (step * i);
            Vector2 shotDirection = Quaternion.Euler(0f, 0f, angleOffset) * baseDirection;
            SpawnProjectile(origin.position, shotDirection);
        }
    }

    private void SpawnProjectile(Vector3 origin, Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        GameObject projectile = Instantiate(projectilePrefab, origin, Quaternion.Euler(0f, 0f, angle));
        Rigidbody2D projectileRb = projectile.GetComponent<Rigidbody2D>();
        if (projectileRb != null)
        {
            projectileRb.velocity = direction * projectileSpeed;
        }
    }
}
