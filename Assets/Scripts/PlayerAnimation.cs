
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class stickman : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite idleSprite;
    public Sprite walkSprite;
    public Sprite runSprite;
    public Sprite jumpSprite;
    public Sprite dashSprite;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private SpriteRenderer sr;
    private AbyssalDays.PlayerMovement playerMovement;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        playerMovement = GetComponent<AbyssalDays.PlayerMovement>();
    }

    void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");

        bool isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        // Face left or right
        if (moveInput < 0)
            sr.flipX = true;
        else if (moveInput > 0)
            sr.flipX = false;

        // Dash animation
        if (playerMovement != null && playerMovement.isDashing)
        {
            sr.sprite = dashSprite;
            return;
        }

        // Jump animation
        if (!isGrounded)
        {
            sr.sprite = jumpSprite;
        }
        // Walk or run animation
        else if (Mathf.Abs(moveInput) > 0.01f)
        {
            if (Input.GetKey(KeyCode.LeftShift))
                sr.sprite = runSprite;
            else
                sr.sprite = walkSprite;
        }
        // Idle animation
        else
        {
            sr.sprite = idleSprite;
        }
    }
}
