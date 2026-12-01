using UnityEngine;

/// <summary>
/// Bala / proyectil 2D o 3D. Avanza en línea recta, hace daño a lo que tenga Health y se destruye.
/// Prefab mínimo 2D: Sprite + CircleCollider2D (Is Trigger) + este script. El Rigidbody se agrega solo.
/// Prefab mínimo 3D: Esfera + SphereCollider (Is Trigger) + este script.
/// Dirección: 2D = transform.right (eje rojo), 3D = transform.forward (eje azul).
/// </summary>
public class Projectile : MonoBehaviour
{
    public enum Direction { Auto, Derecha, Adelante, Arriba }

    public float speed = 12f;
    public float lifetime = 3f;
    public float damage = 1f;
    public Direction direction = Direction.Auto;

    [Tooltip("No le pega a objetos con este tag (el Shooter lo pone con el tag de quien disparó)")]
    public string ignoreTag = "";
    public bool destroyOnHit = true;
    [Tooltip("Ignorar otros triggers (checkpoints, zonas)")]
    public bool ignoreTriggers = true;

    [Header("Efectos (opcionales)")]
    public GameObject hitEffect;
    public AudioClip hitSound;

    Rigidbody2D rb2;
    Rigidbody rb3;
    bool hasHit;

    void Start()
    {
        rb2 = GetComponent<Rigidbody2D>();
        rb3 = GetComponent<Rigidbody>();
        bool is2D = rb2 != null || GetComponent<Collider2D>() != null;

        // Agregar Rigidbody si falta, para que funcionen los triggers
        if (is2D && rb2 == null) rb2 = gameObject.AddComponent<Rigidbody2D>();
        if (!is2D && rb3 == null && GetComponent<Collider>() != null) rb3 = gameObject.AddComponent<Rigidbody>();

        Vector3 dir = GetDirection(is2D);

        if (rb2 != null)
        {
            rb2.gravityScale = 0f;
            rb2.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb2.linearVelocity = dir * speed;
        }
        else if (rb3 != null)
        {
            rb3.useGravity = false;
            rb3.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb3.linearVelocity = dir * speed;
        }

        if (lifetime > 0f) Destroy(gameObject, lifetime);
    }

    void Update()
    {
        // Sin Rigidbody (sin collider): solo avanza
        if (rb2 == null && rb3 == null)
            transform.position += GetDirection(GetComponent<SpriteRenderer>() != null) * speed * Time.deltaTime;
    }

    Vector3 GetDirection(bool is2D)
    {
        switch (direction)
        {
            case Direction.Derecha: return transform.right;
            case Direction.Adelante: return transform.forward;
            case Direction.Arriba: return transform.up;
            default: return is2D ? transform.right : transform.forward;
        }
    }

    void OnTriggerEnter2D(Collider2D other) => Hit(other.gameObject, other.isTrigger);
    void OnCollisionEnter2D(Collision2D c) => Hit(c.collider.gameObject, false);
    void OnTriggerEnter(Collider other) => Hit(other.gameObject, other.isTrigger);
    void OnCollisionEnter(Collision c) => Hit(c.collider.gameObject, false);

    void Hit(GameObject other, bool otherIsTrigger)
    {
        if (hasHit) return;
        // Ignora triggers (checkpoints, zonas) excepto si tienen vida (enemigos con collider trigger)
        if (otherIsTrigger && ignoreTriggers && other.GetComponentInParent<Health>() == null) return;
        if (!string.IsNullOrEmpty(ignoreTag) && other.CompareTag(ignoreTag)) return;
        if (other.GetComponent<Projectile>() != null) return;

        Health health = other.GetComponentInParent<Health>();
        if (health != null) health.TakeDamage(damage);

        if (hitEffect != null) Instantiate(hitEffect, transform.position, Quaternion.identity);
        AudioManager.Play(hitSound);

        if (destroyOnHit)
        {
            hasHit = true;
            Destroy(gameObject);
        }
    }
}
