using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    [Header("Camera Settings")]
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    [Header("Dead Zone")]
    public float deadZoneX = 2f;
    public float deadZoneY = 1f;

    void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 difference = player.position - transform.position;

        Vector3 targetPosition = transform.position;

        if (Mathf.Abs(difference.x) > deadZoneX)
            targetPosition.x = player.position.x - Mathf.Sign(difference.x) * deadZoneX;

        if (Mathf.Abs(difference.y) > deadZoneY)
            targetPosition.y = player.position.y - Mathf.Sign(difference.y) * deadZoneY;

        targetPosition.z = offset.z;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}
