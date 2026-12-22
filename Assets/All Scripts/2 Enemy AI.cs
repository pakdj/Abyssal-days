using System.Collections;
using UnityEngine;

public class MeleeEnemy : MonoBehaviour
{
    [Header("Player Detection")]
    public Transform player;
    public float detectionRange = 7f;

    [Header("Movement")]
    public float moveSpeed = 3f;

    [Header("Jump")]
    public float jumpForce = 10f;
    public float jumpHeightThreshold = 2f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Attack")]
    public float attackRange = 1.5f;
    public float attackDamage = 15f;
    public float attackDelay = 0.5f;
    public float attackCooldown = 1.5f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private bool isGrounded;
    private bool hasJumped;
    private bool isAttacking;
    private float nextAttackTime;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (player == null)
            return;

        // Check whether the enemy is touching the ground
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        if (isGrounded)
            hasJumped = false;

        // Calculate distance to player
        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        // Stop if player is outside detection range
        if (distance > detectionRange)
        {
            StopMoving();
            return;
        }

        // Face the player
        if (player.position.x < transform.position.x)
            sr.flipX = true;
        else
            sr.flipX = false;

        // Attack when close enough
        if (distance <= attackRange)
        {
            StopMoving();

            if (!isAttacking && Time.time >= nextAttackTime)
                StartCoroutine(Attack());

            return;
        }

        // Chase the player
        if (!isAttacking)
            ChasePlayer();

        // Jump if player is higher
        if (player.position.y - transform.position.y > jumpHeightThreshold)
        {
            if (isGrounded && !hasJumped)
                Jump();
        }
    }

    void ChasePlayer()
    {
        float direction = Mathf.Sign(
            player.position.x - transform.position.x
        );

        rb.linearVelocity = new Vector2(
            direction * moveSpeed,
            rb.linearVelocity.y
        );
    }

    void StopMoving()
    {
        rb.linearVelocity = new Vector2(
            0f,
            rb.linearVelocity.y
        );
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            jumpForce
        );

        hasJumped = true;
    }

    IEnumerator Attack()
    {
        isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;

        // Wait before the attack hits
        yield return new WaitForSeconds(attackDelay);

        // Check whether player is still within attack range
        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= attackRange)
        {
            PlayerHealth health = player.GetComponent<PlayerHealth>();

            if (health != null)
                health.TakeDamage(attackDamage);
        }

        isAttacking = false;
    }
}
