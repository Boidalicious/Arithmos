using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class antilag : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float damage = 1f; // damage dealt to enemy
    public float destroyDelay = 5f; // in case it never hits anything
    public float hitRadius = 0.2f;

    private bool hasHit;

    void Start()
    {
        // Destroy the projectile after a certain time to prevent clutter
        Destroy(gameObject, destroyDelay);
    }

    void FixedUpdate()
    {
        if (hasHit)
        {
            return;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, hitRadius);
        for (int i = 0; i < hits.Length; i++)
        {
            HandleHit(hits[i]);
            if (hasHit)
            {
                return;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        HandleHit(collision);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        HandleHit(collision.collider);
    }

    void HandleHit(Collider2D collision)
    {
        if (hasHit || collision == null)
        {
            return;
        }

        Enemy enemy = collision.GetComponent<Enemy>();
        if (enemy == null)
        {
            enemy = collision.GetComponentInParent<Enemy>();
        }

        if (enemy != null)
        {
            hasHit = true;
            enemy.TakeDamage(damage);
            DisableProjectileCollider();
            Destroy(gameObject);
            return;
        }

        if (collision.CompareTag("walls"))
        {
            hasHit = true;
            DisableProjectileCollider();
            Destroy(gameObject);
        }
    }

    void DisableProjectileCollider()
    {
        Collider2D bulletCollider = GetComponent<Collider2D>();
        if (bulletCollider != null)
        {
            bulletCollider.enabled = false;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, hitRadius);
    }
}
