using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>
/// Checkpoint (collider con IsTrigger). Al tocarlo el jugador, guarda ese punto para reaparecer.
/// Lo usan Health (al morir) y KillZone (al caer al vacío).
/// </summary>
public class Checkpoint : MonoBehaviour
{
    public string playerTag = "Player";
    [Tooltip("Dónde reaparece. Vacío = la posición de este objeto")]
    public Transform respawnPoint;
    [Tooltip("Objeto que se activa al tomar el checkpoint (bandera, luz...)")]
    public GameObject activatedVisual;
    public AudioClip activateSound;
    public UnityEvent onActivated;

    bool activated;

    static bool hasCheckpoint;
    static Vector3 savedPosition;
    static string savedScene;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => hasCheckpoint = false;

    public static bool HasCheckpoint => hasCheckpoint && savedScene == SceneManager.GetActiveScene().name;
    public static Vector3 Position => savedPosition;

    public static void Set(Vector3 position)
    {
        hasCheckpoint = true;
        savedPosition = position;
        savedScene = SceneManager.GetActiveScene().name;
    }

    public static void Clear() => hasCheckpoint = false;

    /// Mueve un objeto al checkpoint (o a 'fallback' si no hay). Maneja CharacterController y Rigidbodies.
    public static void MoveToRespawn(GameObject go, Vector3 fallback)
    {
        Vector3 target = HasCheckpoint ? savedPosition : fallback;

        CharacterController cc = go.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        go.transform.position = target;

        if (cc != null) cc.enabled = true;

        Rigidbody2D rb2 = go.GetComponent<Rigidbody2D>();
        if (rb2 != null)
        {
            rb2.linearVelocity = Vector2.zero;
            rb2.position = target;
        }

        Rigidbody rb = go.GetComponent<Rigidbody>();
        if (rb != null)
        {
            if (!rb.isKinematic) rb.linearVelocity = Vector3.zero;
            rb.position = target;
        }
    }

    void OnTriggerEnter(Collider other) => Activate(other.gameObject);
    void OnTriggerEnter2D(Collider2D other) => Activate(other.gameObject);

    void Activate(GameObject other)
    {
        if (!other.CompareTag(playerTag)) return;
        Set(respawnPoint != null ? respawnPoint.position : transform.position);

        if (activated) return;
        activated = true;
        if (activatedVisual != null) activatedVisual.SetActive(true);
        AudioManager.Play(activateSound);
        onActivated.Invoke();
    }
}
