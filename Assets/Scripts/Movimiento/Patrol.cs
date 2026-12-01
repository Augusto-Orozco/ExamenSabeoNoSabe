using UnityEngine;

/// <summary>
/// Recorre puntos (enemigos que patrullan, plataformas móviles, NPCs). Funciona en 2D y 3D.
/// - Con waypoints: arrastra Transforms vacíos.
/// - Sin waypoints: va y viene entre su posición inicial y posición + offset.
/// Si tiene Rigidbody/Rigidbody2D se mueve con física (ponlo en Kinematic).
/// </summary>
public class Patrol : MonoBehaviour
{
    public enum LoopMode { Ciclo, IdaYVuelta, UnaVez }

    [Header("Ruta")]
    [Tooltip("Puntos a recorrer. Vacío = usa offset")]
    public Transform[] waypoints;
    public Vector3 offset = new Vector3(3f, 0f, 0f);
    public LoopMode loopMode = LoopMode.IdaYVuelta;

    [Header("Movimiento")]
    public float speed = 2f;
    [Tooltip("Pausa en cada punto")]
    public float waitTime = 0.5f;

    [Header("Orientación")]
    public bool flipSprite2D = true;
    public SpriteRenderer spriteRenderer;
    [Tooltip("En 3D, girar hacia donde camina")]
    public bool faceDirection3D = false;

    [Header("Plataforma móvil 2D")]
    [Tooltip("El jugador se mueve con la plataforma al pararse encima")]
    public bool carryPlayer2D = false;
    public string playerTag = "Player";

    public bool IsPaused { get; set; }

    Vector3[] points;
    int index;
    int direction = 1;
    float waitTimer;
    bool finished;
    Rigidbody2D rb2;
    Rigidbody rb3;

    void Start()
    {
        rb2 = GetComponent<Rigidbody2D>();
        rb3 = GetComponent<Rigidbody>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (waypoints != null && waypoints.Length > 0)
        {
            points = new Vector3[waypoints.Length];
            for (int i = 0; i < waypoints.Length; i++)
                points[i] = waypoints[i] != null ? waypoints[i].position : transform.position;
            index = 0;
        }
        else
        {
            points = new[] { transform.position, transform.position + offset };
            index = 1;
        }
    }

    void Update()
    {
        if (rb2 == null && rb3 == null) Step(Time.deltaTime);
    }

    void FixedUpdate()
    {
        if (rb2 != null || rb3 != null) Step(Time.fixedDeltaTime);
    }

    void Step(float dt)
    {
        if (points == null || points.Length == 0 || finished || IsPaused) return;

        if (waitTimer > 0f)
        {
            waitTimer -= dt;
            return;
        }

        Vector3 target = points[index];
        Vector3 current = rb2 != null ? (Vector3)rb2.position : (rb3 != null ? rb3.position : transform.position);
        if (rb2 != null) { target.z = transform.position.z; current.z = transform.position.z; }

        Vector3 next = Vector3.MoveTowards(current, target, speed * dt);
        Vector3 delta = next - current;

        if (rb2 != null) rb2.MovePosition(next);
        else if (rb3 != null) rb3.MovePosition(next);
        else transform.position = next;

        if (flipSprite2D && spriteRenderer != null && Mathf.Abs(delta.x) > 0.0001f)
            spriteRenderer.flipX = delta.x < 0f;

        if (faceDirection3D)
        {
            Vector3 flat = new Vector3(delta.x, 0f, delta.z);
            if (flat.sqrMagnitude > 0.000001f) transform.rotation = Quaternion.LookRotation(flat);
        }

        if ((next - target).sqrMagnitude < 0.0001f)
        {
            waitTimer = waitTime;
            Advance();
        }
    }

    void Advance()
    {
        int count = points.Length;
        switch (loopMode)
        {
            case LoopMode.Ciclo:
                index = (index + 1) % count;
                break;
            case LoopMode.IdaYVuelta:
                if (count < 2) return;
                if (index + direction >= count || index + direction < 0) direction = -direction;
                index += direction;
                break;
            case LoopMode.UnaVez:
                if (index < count - 1) index++;
                else finished = true;
                break;
        }
    }

    // ---------- Plataforma que carga al jugador (2D) ----------

    void OnCollisionEnter2D(Collision2D c)
    {
        if (!carryPlayer2D || !c.collider.CompareTag(playerTag)) return;
        if (c.transform.position.y > transform.position.y) c.transform.SetParent(transform);
    }

    void OnCollisionExit2D(Collision2D c)
    {
        if (!carryPlayer2D || !c.collider.CompareTag(playerTag)) return;
        if (c.transform.parent == transform) c.transform.SetParent(null);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        if (waypoints != null && waypoints.Length > 0)
        {
            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[i] == null) continue;
                Gizmos.DrawWireSphere(waypoints[i].position, 0.2f);
                int n = i + 1;
                if (n < waypoints.Length && waypoints[n] != null)
                    Gizmos.DrawLine(waypoints[i].position, waypoints[n].position);
            }
        }
        else if (!Application.isPlaying)
        {
            Gizmos.DrawLine(transform.position, transform.position + offset);
            Gizmos.DrawWireSphere(transform.position + offset, 0.2f);
        }
    }
}
