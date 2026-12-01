using UnityEngine;

/// <summary>
/// Movimiento 2D de plataformas (vista lateral): izquierda/derecha + salto.
/// Incluye: coyote time, jump buffer, salto variable, doble salto, caída rápida, flip del sprite y Animator opcional.
/// Requiere: Rigidbody2D (Dynamic) + un Collider2D. El suelo puede estar en cualquier layer (o filtra con groundLayers).
/// Controles: A/D o flechas, Espacio / W para saltar.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movimiento horizontal")]
    public float moveSpeed = 7f;
    [Tooltip("Qué tan rápido acelera/frena. 0 = instantáneo")]
    public float acceleration = 0f;

    [Header("Salto")]
    public bool canJump = true;
    public float jumpForce = 12f;
    [Tooltip("Saltos extra en el aire (1 = doble salto)")]
    public int extraJumps = 0;
    [Tooltip("Segundos en los que aún puedes saltar después de dejar el suelo")]
    public float coyoteTime = 0.1f;
    [Tooltip("Si presionas saltar justo antes de caer al suelo, igual salta")]
    public float jumpBufferTime = 0.1f;
    [Tooltip("Al soltar el botón se corta el salto. 1 = sin corte")]
    [Range(0f, 1f)] public float jumpCutMultiplier = 0.5f;
    [Tooltip("W / flecha arriba también saltan")]
    public bool jumpWithUpKey = true;
    [Tooltip("Gravedad extra al caer. 1 = normal")]
    public float fallGravityMultiplier = 1.5f;

    [Header("Detección de suelo")]
    public LayerMask groundLayers = ~0;
    public float groundCheckDistance = 0.08f;

    [Header("Visual")]
    public bool flipSprite = true;
    [Tooltip("Voltear con la escala (voltea también a los hijos, ej. FirePoint) en vez de flipX")]
    public bool flipWithScale = false;
    public SpriteRenderer spriteRenderer;
    public Animator animator;

    [Header("Parámetros del Animator (se ignoran si no existen)")]
    public string speedParam = "Speed";
    public string groundedParam = "Grounded";
    public string verticalSpeedParam = "VelY";
    public string jumpTrigger = "Jump";

    public bool CanMove { get; set; } = true;
    public bool IsGrounded { get; private set; }
    /// 1 = derecha, -1 = izquierda
    public float Facing { get; private set; } = 1f;
    public Rigidbody2D Body => rb;

    Rigidbody2D rb;
    Collider2D col;
    SafeAnimator anim;
    float inputX;
    float coyoteTimer;
    float bufferTimer;
    float baseGravity;
    float controlLockTimer;
    int jumpsLeft;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        baseGravity = rb.gravityScale;

        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        anim = new SafeAnimator(animator);

        if (col == null) Debug.LogWarning($"[PlayerMovement2D] '{name}' necesita un Collider2D para detectar el suelo.", this);
    }

    void Update()
    {
        if (controlLockTimer > 0f) controlLockTimer -= Time.deltaTime;
        bool controls = CanMove && controlLockTimer <= 0f && Time.timeScale > 0f;

        inputX = controls ? InputHelper.Horizontal() : 0f;
        IsGrounded = CheckGround();

        // Coyote time
        if (IsGrounded)
        {
            coyoteTimer = coyoteTime;
            jumpsLeft = extraJumps;
        }
        else coyoteTimer -= Time.deltaTime;

        // Salto
        bool jumpDown = controls && canJump && (InputHelper.JumpDown() || (jumpWithUpKey && InputHelper.UpDown()));
        bool jumpReleased = InputHelper.JumpUp() || (jumpWithUpKey && InputHelper.UpUp());

        if (jumpDown) bufferTimer = jumpBufferTime;
        else bufferTimer -= Time.deltaTime;

        if (bufferTimer > 0f)
        {
            if (coyoteTimer > 0f)
            {
                Jump();
                coyoteTimer = 0f;
                bufferTimer = 0f;
            }
            else if (jumpDown && jumpsLeft > 0)
            {
                Jump();
                jumpsLeft--;
                bufferTimer = 0f;
            }
        }

        if (jumpReleased && rb.linearVelocity.y > 0f && jumpCutMultiplier < 1f)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);

        // Flip
        if (Mathf.Abs(inputX) > 0.01f) SetFacing(Mathf.Sign(inputX));

        // Animator
        anim.SetFloat(speedParam, Mathf.Abs(inputX * moveSpeed));
        anim.SetBool(groundedParam, IsGrounded);
        anim.SetFloat(verticalSpeedParam, rb.linearVelocity.y);
    }

    void FixedUpdate()
    {
        if (controlLockTimer <= 0f)
        {
            float target = inputX * moveSpeed;
            float vx = acceleration <= 0f
                ? target
                : Mathf.MoveTowards(rb.linearVelocity.x, target, acceleration * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(vx, rb.linearVelocity.y);
        }

        rb.gravityScale = rb.linearVelocity.y < 0f ? baseGravity * fallGravityMultiplier : baseGravity;
    }

    // ---------------- Públicos ----------------

    public void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        anim.SetTrigger(jumpTrigger);
    }

    /// Rebote (ej. al pisar un enemigo).
    public void Bounce(float force) => rb.linearVelocity = new Vector2(rb.linearVelocity.x, force);

    /// Empuje que quita el control un momento (ej. al recibir daño).
    public void Knockback(Vector2 velocity, float stunTime = 0.2f)
    {
        rb.linearVelocity = velocity;
        controlLockTimer = stunTime;
    }

    public void SetFacing(float direction)
    {
        Facing = direction >= 0f ? 1f : -1f;
        if (!flipSprite) return;

        if (flipWithScale)
        {
            Vector3 s = transform.localScale;
            s.x = Mathf.Abs(s.x) * Facing;
            transform.localScale = s;
        }
        else if (spriteRenderer != null)
        {
            spriteRenderer.flipX = Facing < 0f;
        }
    }

    // ---------------- Interno ----------------

    bool CheckGround()
    {
        if (col == null) return false;
        Bounds b = col.bounds;
        Vector2 center = new Vector2(b.center.x, b.min.y - groundCheckDistance * 0.5f);
        Vector2 size = new Vector2(b.size.x * 0.9f, groundCheckDistance);

        foreach (Collider2D c in Physics2D.OverlapBoxAll(center, size, 0f, groundLayers))
        {
            if (c != null && !c.isTrigger && c.attachedRigidbody != rb) return true;
        }
        return false;
    }

    void OnDrawGizmosSelected()
    {
        Collider2D c = GetComponent<Collider2D>();
        if (c == null) return;
        Bounds b = c.bounds;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(new Vector3(b.center.x, b.min.y - groundCheckDistance * 0.5f),
                            new Vector3(b.size.x * 0.9f, groundCheckDistance));
    }
}
