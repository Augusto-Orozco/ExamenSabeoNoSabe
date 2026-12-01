using UnityEngine;

/// <summary>
/// Controlador de primera persona (FPS): mouse para mirar, WASD, Shift correr, Espacio saltar.
/// Setup: objeto Player con CharacterController + este script. La Main Camera como HIJA del Player (a la altura de los ojos, ej. y = 0.7).
/// El cursor se bloquea mientras se juega y se libera solo cuando el juego está en pausa (timeScale = 0).
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Cámara")]
    [Tooltip("Vacío = la primera Camera hija")]
    public Transform cameraPivot;
    public float mouseSensitivity = 0.1f;
    public bool invertY = false;
    public float minPitch = -85f;
    public float maxPitch = 85f;
    public bool lockCursor = true;

    [Header("Movimiento")]
    public float walkSpeed = 5f;
    public bool canSprint = true;
    public float sprintSpeed = 8f;

    [Header("Salto y gravedad")]
    public bool canJump = true;
    public float jumpHeight = 1.2f;
    public float gravity = -20f;

    public bool CanMove { get; set; } = true;
    public bool CanLook { get; set; } = true;
    public bool IsGrounded => controller.isGrounded;

    CharacterController controller;
    float pitch;
    float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraPivot == null)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null) cameraPivot = cam.transform;
        }
        if (cameraPivot == null) Debug.LogWarning("[FirstPersonController] Pon la cámara como hija del jugador.", this);
    }

    void Update()
    {
        bool playing = Time.timeScale > 0f;
        UpdateCursor(playing);

        // Mirar
        if (CanLook && playing && cameraPivot != null)
        {
            Vector2 d = InputHelper.LookDelta() * mouseSensitivity;
            transform.Rotate(0f, d.x, 0f);
            pitch += (invertY ? d.y : -d.y);
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        // Moverse
        bool controls = CanMove && playing;
        Vector2 input = controls ? InputHelper.Move() : Vector2.zero;
        float speed = controls && canSprint && InputHelper.SprintHeld() ? sprintSpeed : walkSpeed;
        Vector3 move = transform.right * input.x + transform.forward * input.y;

        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        if (controls && canJump && controller.isGrounded && InputHelper.JumpDown())
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * speed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    void UpdateCursor(bool playing)
    {
        if (!lockCursor) return;
        CursorLockMode wanted = playing ? CursorLockMode.Locked : CursorLockMode.None;
        if (Cursor.lockState != wanted)
        {
            Cursor.lockState = wanted;
            Cursor.visible = !playing;
        }
    }

    void OnDisable()
    {
        if (!lockCursor) return;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Teleport(Vector3 position)
    {
        controller.enabled = false;
        transform.position = position;
        controller.enabled = true;
        verticalVelocity = 0f;
    }
}
