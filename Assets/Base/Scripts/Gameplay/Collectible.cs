using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Objeto recogible (monedas, gemas, corazones, vidas, llave, meta). Collider con IsTrigger. 2D y 3D.
/// Da puntos al GameManager, puede curar, dar vidas o ganar el nivel.
/// Si el GameManager tiene 'winWhenAllCollected', se gana al agarrar todos.
/// </summary>
public class Collectible : MonoBehaviour
{
    public string collectorTag = "Player";

    [Header("Recompensa")]
    public int points = 1;
    public float healAmount = 0f;
    public int extraLives = 0;
    [Tooltip("Agregar segundos a un Timer (power-up de tiempo)")]
    public float addTime = 0f;
    public Timer timerToAddTo;
    [Tooltip("Ganar al agarrarlo (meta, trofeo, llave final)")]
    public bool winOnCollect = false;

    [Header("Efectos (opcionales)")]
    public AudioClip collectSound;
    public GameObject collectEffect;

    public UnityEvent onCollected;

    /// Cuántos Collectible quedan activos en la escena.
    public static int ActiveCount { get; private set; }

    bool collected;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => ActiveCount = 0;

    void OnEnable() => ActiveCount++;
    void OnDisable() => ActiveCount--;

    void OnTriggerEnter(Collider other) => TryCollect(other.gameObject);
    void OnTriggerEnter2D(Collider2D other) => TryCollect(other.gameObject);

    void TryCollect(GameObject other)
    {
        if (collected) return;
        if (!string.IsNullOrEmpty(collectorTag) && !other.CompareTag(collectorTag)) return;
        collected = true;

        GameManager gm = GameManager.Instance;
        if (gm != null)
        {
            if (points != 0) gm.AddScore(points);
            if (extraLives > 0) gm.AddLives(extraLives);
        }

        if (healAmount > 0f)
        {
            Health h = other.GetComponentInParent<Health>();
            if (h != null) h.Heal(healAmount);
        }

        if (addTime > 0f && timerToAddTo != null) timerToAddTo.AddTime(addTime);

        AudioManager.Play(collectSound);
        if (collectEffect != null) Instantiate(collectEffect, transform.position, Quaternion.identity);
        onCollected.Invoke();

        gameObject.SetActive(false); // baja ActiveCount

        if (gm != null)
        {
            if (winOnCollect) gm.Victory();
            else gm.NotifyCollected(ActiveCount);
        }

        Destroy(gameObject);
    }
}
