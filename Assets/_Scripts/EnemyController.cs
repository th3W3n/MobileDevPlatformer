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

    [Header("Sight & Attack")]
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private float sightRange = 6f;
    [SerializeField] private float chaseSpeed = 4f;
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float attackCooldown = 1f;

    private Rigidbody2D rb;
    private Collider2D col;
    private Animator ac;
    private int dir; // +1 = moving right, -1 = moving left
    private float attackTimer;
    private bool seesPlayer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        ac = GetComponent<Animator>();
        dir = GetFacingDir();
    }

    private void FixedUpdate()
    {
        if (attackTimer > 0f) attackTimer -= Time.fixedDeltaTime;

        RaycastHit2D hit = Physics2D.Linecast
        (transform.position, SightEnd(), groundLayer | playerLayer);
        seesPlayer = hit &&
        ((1 << hit.collider.gameObject.layer) & playerLayer) != 0;
        bool blocked = col.IsTouchingLayers(groundLayer) && !CanMoveForward();

        if (seesPlayer && hit.distance > attackRange && !blocked) //Chase
            SetSpeed(chaseSpeed);
        else if (seesPlayer) //close enough, or at an edge/wall
            Attack();
        else if (attackTimer > 0f) //let the attack anim finish
            SetSpeed(0f);
        else
            Patrol(blocked); //Patrol
    }

    private void Patrol(bool blocked)
    {
        if (blocked) Flip();
        SetSpeed(speed);
    }

    private void Attack()
    {
        SetSpeed(0f);
        if (attackTimer > 0f) return;

        ac.SetTrigger("Attack");
        attackTimer = attackCooldown;
    }

    private bool CanMoveForward()
    {
        Vector2 origin = frontCheck.position;
        bool groundAhead = Physics2D.Raycast
        (origin, Vector2.down, edgeCheckDepth, groundLayer);
        bool wallAhead = Physics2D.Raycast
        (origin, Vector2.right * dir, wallCheckDistance, groundLayer);
        return groundAhead && !wallAhead;
    }

    private void SetSpeed(float s)
    => rb.linearVelocity = new Vector2(dir * s, rb.linearVelocity.y);

    private Vector3 SightEnd() => transform.position + Vector3.right * dir * sightRange;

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
        if (!Application.isPlaying) dir = GetFacingDir();
        Vector3 eye = transform.position;

        Gizmos.color = seesPlayer ? Color.green : Color.red; //sight line
        Gizmos.DrawLine(eye, SightEnd());
        Gizmos.color = Color.magenta; //attack range
        Gizmos.DrawWireSphere(eye + Vector3.right * dir * attackRange, 0.1f);

        if (frontCheck == null) return;
        Vector3 o = frontCheck.position;
        Gizmos.color = Color.yellow; //cliff ray
        Gizmos.DrawLine(o, o + Vector3.down * edgeCheckDepth);
        Gizmos.color = Color.cyan; //wall ray
        Gizmos.DrawLine(o, o + Vector3.right * dir * wallCheckDistance);
    }
}
