using UnityEngine;

/// <summary>
/// Cámara de tercera persona que orbita al jugador con el mouse (versión generalizada de la de Dark Horizon).
/// Úsala con PlayerMovement3D en modo RelativoACamara. La cámara NO debe ser hija del jugador.
/// Incluye zoom con la rueda y evita atravesar paredes.
/// </summary>
public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform target;
    public string targetTag = "Player";
    [Tooltip("Punto al que mira, relativo al jugador (altura de los hombros)")]
    public Vector3 targetOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Distancia")]
    public float distance = 5f;
    public bool zoomWithScroll = true;
    public float zoomStep = 0.5f;
    public float minDistance = 2f;
    public float maxDistance = 10f;

    [Header("Mouse")]
    public float sensitivityX = 0.15f;
    public float sensitivityY = 0.12f;
    public bool invertY = false;
    public float minPitch = -20f;
    public float maxPitch = 60f;
    [Tooltip("Solo girar mientras mantienes click derecho")]
    public bool requireRightClick = false;
    public bool lockCursor = true;

    [Header("Suavizado y colisión")]
    [Tooltip("0 = sin suavizado")]
    public float followSmoothing = 15f;
    public bool avoidClipping = true;
    public LayerMask collisionLayers = ~0;
    public float collisionRadius = 0.2f;

    float yaw;
    float pitch = 15f;
    Vector3 currentPos;

    void Start()
    {
        FindTarget();
        if (target != null) yaw = target.eulerAngles.y;
        currentPos = transform.position;
    }

    void LateUpdate()
    {
        bool playing = Time.timeScale > 0f;
        UpdateCursor(playing);

        if (target == null) { FindTarget(); return; }

        if (playing && (!requireRightClick || InputHelper.AltFireHeld()))
        {
            Vector2 d = InputHelper.LookDelta();
            yaw += d.x * sensitivityX;
            pitch += (invertY ? d.y : -d.y) * sensitivityY;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        if (zoomWithScroll && playing)
        {
            float scroll = InputHelper.Scroll();
            if (Mathf.Abs(scroll) > 0.01f)
                distance = Mathf.Clamp(distance - Mathf.Sign(scroll) * zoomStep, minDistance, maxDistance);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + targetOffset;
        float dist = distance;

        if (avoidClipping && Physics.SphereCast(focus, collisionRadius, rotation * Vector3.back,
                out RaycastHit hit, distance, collisionLayers, QueryTriggerInteraction.Ignore))
        {
            dist = Mathf.Max(0.3f, hit.distance);
        }

        Vector3 desired = focus + rotation * new Vector3(0f, 0f, -dist);
        currentPos = followSmoothing > 0f
            ? Vector3.Lerp(currentPos, desired, 1f - Mathf.Exp(-followSmoothing * Time.deltaTime))
            : desired;

        transform.SetPositionAndRotation(currentPos, rotation);
    }

    void UpdateCursor(bool playing)
    {
        if (!lockCursor || requireRightClick) return;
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

    void FindTarget()
    {
        if (string.IsNullOrEmpty(targetTag)) return;
        GameObject go = GameObject.FindGameObjectWithTag(targetTag);
        if (go != null) target = go.transform;
    }
}
