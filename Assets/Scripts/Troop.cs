using UnityEngine;

public class Troop : MonoBehaviour
{
    public Transform target;
    public float speed = 5f;
    public float slowRadius = 2f;
    public float minDistance = 0.2f;
    public float fanAngleOffset = 0f; // Offset angle (set per troop)

    private float targetRadius = 0f;
    private Vector3 desiredOffset;

    void Start()
    {
        if (target != null)
        {
            var col = target.GetComponent<Collider2D>();
            if (col != null)
                targetRadius = col.bounds.extents.magnitude;
            else
            {
                var sr = target.GetComponent<SpriteRenderer>();
                if (sr != null)
                    targetRadius = sr.bounds.extents.magnitude;
            }

            // Compute initial offset position based on fanAngleOffset
            desiredOffset = Quaternion.Euler(0, 0, fanAngleOffset) * Vector3.up * (targetRadius + minDistance + 0.5f);
        }
    }

    void Update()
    {
        if (target == null) return;

        // Compute the desired position in a fan formation
        Vector3 desiredPosition = target.position + desiredOffset;
        Vector3 direction = desiredPosition - transform.position;
        float distance = direction.magnitude;

        if (distance > 0.05f)
        {
            direction.Normalize();

            // Rotate to face target
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * 5f);

            // Smoothly move toward the fan position
            float adjustedSpeed = speed * Mathf.Clamp01(distance / slowRadius);
            transform.position += direction * adjustedSpeed * Time.deltaTime;
        }
    }
}
