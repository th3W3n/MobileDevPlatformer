using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Joystick joystick;
    [Range(0f, 1f)][SerializeField] private float joystickSensitivityH = 0.5f;
    [Range(0f, 1f)][SerializeField] private float joystickSensitivityV = 0.5f;
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float responsiveness = 10f;
    //change jumpImpulse & rb gravity scale to get the right jump height and speed
    [SerializeField] private float jumpImpulse = 30f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.9f, 0.1f);

    private Vector2 spawnPos;

    [SerializeField] private float invulnerableDuration = 1f;
    private float invulnerableTimer;
    [SerializeField] private float respawnDuration = 2f;
    private bool isDead;

    [SerializeField] private CameraShake cameraShake;

    [Header("Health")]
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private HealthBar healthBar;
    private int health;

    private const int IDLE = 0, RUN = 1, JUMP = 2, FALL = 3;
    private float moveInput;
    private bool upHeld;
    private bool isGrounded;
    private bool jumpRequested, isJumping;

    private Rigidbody2D rb;
    private Animator ac;
    private SpriteRenderer sr;

    private MovingPlatform platform;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ac = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }
    private void Start()
    {
        spawnPos = transform.position;
        health = maxHealth;
        healthBar.SetHealth(health, maxHealth);
    }
    private void Update()
    {
        GroundCheck();
        HandleInput();
        UpdateAnimation();

        if (invulnerableTimer > 0f)
            invulnerableTimer -= Time.deltaTime;
    }
    private void FixedUpdate()
    {
        if (isDead) return;
        Move();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("DeathZone"))
            Die();
        else if (other.TryGetComponent(out Flag flag))
        {
            spawnPos = flag.transform.position;
            flag.SetReached();
        }
        else if (other.TryGetComponent(out Coin coin))
            coin.Collect();
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
            TakeDamage();
    }
    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
    }

    //-------------------------------------------------------------

    private void HandleInput()
    {
        float h = joystick.Horizontal;
        float v = joystick.Vertical;
        moveInput = Mathf.Abs(h) > joystickSensitivityH ? h : 0f;

        bool upNow = v > joystickSensitivityV;
        if (upNow && !upHeld && isGrounded && !isJumping)
            jumpRequested = true;
        upHeld = upNow;

        if (moveInput > 0) sr.flipX = false;
        else if (moveInput < 0) sr.flipX = true;
    }
    private void Move()
    {
        float platformVx = platform != null ? platform.Velocity.x : 0f;
        float targetSpeed = moveInput * maxSpeed + platformVx;
        float speedDiff = targetSpeed - rb.linearVelocity.x;
        rb.AddForce(Vector2.right * speedDiff * responsiveness * rb.mass);

        if (jumpRequested)
        {
            GM.Instance.SoundManager.PlaySFX(AudioName.JUMP);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpImpulse, ForceMode2D.Impulse);
            jumpRequested = false;
            isJumping = true;
        }
    }
    private void GroundCheck()
    {
        Collider2D ground = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer);
        isGrounded = ground != null;
        platform = isGrounded ? ground.GetComponent<MovingPlatform>() : null;

        float platformVy = platform != null ? platform.Velocity.y : 0f;
        if (isGrounded && rb.linearVelocity.y - platformVy <= 0.01f)
            isJumping = false;
    }
    private void UpdateAnimation()
    {
        int state;
        if (isGrounded && !isJumping)
            state = moveInput != 0 ? RUN : IDLE;
        else if (rb.linearVelocity.y > 0.1f)
            state = JUMP;
        else
            state = FALL;

        ac.SetInteger("AnimState", state);
    }
    private void TakeDamage()
    {
        if (invulnerableTimer > 0f) return;
        invulnerableTimer = invulnerableDuration;

        GM.Instance.SoundManager.PlaySFX(AudioName.HURT);
        health--;
        healthBar.SetHealth(health, maxHealth);
        cameraShake.Shake();
        ac.SetTrigger("Hit");

        if (health <= 0) Die();
    }

    private void Die()
    {
        if (isDead) return; //only die once
        isDead = true;

        GM.Instance.SoundManager.PlaySFX(AudioName.DEATH);
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        Invoke(nameof(Respawn), respawnDuration);
    }

    private void Respawn()
    {
        GM.Instance.SoundManager.PlaySFX(AudioName.RESPAWN);
        rb.simulated = true;
        rb.position = spawnPos;
        isJumping = false;
        jumpRequested = false;

        health = maxHealth;
        healthBar.SetHealth(health, maxHealth);
        invulnerableTimer = invulnerableDuration; // brief safety after respawning
        isDead = false;
    }
}