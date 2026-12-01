using UnityEngine;

/// <summary>
/// Movimiento 3D con CharacterController (tercera persona / vista de arriba).
/// Modos:
///  - RelativoACamara: W va hacia donde mira la cámara (usar con ThirdPersonCamera). El personaje gira hacia donde camina.
///  - Tanque: W/S avanza, A/D gira (como el PlayerMovement de Dark Horizon).
///  - EjesDelMundo: W = +Z, D = +X (vista isométrica / desde arriba).
/// Controles: WASD, Shift correr, Espacio saltar.
/// La cámara NO debe ser hija del jugador en modo RelativoACamara.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement3D : MonoBehaviour
{
    public enum ControlMode { RelativoACamara, Tanque, EjesDelMundo }

    [Header("Modo")]
    public ControlMode mode = ControlMode.RelativoACamara;
    [Tooltip("Vacío = Camera.main")]
    public Transform cameraTransform;

    [Header("Velocidad")]
    public float walkSpeed = 5f;
    public bool canSprint = true;
    public float sprintSpeed = 8f;
    [Tooltip("Grados por segundo al girar hacia donde camina")]
    public float rotationSpeed = 720f;
    [Tooltip("Grados por segundo en modo Tanque")]
    public float tankTurnSpeed = 150f;

    [Header("Salto y gravedad")]
    public bool canJump = true;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    [Header("Animator (opcional, se ignoran si no existen)")]
    public Animator animator;
    public string speedParam = "Speed";
    public string groundedParam = "Grounded";
    public string jumpTrigger = "Jump";

    public bool CanMove { get; set; } = true;
    public bool IsGrounded => controller.isGrounded;
    public float CurrentSpeed { get; private set; }

    CharacterController controller;
    SafeAnimator anim;
    float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (animator != null) animator.applyRootMotion = false;
        anim = new SafeAnimator(animator);
    }

    void Update()
    {
        bool controls = CanMove && Time.timeScale > 0f;
        Vector2 input = controls ? InputHelper.Move() : Vector2.zero;
        float speed = controls && canSprint && InputHelper.SprintHeld() ? sprintSpeed : walkSpeed;
        Vector3 move;

        switch (mode)
        {
            case ControlMode.Tanque:
                transform.Rotate(0f, input.x * tankTurnSpeed * Time.deltaTime, 0f);
                move = transform.forward * input.y;
                break;

            case ControlMode.RelativoACamara:
                Transform cam = cameraTransform != null ? cameraTransform
                              : (Camera.main != null ? Camera.main.transform : null);
                if (cam != null)
                {
                    Vector3 forward = cam.forward; forward.y = 0f; forward.Normalize();
                    Vector3 right = cam.right; right.y = 0f; right.Normalize();
                    move = forward * input.y + right * input.x;
                }
                else move = new Vector3(input.x, 0f, input.y);
                RotateTowards(move);
                break;

            default:
                move = new Vector3(input.x, 0f, input.y);
                RotateTowards(move);
                break;
        }

        // Gravedad y salto
        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;

        if (controls && canJump && controller.isGrounded && InputHelper.JumpDown())
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            anim.SetTrigger(jumpTrigger);
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * speed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        CurrentSpeed = new Vector2(move.x, move.z).magnitude * speed;
        anim.SetFloat(speedParam, CurrentSpeed);
        anim.SetBool(groundedParam, controller.isGrounded);
    }

    void RotateTowards(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.001f) return;
        Quaternion target = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, target, rotationSpeed * Time.deltaTime);
    }

    /// Mover al jugador a una posición (el CharacterController no deja asignar position directo).
    public void Teleport(Vector3 position)
    {
        controller.enabled = false;
        transform.position = position;
        controller.enabled = true;
        verticalVelocity = 0f;
    }

    /// Impulso vertical (trampolín, rebote).
    public void Launch(float upVelocity) => verticalVelocity = upVelocity;
}
