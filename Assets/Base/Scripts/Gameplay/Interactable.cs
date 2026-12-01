using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// "Presiona E para interactuar": puertas, NPCs, cofres, palancas, letreros. 2D y 3D, no necesita collider.
/// Conecta lo que pasa en onInteract desde el Inspector (abrir puerta, mostrar diálogo, cargar escena...).
/// </summary>
public class Interactable : MonoBehaviour
{
    public string playerTag = "Player";
    public float interactDistance = 2f;
    [Tooltip("Texto/ícono 'Presiona E' que aparece cuando estás cerca (opcional)")]
    public GameObject prompt;
    public bool oneTimeOnly = false;
    public AudioClip interactSound;

    public UnityEvent onInteract;
    public UnityEvent onEnterRange;
    public UnityEvent onExitRange;

    public bool InRange { get; private set; }

    Transform player;
    bool used;

    void Start()
    {
        if (prompt != null) prompt.SetActive(false);
    }

    void Update()
    {
        if (used) return;

        if (player == null)
        {
            GameObject go = GameObject.FindGameObjectWithTag(playerTag);
            if (go == null) return;
            player = go.transform;
        }

        bool nowInRange = Vector3.Distance(transform.position, player.position) <= interactDistance;
        if (nowInRange != InRange)
        {
            InRange = nowInRange;
            if (prompt != null) prompt.SetActive(nowInRange);
            if (nowInRange) onEnterRange.Invoke();
            else onExitRange.Invoke();
        }

        if (InRange && Time.timeScale > 0f && InputHelper.InteractDown()
            && !DialogueBox.AnyOpen && Time.frameCount != DialogueBox.LastClosedFrame)
            Interact();
    }

    public void Interact()
    {
        if (used) return;
        AudioManager.Play(interactSound);
        onInteract.Invoke();

        if (oneTimeOnly)
        {
            used = true;
            if (prompt != null) prompt.SetActive(false);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, interactDistance);
    }
}
