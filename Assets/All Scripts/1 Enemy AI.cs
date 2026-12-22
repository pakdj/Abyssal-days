
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Patrol")]
    public Transform pointA;
    public Transform pointB;
    public float patrolSpeed = 2f;

    [Header("Attack")]
    public Transform player;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float detectionRange = 6f;
    public float fireRate = 1.5f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool movingToB = true;
    private float nextFireTime;

    private float firePointX;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (pointA == null || pointB == null)
        {
            Debug.LogError("Please assign Point A and Point B!");
            enabled = false;
            return;
        }

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        if (firePoint != null)
        {
            firePointX = Mathf.Abs(firePoint.localPosition.x);
        }

        movingToB = Mathf.Abs(rb.position.x - pointB.position.x) >
                    Mathf.Abs(rb.position.x - pointA.position.x);
    }

    void Update()
    {
        if (player == null || bulletPrefab == null || firePoint == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= detectionRange)
        {
            bool facingRight =
                player.position.x > transform.position.x;

            // Face the player
            sr.flipX = facingRight;

            // Move FirePoint to the correct side
            Vector3 firePosition = firePoint.localPosition;

            firePosition.x = facingRight
                ? firePointX
                : -firePointX;

            firePoint.localPosition = firePosition;

            // Shoot at intervals
            if (Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + fireRate;
            }
        }
    }

    void FixedUpdate()
    {
        if (player != null &&
            Vector2.Distance(transform.position, player.position)
            <= detectionRange)
        {
            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );

            return;
        }

        float targetX = movingToB
            ? pointB.position.x
            : pointA.position.x;

        float newX = Mathf.MoveTowards(
            rb.position.x,
            targetX,
            patrolSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(new Vector2(newX, rb.position.y));

        sr.flipX = movingToB;

        if (Mathf.Abs(newX - targetX) < 0.001f)
        {
            movingToB = !movingToB;
        }
    }

    void Shoot()
    {
        Vector2 direction =
            (player.position - firePoint.position).normalized;

        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        bullet.GetComponent<EnemyBullet>().SetDirection(direction);
    }
}
