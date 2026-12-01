using UnityEngine;

/// <summary>
/// Movimientos decorativos sin física. Puedes activar varios a la vez:
/// - Rotar constantemente (monedas, hélices, aspas).
/// - Flotar de arriba a abajo (items, power-ups).
/// - Moverse en línea recta (nubes, obstáculos de runner, balas simples).
/// - Pulsar de tamaño (botones, items importantes).
/// </summary>
public class SimpleMotion : MonoBehaviour
{
    [Header("Rotar")]
    public bool rotate = false;
    [Tooltip("Grados por segundo en cada eje (2D: usa Z)")]
    public Vector3 rotationSpeed = new Vector3(0f, 0f, 90f);

    [Header("Flotar")]
    public bool bob = false;
    public float bobHeight = 0.25f;
    public float bobSpeed = 2f;

    [Header("Moverse en línea recta")]
    public bool move = false;
    [Tooltip("Unidades por segundo (ej. -5,0,0 = hacia la izquierda)")]
    public Vector3 velocity = new Vector3(-5f, 0f, 0f);
    public Space space = Space.World;

    [Header("Pulsar tamaño")]
    public bool pulse = false;
    public float pulseAmount = 0.1f;
    public float pulseSpeed = 3f;

    [Tooltip("Seguir moviéndose aunque el juego esté en pausa")]
    public bool ignorePause = false;

    Vector3 baseScale;
    float bobOffset;
    float time;

    void Start()
    {
        baseScale = transform.localScale;
        time = Random.value * 10f; // desfase para que no se muevan todos igual
    }

    void Update()
    {
        float dt = ignorePause ? Time.unscaledDeltaTime : Time.deltaTime;
        time += dt;

        if (rotate) transform.Rotate(rotationSpeed * dt, Space.Self);

        if (move) transform.Translate(velocity * dt, space);

        if (bob)
        {
            float newOffset = Mathf.Sin(time * bobSpeed) * bobHeight;
            transform.position += Vector3.up * (newOffset - bobOffset);
            bobOffset = newOffset;
        }

        if (pulse)
            transform.localScale = baseScale * (1f + Mathf.Sin(time * pulseSpeed) * pulseAmount);
    }
}
