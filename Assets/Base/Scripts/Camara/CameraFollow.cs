using UnityEngine;

/// <summary>
/// Cámara que sigue a un objetivo con suavizado. Sirve para 2D (plataformas, top-down) y 3D simple (vista fija desde arriba / atrás).
/// Ponlo en la Main Camera. Si 'target' está vacío busca el objeto con tag Player.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform target;
    public string targetTag = "Player";

    [Header("Posición")]
    [Tooltip("Usa la distancia que tiene la cámara al jugador al iniciar como offset")]
    public bool useInitialOffset = true;
    public Vector3 offset = new Vector3(0f, 0f, -10f);
    [Tooltip("Tiempo de suavizado. 0 = instantáneo")]
    public float smoothTime = 0.15f;
    public bool followX = true;
    public bool followY = true;
    public bool followZ = true;

    [Header("Look ahead (2D)")]
    [Tooltip("Adelanta la cámara hacia donde mira/se mueve el jugador")]
    public float lookAheadX = 0f;

    [Header("3D")]
    public bool lookAtTarget = false;

    [Header("Límites del nivel")]
    public bool useBounds = false;
    public Vector2 minBounds = new Vector2(-10f, -5f);
    public Vector2 maxBounds = new Vector2(10f, 5f);

    Vector3 currentPos;
    Vector3 velocity;
    Vector3 lastTargetPos;
    float lookAheadCurrent;

    void Start()
    {
        FindTarget();
        if (target != null && useInitialOffset) offset = transform.position - target.position;
        currentPos = transform.position;
        if (target != null) lastTargetPos = target.position;
    }

    void LateUpdate()
    {
        if (target == null) { FindTarget(); return; }

        Vector3 desired = target.position + offset;

        if (lookAheadX != 0f)
        {
            float dx = target.position.x - lastTargetPos.x;
            if (Mathf.Abs(dx) > 0.001f) lookAheadCurrent = Mathf.Sign(dx) * lookAheadX;
            desired.x += lookAheadCurrent;
        }
        lastTargetPos = target.position;

        if (!followX) desired.x = currentPos.x;
        if (!followY) desired.y = currentPos.y;
        if (!followZ) desired.z = currentPos.z;

        if (useBounds)
        {
            desired.x = Mathf.Clamp(desired.x, minBounds.x, maxBounds.x);
            desired.y = Mathf.Clamp(desired.y, minBounds.y, maxBounds.y);
        }

        currentPos = smoothTime > 0f
            ? Vector3.SmoothDamp(currentPos, desired, ref velocity, smoothTime)
            : desired;

        transform.position = currentPos;
        if (lookAtTarget) transform.LookAt(target);
    }

    /// Pegar la cámara al objetivo sin suavizado (al reaparecer / cambiar de escena).
    public void SnapToTarget()
    {
        if (target == null) return;
        currentPos = target.position + offset;
        velocity = Vector3.zero;
        transform.position = currentPos;
    }

    public void SetTarget(Transform newTarget) => target = newTarget;

    void FindTarget()
    {
        if (string.IsNullOrEmpty(targetTag)) return;
        GameObject go = GameObject.FindGameObjectWithTag(targetTag);
        if (go != null) target = go.transform;
    }

    void OnDrawGizmosSelected()
    {
        if (!useBounds) return;
        Gizmos.color = Color.yellow;
        Vector3 c = new Vector3((minBounds.x + maxBounds.x) / 2f, (minBounds.y + maxBounds.y) / 2f, 0f);
        Vector3 s = new Vector3(maxBounds.x - minBounds.x, maxBounds.y - minBounds.y, 0f);
        Gizmos.DrawWireCube(c, s);
    }
}
