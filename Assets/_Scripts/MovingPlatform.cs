using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    [Tooltip("(4,0) = horizontal, (0,3) = vertical, (3,3) = diagonal")]
    [SerializeField] private Vector2 moveOffset = new Vector2(4f, 0f);
    [SerializeField] private float speed = 2f;

    public Vector2 Velocity { get; private set; }

    private Rigidbody2D rb;
    private Vector2 startPos;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPos = rb.position;
    }

    private void FixedUpdate()
    {
        float distance = moveOffset.magnitude;
        if (distance <= 0f) return;

        // 0 → 1 → 0 → 1 ... back and forth between start and start + offset
        float t = Mathf.PingPong(Time.fixedTime * speed / distance, 1f);
        Vector2 target = startPos + moveOffset * t;

        Velocity = (target - rb.position) / Time.fixedDeltaTime;
        rb.MovePosition(target);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 start = Application.isPlaying ? (Vector3)startPos : transform.position;
        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(start, start + (Vector3)moveOffset);
        Gizmos.DrawWireSphere(start + (Vector3)moveOffset, 0.2f);
    }
}