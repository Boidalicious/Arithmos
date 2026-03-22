using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movement : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float deceleration = 60f;

    private Rigidbody2D rb;
    private Collider2D mainCollider;
    private Animator animator;
    private SpriteRenderer bodyRenderer;
    private Vector2 input;
    private Vector2 velocity;
    private float baseMoveSpeed;
    private float baseDeceleration;

    void Awake()
    {
        baseMoveSpeed = moveSpeed;
        baseDeceleration = deceleration;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCollider = GetComponent<Collider2D>();
        animator = FindBodyAnimator();
        bodyRenderer = FindBodySpriteRenderer();

        if (mainCollider != null)
        {
            mainCollider.isTrigger = false;
        }

        if (rb != null)
        {
            rb.excludeLayers = 0;
        }

        int defaultLayer = LayerMask.NameToLayer("Default");
        if (defaultLayer >= 0)
        {
            gameObject.layer = defaultLayer;
        }

        EnsureBodyVisible();
    }

    void Update()
    {
        input.x = Input.GetAxisRaw("Horizontal"); 
        input.y = Input.GetAxisRaw("Vertical");
        input = input.normalized;

        if (animator != null)
        {
            animator.SetBool("isMoving", input.sqrMagnitude > 0.01f);
        }

        UpdateFacing();
    }

    void FixedUpdate()
    {
        if (rb == null)
        {
            return;
        }

        if (input.magnitude > 0)
        {
            velocity = input * moveSpeed;
        }
        else
        {
            velocity = Vector2.MoveTowards(velocity, Vector2.zero, deceleration * Time.fixedDeltaTime);
        }

        rb.velocity = velocity;

    }

    public void ResetToBaseStats()
    {
        moveSpeed = baseMoveSpeed;
        deceleration = baseDeceleration;
        velocity = Vector2.zero;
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

    private SpriteRenderer FindBodySpriteRenderer()
    {
        Transform body = transform.Find("body");
        if (body != null)
        {
            SpriteRenderer rendererOnBody = body.GetComponent<SpriteRenderer>();
            if (rendererOnBody != null)
            {
                return rendererOnBody;
            }
        }

        return GetComponentInChildren<SpriteRenderer>();
    }

    private void UpdateFacing()
    {
        if (bodyRenderer == null)
        {
            return;
        }

        if (input.x < -0.01f)
        {
            bodyRenderer.flipX = true;
        }
        else if (input.x > 0.01f)
        {
            bodyRenderer.flipX = false;
        }
    }

    private void EnsureBodyVisible()
    {
        Transform body = transform.Find("body");
        if (body == null)
        {
            return;
        }

        SpriteRenderer bodyRenderer = body.GetComponent<SpriteRenderer>();
        if (bodyRenderer != null)
        {
            bodyRenderer.enabled = true;
        }
    }
}
