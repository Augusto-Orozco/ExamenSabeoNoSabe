using UnityEngine;

/// <summary>
/// Movimiento 2D vista desde arriba (tipo Zelda / shooter top-down) en 8 direcciones.
/// Requiere: Rigidbody2D (se pone gravedad 0 automáticamente) + Collider2D.
/// Controles: WASD / flechas. Shift para correr.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class TopDownMovement2D : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 5f;
    public bool canSprint = true;
    public float sprintSpeed = 8f;
    [Tooltip("0 = instantáneo")]
    public float acceleration = 0f;

    [Header("Orientación")]
    [Tooltip("Voltear el sprite a la izquierda/derecha")]
    public bool flipSprite = true;
    [Tooltip("Rotar el objeto hacia donde camina (para naves / shooters)")]
    public bool rotateTowardsMovement = false;
    [Tooltip("Rotar el objeto hacia el mouse (shooter top-down)")]
    public bool rotateTowardsMouse = false;
    [Tooltip("Ajuste si el sprite mira hacia arriba en vez de a la derecha (-90)")]
    public float rotationOffset = 0f;
    public SpriteRenderer spriteRenderer;
    public Animator animator;

    [Header("Parámetros del Animator (se ignoran si no existen)")]
    public string speedParam = "Speed";
    public string moveXParam = "MoveX";
    public string moveYParam = "MoveY";

    public bool CanMove { get; set; } = true;
    public Vector2 LastDirection { get; private set; } = Vector2.down;

    Rigidbody2D rb;
    SafeAnimator anim;
    Vector2 input;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        anim = new SafeAnimator(animator);
    }

    void Update()
    {
        input = CanMove && Time.timeScale > 0f ? InputHelper.Move() : Vector2.zero;
        if (input.sqrMagnitude > 0.01f) LastDirection = input.normalized;

        if (flipSprite && spriteRenderer != null && Mathf.Abs(input.x) > 0.01f)
            spriteRenderer.flipX = input.x < 0f;

        if (rotateTowardsMouse)
        {
            Vector2 dir = InputHelper.MouseWorldPosition2D() - transform.position;
            SetAngle(dir);
        }
        else if (rotateTowardsMovement && input.sqrMagnitude > 0.01f)
        {
            SetAngle(input);
        }

        anim.SetFloat(speedParam, input.magnitude);
        anim.SetFloat(moveXParam, LastDirection.x);
        anim.SetFloat(moveYParam, LastDirection.y);
    }

    void FixedUpdate()
    {
        float speed = canSprint && InputHelper.SprintHeld() ? sprintSpeed : moveSpeed;
        Vector2 target = input * speed;
        rb.linearVelocity = acceleration <= 0f
            ? target
            : Vector2.MoveTowards(rb.linearVelocity, target, acceleration * Time.fixedDeltaTime);
    }

    void SetAngle(Vector2 dir)
    {
        if (dir.sqrMagnitude < 0.0001f) return;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + rotationOffset;
        rb.MoveRotation(angle);
    }
}
