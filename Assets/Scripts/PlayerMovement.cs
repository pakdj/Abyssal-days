using System.Collections;
using UnityEngine;

namespace AbyssalDays
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 5f;
        public float sprintSpeed = 8f;
        public float jumpForce = 12f;

        [Header("Ground Check")]
        public Transform groundCheck;
        public float groundCheckRadius = 0.2f;
        public LayerMask groundLayer;

        [Header("Double Jump")]
        public int maxJumps = 2;
        private int jumpsRemaining;

        [Header("Dash")]
        public float dashSpeed = 20f;
        public float dashDuration = 0.2f;
        public float dashCooldown = 1f;

        [Header("Flash Step Passive")]
        public float flashStepSpeedMultiplier = 2f;
        public float flashStepDuration = 1.25f;
        public float flashStepCooldown = 2f;
        public bool isFlashStepping;
        private bool hasFlashStep;

        public bool isDashing;
        private bool canDash = true;

        private Rigidbody2D rb;
        private SpriteRenderer sr;
        private GrapplePull2D grapplePull;

        private float moveInput;
        private bool isSprinting;
        private bool isGrounded;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            sr = GetComponent<SpriteRenderer>();
            grapplePull = GetComponent<GrapplePull2D>();

            jumpsRemaining = maxJumps;
        }

        void Update()
        {
            bool isGrappling = grapplePull != null && grapplePull.isGrappling;

            // Stop normal movement and jump input while dashing or grappling
            if (isDashing || isGrappling)
                return;

            // Left and right movement
            moveInput = Input.GetAxisRaw("Horizontal");

            // Sprint
            isSprinting = Input.GetKey(KeyCode.LeftShift);

            // Face left or right
            if (moveInput < 0)
                sr.flipX = true;
            else if (moveInput > 0)
                sr.flipX = false;

            // Check if player is touching the ground
            if (groundCheck != null)
            {
                isGrounded = Physics2D.OverlapCircle(
                    groundCheck.position,
                    groundCheckRadius,
                    groundLayer
                );
            }
            else
            {
                isGrounded = false;
            }

            // Reset jumps when touching the ground
            if (isGrounded)
            {
                jumpsRemaining = maxJumps;
            }

            // Jump and double jump
            if (Input.GetKeyDown(KeyCode.Space) && jumpsRemaining > 0)
            {
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    jumpForce
                );

                jumpsRemaining--;
            }

            // Dash or Flash Step (when passive is equipped)
            if (Input.GetKeyDown(KeyCode.Q) && canDash)
            {
                if (hasFlashStep)
                    StartCoroutine(FlashStep());
                else
                    StartCoroutine(Dash());
            }
        }

        void FixedUpdate()
        {
            if (isDashing || (grapplePull != null && grapplePull.isGrappling))
                return;

            float baseSpeed = isSprinting ? sprintSpeed : moveSpeed;
            float currentSpeed = isFlashStepping ? baseSpeed * flashStepSpeedMultiplier : baseSpeed;

            rb.linearVelocity = new Vector2(
                moveInput * currentSpeed,
                rb.linearVelocity.y
            );
        }

        private IEnumerator Dash()
        {
            canDash = false;
            isDashing = true;

            float originalGravity = rb.gravityScale;
            rb.gravityScale = 0f;

            // Dash in the direction the player faces
            float dashDirection = sr.flipX ? -1f : 1f;

            rb.linearVelocity = new Vector2(
                dashDirection * dashSpeed,
                0f
            );

            yield return new WaitForSeconds(dashDuration);

            rb.gravityScale = originalGravity;
            isDashing = false;

            yield return new WaitForSeconds(dashCooldown);

            canDash = true;
        }

        private IEnumerator FlashStep()
        {
            canDash = false;
            isFlashStepping = true;

            // Optional brief burst nudge in facing direction on activation
            if (Mathf.Approximately(moveInput, 0f))
            {
                float dir = sr.flipX ? -1f : 1f;
                rb.linearVelocity = new Vector2(dir * (moveSpeed * flashStepSpeedMultiplier), rb.linearVelocity.y);
            }

            yield return new WaitForSeconds(flashStepDuration);

            isFlashStepping = false;

            yield return new WaitForSeconds(flashStepCooldown);

            canDash = true;
        }

        public void SetFlashStepEquipped(bool equipped)
        {
            hasFlashStep = equipped;

            if (!equipped)
            {
                isFlashStepping = false;
            }
        }

        public void SetMaxJumps(int newMaxJumps)
        {
            this.maxJumps = Mathf.Max(1, newMaxJumps);

            if (jumpsRemaining > this.maxJumps)
            {
                jumpsRemaining = this.maxJumps;
            }
            else if (isGrounded)
            {
                jumpsRemaining = this.maxJumps;
            }
        }
    }
}