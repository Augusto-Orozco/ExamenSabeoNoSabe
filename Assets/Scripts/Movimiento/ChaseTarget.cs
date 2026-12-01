using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Persigue a un objetivo (por defecto el objeto con tag Player) cuando está cerca. Enemigos simples 2D/3D.
/// Si tiene un Patrol, lo pausa mientras persigue y lo reanuda al perder al jugador.
/// </summary>
public class ChaseTarget : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform target;
    public string targetTag = "Player";

    [Header("Persecución")]
    public float speed = 3f;
    [Tooltip("Distancia para empezar a perseguir. 0 = siempre persigue")]
    public float detectionRange = 8f;
    [Tooltip("Distancia para dejar de perseguir. 0 = nunca deja de perseguir")]
    public float loseRange = 12f;
    [Tooltip("Se detiene a esta distancia")]
    public float stopDistance = 0.8f;

    [Header("Modo")]
    public bool is2D = true;
    [Tooltip("Solo moverse en X (enemigos de plataformas con gravedad)")]
    public bool horizontalOnly = false;
    public bool flipSprite = true;
    public SpriteRenderer spriteRenderer;
    [Tooltip("3D: girar hacia el objetivo")]
    public bool faceTarget3D = true;

    [Header("Eventos")]
    public UnityEvent onStartChase;
    public UnityEvent onLoseTarget;

    public bool IsChasing { get; private set; }

    Rigidbody2D rb2;
    Patrol patrol;

    void Awake()
    {
        rb2 = GetComponent<Rigidbody2D>();
        patrol = GetComponent<Patrol>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        if (target == null)
        {
            GameObject go = string.IsNullOrEmpty(targetTag) ? null : GameObject.FindGameObjectWithTag(targetTag);
            if (go == null) return;
            target = go.transform;
        }

        float dist = is2D
            ? Vector2.Distance(transform.position, target.position)
            : Vector3.Distance(transform.position, target.position);

        if (!IsChasing && (detectionRange <= 0f || dist <= detectionRange)) SetChasing(true);
        else if (IsChasing && loseRange > 0f && dist > loseRange) SetChasing(false);

        if (!IsChasing) return;

        Vector3 goal = target.position;
        if (horizontalOnly) goal.y = transform.position.y;
        if (is2D) goal.z = transform.position.z;
        else if (!horizontalOnly) goal.y = transform.position.y; // en 3D camina sobre el piso

        Vector3 dir = goal - transform.position;
        bool tooClose = dist <= stopDistance;

        if (rb2 != null && rb2.bodyType == RigidbodyType2D.Dynamic)
        {
            Vector2 v = tooClose ? Vector2.zero : (Vector2)dir.normalized * speed;
            rb2.linearVelocity = horizontalOnly ? new Vector2(v.x, rb2.linearVelocity.y) : v;
        }
        else if (!tooClose)
        {
            transform.position = Vector3.MoveTowards(transform.position, goal, speed * Time.deltaTime);
        }

        if (is2D && flipSprite && spriteRenderer != null && Mathf.Abs(dir.x) > 0.01f)
            spriteRenderer.flipX = dir.x < 0f;

        if (!is2D && faceTarget3D)
        {
            Vector3 flat = new Vector3(dir.x, 0f, dir.z);
            if (flat.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(flat);
        }
    }

    void SetChasing(bool value)
    {
        IsChasing = value;
        if (patrol != null) patrol.IsPaused = value;
        if (!value && rb2 != null && rb2.bodyType == RigidbodyType2D.Dynamic)
            rb2.linearVelocity = new Vector2(0f, rb2.linearVelocity.y);
        (value ? onStartChase : onLoseTarget).Invoke();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, loseRange);
    }
}
