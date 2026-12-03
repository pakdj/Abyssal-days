using IEnumerator = System.Collections.IEnumerator;
using System.Runtime.InteropServices;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{  
    public Rigidbody2D playerRb;
    public float speed;
    public float input;
    public SpriteRenderer spriteRenderer;
    public float jumpForce;

    public LayerMask groundLayer;
    private bool isGrounded;
    public Transform feetPosition;
    public float groundCheckCircle;

    [Header("Double Jump")]
    public int maxjumps = 2;
    private int jumpsRemaining;

    [Header("Dash")]
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;
    private bool isDashing;
    private bool canDash = true;
    // Update is called once per frame
    void Update()
    {
        if (isDashing)
        {
            return;
        }
        
        input = Input.GetAxisRaw("Horizontal");
        if(input < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (input > 0)
        {
            spriteRenderer.flipX = false;
        }

        isGrounded = Physics2D.OverlapCircle(feetPosition.position, groundCheckCircle, groundLayer);

        if (isGrounded)
        {
            jumpsRemaining = maxjumps;
        }

        if (Input.GetButtonDown("Jump"))
        {
            if (isGrounded || jumpsRemaining > 0)
            {
                // Keeps your current X velocity so your horizontal momentum isn't killed
                playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, jumpForce);
                
                // Subtract a jump from our pool
                jumpsRemaining--;
            }
        }

        if (Input.GetKeyDown(KeyCode.Q) && canDash)
        {
            StartCoroutine(Dash());
        }
    }

    void FixedUpdate()
    {
        if (isDashing)
        {
            return;
        }
        
        playerRb.linearVelocity = new Vector2(input * speed, playerRb.linearVelocity.y);
    }

    private IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;
        float originalGravity = playerRb.gravityScale;
        playerRb.gravityScale = 0f;

        // Uses flipX to determine direction correctly
        float dashDirection = spriteRenderer.flipX ? -1f : 1f;
        playerRb.linearVelocity = new Vector2(dashDirection * dashSpeed, 0f);

        yield return new WaitForSeconds(dashDuration);
        
        playerRb.gravityScale = originalGravity;
        isDashing = false;
        
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}
