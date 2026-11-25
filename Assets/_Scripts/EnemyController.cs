using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform frontCheck;
    [SerializeField] private bool spriteFacesRight = true;

    [Header("Checks")]
    [SerializeField] private float edgeCheckDepth = 0.3f;
    [SerializeField] private float wallCheckDistance = 0.1f;

    private Rigidbody2D rb;
    private Collider2D col;
    private int dir; // +1 = moving right, -1 = moving left

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        dir = GetFacingDir();
    }

    private void FixedUpdate()
    {
        Vector2 origin = frontCheck.position;
        Vector2 forward = Vector2.right * dir;

        bool grounded = col.IsTouchingLayers(groundLayer);
        bool groundAhead = Physics2D.Raycast(origin, Vector2.down, edgeCheckDepth, groundLayer);
        bool wallAhead = Physics2D.Raycast(origin, forward, wallCheckDistance, groundLayer);

        if (grounded && (!groundAhead || wallAhead))
            Flip();

        rb.linearVelocity = new Vector2(dir * speed, rb.linearVelocity.y);
    }

    private void Flip()
    {
        dir = -dir;
        Vector3 s = transform.localScale;
        s.x = -s.x;
        transform.localScale = s;
    }

    private int GetFacingDir()
    {
        int scaleSign = transform.localScale.x >= 0 ? 1 : -1;
        return spriteFacesRight ? scaleSign : -scaleSign;
    }

    private void OnDrawGizmosSelected()
    {
        if (frontCheck == null) return;
        Vector3 o = frontCheck.position;
        int d = Application.isPlaying ? dir : GetFacingDir();

        Gizmos.color = Color.yellow; // cliff ray
        Gizmos.DrawLine(o, o + Vector3.down * edgeCheckDepth);
        Gizmos.color = Color.cyan; // wall ray
        Gizmos.DrawLine(o, o + Vector3.right * d * wallCheckDistance);
    }
}
