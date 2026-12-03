using UnityEngine;

public class stickman : MonoBehaviour
{
    public Sprite idleSprite;
    public Sprite walkSprite;
    public Sprite runSprite;
    public Sprite jumpSprite;

    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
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

        // Choose the picture
        if (!isGrounded)
        {
            sr.sprite = jumpSprite;
        }
        else if (Mathf.Abs(moveInput) > 0.01f)
        {
            if (Input.GetKey(KeyCode.LeftShift))
                sr.sprite = runSprite;
            else
                sr.sprite = walkSprite;
        }
        else
        {
            sr.sprite = idleSprite;
        }
    }
}
