using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Hace daño a lo que toque y tenga Health (enemigos, picos, trampas, ataques). 2D y 3D, trigger o colisión.
/// Por defecto solo daña al jugador (targetTag = "Player"). Para que el jugador dañe enemigos, pon "Enemy"
/// (crea el tag en Tags & Layers) o déjalo vacío para dañar a cualquiera con Health.
/// </summary>
public class DamageDealer : MonoBehaviour
{
    public float damage = 1f;
    [Tooltip("Solo daña objetos con este tag. Vacío = cualquiera con Health")]
    public string targetTag = "Player";
    public bool destroyOnHit = false;

    [Header("Daño continuo (lava, fuego)")]
    public bool continuous = false;
    public float damageInterval = 0.5f;

    [Header("Empuje")]
    public float knockbackForce = 0f;

    [Header("Pisar para matar (estilo Mario, 2D)")]
    [Tooltip("Si el jugador cae encima, el que muere es este objeto")]
    public bool killableByStomp = false;
    public float stompBounce = 10f;

    public UnityEvent onHit;

    float nextDamageTime;

    // 3D
    void OnTriggerEnter(Collider other) => TryHit(other.gameObject, false);
    void OnTriggerStay(Collider other) => TryHit(other.gameObject, true);
    void OnCollisionEnter(Collision c) => TryHit(c.collider.gameObject, false);
    void OnCollisionStay(Collision c) => TryHit(c.collider.gameObject, true);

    // 2D
    void OnTriggerEnter2D(Collider2D other) => TryHit(other.gameObject, false);
    void OnTriggerStay2D(Collider2D other) => TryHit(other.gameObject, true);
    void OnCollisionEnter2D(Collision2D c) => TryHit(c.collider.gameObject, false);
    void OnCollisionStay2D(Collision2D c) => TryHit(c.collider.gameObject, true);

    void TryHit(GameObject other, bool isStay)
    {
        if (!enabled) return;
        if (isStay && !continuous) return;
        if (isStay && Time.time < nextDamageTime) return;
        if (!string.IsNullOrEmpty(targetTag) && !other.CompareTag(targetTag)) return;

        Health health = other.GetComponentInParent<Health>();
        if (health == null || health.gameObject == gameObject) return;

        // Pisotón: el jugador viene cayendo desde arriba
        if (killableByStomp && !isStay)
        {
            Rigidbody2D prb = other.GetComponentInParent<Rigidbody2D>();
            if (prb != null && prb.linearVelocity.y < 0f && other.transform.position.y > transform.position.y + 0.2f)
            {
                prb.linearVelocity = new Vector2(prb.linearVelocity.x, stompBounce);
                Health mine = GetComponent<Health>();
                if (mine != null) mine.Kill();
                else Destroy(gameObject);
                return;
            }
        }

        health.TakeDamage(damage);
        nextDamageTime = Time.time + damageInterval;
        onHit.Invoke();

        if (knockbackForce > 0f) ApplyKnockback(health);
        if (destroyOnHit) Destroy(gameObject);
    }

    void ApplyKnockback(Health target)
    {
        Vector3 dir = (target.transform.position - transform.position).normalized;

        PlayerMovement2D pm2 = target.GetComponent<PlayerMovement2D>();
        if (pm2 != null)
        {
            Vector2 k = new Vector2(Mathf.Sign(dir.x == 0f ? 1f : dir.x), 0.6f).normalized * knockbackForce;
            pm2.Knockback(k);
            return;
        }

        Rigidbody2D rb2 = target.GetComponent<Rigidbody2D>();
        if (rb2 != null)
        {
            rb2.AddForce((Vector2)dir * knockbackForce, ForceMode2D.Impulse);
            return;
        }

        Rigidbody rb = target.GetComponent<Rigidbody>();
        if (rb != null && !rb.isKinematic) rb.AddForce(dir * knockbackForce, ForceMode.Impulse);
    }
}
