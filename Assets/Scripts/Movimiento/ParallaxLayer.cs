using UnityEngine;

/// <summary>
/// Fondo con parallax 2D. Dos modos:
/// - Siguiendo la cámara (plataformas): factor 0 = se queda fijo en el mundo, 1 = se mueve con la cámara (muy lejos).
/// - Auto-scroll (runner tipo Aviso a Dolores): se mueve solo a la izquierda y se repite.
/// Para que se repita sin huecos: pon 3 copias del sprite lado a lado como hijos de este objeto,
/// o usa un SpriteRenderer en Draw Mode "Tiled" con el ancho triple.
/// </summary>
public class ParallaxLayer : MonoBehaviour
{
    [Header("Siguiendo la cámara")]
    [Tooltip("Vacío = Main Camera")]
    public Transform cameraTransform;
    [Range(0f, 1f)] public float parallaxX = 0.5f;
    [Range(0f, 1f)] public float parallaxY = 0f;

    [Header("Auto-scroll (runner)")]
    [Tooltip("Unidades por segundo hacia la izquierda. 0 = desactivado")]
    public float autoScrollSpeed = 0f;

    [Header("Repetir infinito en X")]
    public bool loop = true;
    [Tooltip("Ancho de un tile. 0 = se calcula del SpriteRenderer")]
    public float tileWidth = 0f;

    Vector3 startPos;
    Vector3 camStart;
    float scrollOffset;

    void Start()
    {
        if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        startPos = transform.position;
        if (cameraTransform != null) camStart = cameraTransform.position;

        if (tileWidth <= 0f)
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr == null) sr = GetComponentInChildren<SpriteRenderer>();
            if (sr != null) tileWidth = sr.bounds.size.x;
        }
    }

    void LateUpdate()
    {
        if (autoScrollSpeed != 0f)
        {
            scrollOffset -= autoScrollSpeed * Time.deltaTime;
            if (loop && tileWidth > 0f && Mathf.Abs(scrollOffset) >= tileWidth)
                scrollOffset %= tileWidth;
            transform.position = new Vector3(startPos.x + scrollOffset, startPos.y, startPos.z);
            return;
        }

        if (cameraTransform == null) return;

        Vector3 camDelta = cameraTransform.position - camStart;
        float x = startPos.x + camDelta.x * parallaxX;
        float y = startPos.y + camDelta.y * parallaxY;

        if (loop && tileWidth > 0f)
        {
            // Lo que la cámara avanzó "relativo" a esta capa
            float relative = cameraTransform.position.x - x;
            if (relative > tileWidth) startPos.x += tileWidth;
            else if (relative < -tileWidth) startPos.x -= tileWidth;
            x = startPos.x + camDelta.x * parallaxX;
        }

        transform.position = new Vector3(x, y, startPos.z);
    }
}
