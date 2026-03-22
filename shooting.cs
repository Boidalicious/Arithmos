using UnityEngine;

public class shooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 15f;
    public float fireRate = 0.2f;
    public float bulletDamage = 1f;
    public float bulletLifetime = 5f;
    public bool doubleShot = false;
    public float spreadAngle = 10f;

    private float nextFireTime;
    private Animator animator;
    public float LastShotTime { get; private set; } = -999f;

    void Start()
    {
        animator = FindBodyAnimator();

        if (GameState.ShouldApplyDoubleShotOnLoad())
        {
            pickupdoubleshot.ApplyStoredReward(this);
            GameState.ClearDoubleShotApplyOnLoad();
        }
    }

    void Update()
    {
        if (!Input.GetMouseButton(0))
        {
            return;
        }

        if (Time.time < nextFireTime)
        {
            return;
        }

        Shoot();
        LastShotTime = Time.time;
        if (animator != null)
        {
            animator.SetTrigger("isShoot");
        }
        nextFireTime = Time.time + Mathf.Max(0.001f, fireRate);
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
        {
            return;
        }

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;

        Vector2 direction = ((Vector2)mousePos - (Vector2)firePoint.position).normalized;

        if (doubleShot)
        {
            ShootBullet(direction, -spreadAngle);
            ShootBullet(direction, spreadAngle);
            return;
        }

        ShootBullet(direction, 0f);
    }

    void ShootBullet(Vector2 direction, float angleOffset)
    {
        float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        float finalAngle = baseAngle + angleOffset;
        Quaternion rotation = Quaternion.Euler(0f, 0f, finalAngle);

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, rotation);
        Destroy(bullet, bulletLifetime);

        Vector2 finalDirection = Quaternion.Euler(0f, 0f, angleOffset) * direction;

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = finalDirection * bulletSpeed;
        }

        antilag bulletScript = bullet.GetComponent<antilag>();
        if (bulletScript != null)
        {
            bulletScript.damage = bulletDamage;
        }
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
}
