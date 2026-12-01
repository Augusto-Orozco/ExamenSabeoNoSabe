using UnityEngine;

/// <summary>
/// Destruye el objeto después de un tiempo, al salir de pantalla o al caer debajo de cierta altura.
/// Ideal para balas, efectos, obstáculos spawneados.
/// </summary>
public class AutoDestroy : MonoBehaviour
{
    [Tooltip("Segundos de vida. 0 = no destruir por tiempo")]
    public float lifetime = 5f;

    [Tooltip("Destruir cuando ya no lo ve ninguna cámara (necesita un Renderer)")]
    public bool destroyWhenOffscreen = false;

    [Tooltip("Destruir si cae debajo de minY")]
    public bool destroyBelowY = false;
    public float minY = -20f;

    void Start()
    {
        if (lifetime > 0f) Destroy(gameObject, lifetime);
    }

    void Update()
    {
        if (destroyBelowY && transform.position.y < minY) Destroy(gameObject);
    }

    void OnBecameInvisible()
    {
        if (destroyWhenOffscreen) Destroy(gameObject);
    }
}
