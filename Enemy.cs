using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    public bool IsDead { get; private set; }

    [Header("Stats")]
    [SerializeField] private float maxHealth = 3f;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float acceleration = 18f;

    [Header("Detection")]
    [SerializeField] private float aggroRange = 8f;
    [SerializeField] private float stopDistance = 1.2f;
    [SerializeField] private float loseTargetRange = 11f;

    [Header("Roaming")]
    [SerializeField] private bool canRoam = true;
    [SerializeField] private float roamRadius = 2.5f;
    [SerializeField] private float roamIntervalMin = 1.5f;
    [SerializeField] private float roamIntervalMax = 3.5f;

    [Header("Contact Damage")]
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private float damageCooldown = 0.75f;
    [SerializeField] private float hitboxRadius = 0.45f;

    [Header("Spawn")]
    [SerializeField] private float spawnDelay = 0f;

    [Header("Boss Reward")]
    [SerializeField] private GameObject assetToShowWhenDead;
    [SerializeField] private GameObject[] objectsToActivateWhenDead;

    private float currentHealth;
    private Transform player;
    private Rigidbody2D rb;
    private Collider2D[] hurtColliders;
    private SpriteRenderer sr;
    private Vector2 spawnPosition;
    private Vector2 currentVelocity;
    private Vector2 roamTarget;
    private float nextRoamTime;
    private float nextDamageTime;
    private float spawnReadyTime;

    private enum EnemyState
    {
        Idle,
        Roaming,
        Chasing
    }

    private EnemyState currentState;

    private void Awake()
    {
        IsDead = false;
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.bodyType = RigidbodyType2D.Dynamic;

        hurtColliders = GetComponentsInChildren<Collider2D>(true);
        if (hurtColliders == null || hurtColliders.Length == 0)
        {
            CircleCollider2D circle = gameObject.AddComponent<CircleCollider2D>();
            circle.radius = hitboxRadius;
            hurtColliders = new Collider2D[] { circle };
        }

        for (int i = 0; i < hurtColliders.Length; i++)
        {
            if (hurtColliders[i] != null)
            {
                hurtColliders[i].isTrigger = false;
            }
        }

        sr = GetComponentInChildren<SpriteRenderer>();
        spawnPosition = transform.position;
        UpdateRewardVisibility();
    }

    private void Start()
    {
        spawnReadyTime = Time.time + spawnDelay;
        TryFindPlayer();
        PickNewRoamTarget(true);
        UpdateSpawnVisibility();
        UpdateRewardVisibility();
    }

    private void OnEnable()
    {
        IsDead = false;
        currentHealth = maxHealth;
        spawnReadyTime = Time.time + spawnDelay;
        currentVelocity = Vector2.zero;
        transform.position = spawnPosition;

        if (rb != null)
        {
            rb.position = spawnPosition;
        }

        UpdateSpawnVisibility();
        UpdateRewardVisibility();
    }

    private void UpdateRewardVisibility()
    {
        if (assetToShowWhenDead != null)
        {
            assetToShowWhenDead.SetActive(false);
        }
    }

    private void FixedUpdate()
    {
        if (Time.time < spawnReadyTime)
        {
            currentVelocity = Vector2.zero;
            transform.position = spawnPosition;
            rb.position = spawnPosition;
            UpdateSpawnVisibility();
            return;
        }

        UpdateSpawnVisibility();

        if (player == null)
        {
            TryFindPlayer();
        }

        UpdateState();
        Move();
        UpdateFacing();
    }

    private void TryFindPlayer()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void UpdateState()
    {
        if (player == null)
        {
            currentState = EnemyState.Idle;
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= aggroRange)
        {
            currentState = EnemyState.Chasing;
            return;
        }

        if (currentState == EnemyState.Chasing && distanceToPlayer <= loseTargetRange)
        {
            return;
        }

        if (!canRoam)
        {
            currentState = EnemyState.Idle;
            return;
        }

        if (Time.time >= nextRoamTime || Vector2.Distance(transform.position, roamTarget) < 0.2f)
        {
            PickNewRoamTarget(false);
        }

        currentState = EnemyState.Roaming;
    }

    private void Move()
    {
        Vector2 desiredVelocity = Vector2.zero;

        if (currentState == EnemyState.Chasing && player != null)
        {
            Vector2 toPlayer = (Vector2)player.position - rb.position;
            float distanceToPlayer = toPlayer.magnitude;

            if (distanceToPlayer > stopDistance)
            {
                desiredVelocity = toPlayer.normalized * moveSpeed;
            }
        }
        else if (currentState == EnemyState.Roaming)
        {
            Vector2 toTarget = roamTarget - rb.position;

            if (toTarget.magnitude > 0.1f)
            {
                desiredVelocity = toTarget.normalized * (moveSpeed * 0.6f);
            }
        }

        currentVelocity = Vector2.MoveTowards(currentVelocity, desiredVelocity, acceleration * Time.fixedDeltaTime);
        rb.MovePosition(rb.position + currentVelocity * Time.fixedDeltaTime);
    }

    private void PickNewRoamTarget(bool immediate)
    {
        roamTarget = spawnPosition + Random.insideUnitCircle * roamRadius;
        float delay = Random.Range(roamIntervalMin, roamIntervalMax);
        nextRoamTime = immediate ? Time.time : Time.time + delay;
    }

    private void UpdateFacing()
    {
        if (sr == null || Mathf.Abs(rb.velocity.x) < 0.05f)
        {
            return;
        }

        sr.flipX = rb.velocity.x < 0f;
    }

    private void UpdateSpawnVisibility()
    {
        bool isSpawnReady = Time.time >= spawnReadyTime;

        if (sr != null)
        {
            sr.enabled = isSpawnReady;
        }

        if (hurtColliders != null)
        {
            for (int i = 0; i < hurtColliders.Length; i++)
            {
                if (hurtColliders[i] != null)
                {
                    hurtColliders[i].enabled = isSpawnReady;
                }
            }
        }
    }

    public void TakeDamage(float damage)
    {
        if (IsDead)
        {
            return;
        }

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0f);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        IsDead = true;

        if (objectsToActivateWhenDead != null)
        {
            for (int i = 0; i < objectsToActivateWhenDead.Length; i++)
            {
                if (objectsToActivateWhenDead[i] != null)
                {
                    objectsToActivateWhenDead[i].SetActive(true);
                }
            }
        }

        if (assetToShowWhenDead != null)
        {
            if (assetToShowWhenDead.scene.IsValid())
            {
                assetToShowWhenDead.transform.SetParent(null);
                assetToShowWhenDead.SetActive(true);
            }
            else
            {
                GameObject rewardInstance = Instantiate(assetToShowWhenDead, transform.position, Quaternion.identity);
                rewardInstance.SetActive(true);
            }
        }

        Destroy(gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamagePlayer(collision.collider);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamagePlayer(other);
    }

    private void TryDamagePlayer(Collider2D other)
    {
        if (Time.time < spawnReadyTime || Time.time < nextDamageTime || !other.CompareTag("Player"))
        {
            return;
        }

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            playerHealth = other.GetComponentInParent<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            return;
        }

        playerHealth.TakeDamage(contactDamage);
        nextDamageTime = Time.time + damageCooldown;
    }
}
