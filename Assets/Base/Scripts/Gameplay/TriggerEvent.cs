using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Zona comodín: cuando el jugador entra/sale del trigger, dispara UnityEvents.
/// Úsalo para TODO lo que no tenga script propio: abrir puertas, activar spawners, cambiar música,
/// iniciar un Timer, mostrar un mensaje, activar trampas, ganar, etc. 2D y 3D.
/// </summary>
public class TriggerEvent : MonoBehaviour
{
    [Tooltip("Vacío = cualquier objeto")]
    public string requiredTag = "Player";
    public bool triggerOnce = false;
    public bool destroyAfterTrigger = false;
    public AudioClip enterSound;

    public UnityEvent onEnter;
    public UnityEvent onExit;

    bool triggered;

    void OnTriggerEnter(Collider other) => Enter(other.gameObject);
    void OnTriggerExit(Collider other) => Exit(other.gameObject);
    void OnTriggerEnter2D(Collider2D other) => Enter(other.gameObject);
    void OnTriggerExit2D(Collider2D other) => Exit(other.gameObject);

    bool Matches(GameObject go) => string.IsNullOrEmpty(requiredTag) || go.CompareTag(requiredTag);

    void Enter(GameObject go)
    {
        if (!Matches(go) || (triggerOnce && triggered)) return;
        triggered = true;
        AudioManager.Play(enterSound);
        onEnter.Invoke();
        if (destroyAfterTrigger) Destroy(gameObject);
    }

    void Exit(GameObject go)
    {
        if (!Matches(go)) return;
        onExit.Invoke();
    }
}
