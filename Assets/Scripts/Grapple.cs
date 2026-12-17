using UnityEngine;

namespace AbyssalDays
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class GrapplePull2D : MonoBehaviour
    {
        [Header("Grapple Settings")]
        public float maxDistance = 12f;
        public float pullSpeed = 18f;
        public float stopDistance = 1.2f;
        public LayerMask grappleLayers;

        [Header("Passive Equip")]
        public bool isGrappleEquipped = true;

        [Header("Optional Visuals")]
        public LineRenderer lineRenderer;

        [Header("Debug")]
        public bool showDebugRay = true;

        public bool isGrappling;

        private Rigidbody2D rb;
        private PlayerMovement movement;
        private Vector2 grapplePoint;
        private float originalGravityScale;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            movement = GetComponent<PlayerMovement>();
            originalGravityScale = rb.gravityScale;

            if (lineRenderer != null)
            {
                lineRenderer.positionCount = 2;
                lineRenderer.enabled = false;
            }
        }

        void Update()
        {
            if (movement != null && movement.isDashing)
                return;

            if (showDebugRay && Camera.main != null)
            {
                Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Vector2 aimDir = ((Vector2)mouseWorld - rb.position).normalized;
                Debug.DrawRay(rb.position + aimDir * 0.15f, aimDir * maxDistance, Color.cyan);
            }

            if (Input.GetMouseButtonDown(0))
            {
                TryStartGrapple();
            }
            else if (Input.GetMouseButtonUp(0) || Input.GetKeyDown(KeyCode.Space))
            {
                StopGrapple();
            }

            UpdateLineVisual();
        }

        void FixedUpdate()
        {
            if (!isGrappling)
                return;

            Vector2 toTarget = grapplePoint - rb.position;
            float distance = toTarget.magnitude;

            if (distance <= stopDistance)
            {
                StopGrapple();
                return;
            }

            Vector2 direction = toTarget / distance;
            rb.linearVelocity = direction * pullSpeed;
        }

        public void SetGrappleEquipped(bool equipped)
        {
            isGrappleEquipped = equipped;

            if (!isGrappleEquipped && isGrappling)
            {
                StopGrapple();
            }
        }

        private void TryStartGrapple()
        {
            if (!isGrappleEquipped)
                return;

            if (Camera.main == null)
                return;

            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 aimDir = ((Vector2)mouseWorld - rb.position).normalized;
            Vector2 origin = rb.position + aimDir * 0.15f;

            RaycastHit2D hit = Physics2D.Raycast(origin, aimDir, maxDistance, grappleLayers);
            if (hit.collider == null)
                return;

            grapplePoint = hit.point;
            isGrappling = true;
            rb.gravityScale = 0f;

            if (lineRenderer != null)
            {
                lineRenderer.enabled = true;
            }
        }

        public void StopGrapple()
        {
            if (!isGrappling)
                return;

            isGrappling = false;
            rb.gravityScale = originalGravityScale;

            if (lineRenderer != null)
            {
                lineRenderer.enabled = false;
            }
        }

        private void UpdateLineVisual()
        {
            if (lineRenderer == null || !isGrappling)
                return;

            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, grapplePoint);
        }
    }
}