using UnityEngine;

/// <summary>
/// Randomiza el objeto al aparecer: posición, rotación, escala, color, sprite o qué hijo se activa.
/// Útil en prefabs que spawnean (enemigos, obstáculos, nubes, monedas) para que no se vean todos iguales.
/// </summary>
public class RandomizeOnStart : MonoBehaviour
{
    [Header("Posición (offset aleatorio)")]
    public bool randomPosition = false;
    public Vector3 positionRange = new Vector3(1f, 1f, 0f);

    [Header("Rotación")]
    public bool randomRotation = false;
    [Tooltip("Rango máximo en cada eje (2D: solo Z)")]
    public Vector3 rotationRange = new Vector3(0f, 0f, 360f);

    [Header("Escala")]
    public bool randomScale = false;
    public float minScale = 0.8f;
    public float maxScale = 1.2f;

    [Header("Color")]
    public bool randomColor = false;
    [Tooltip("Vacío = color aleatorio cualquiera")]
    public Color[] colors;

    [Header("Sprite (2D)")]
    [Tooltip("Elige uno al azar. Vacío = no cambia")]
    public Sprite[] sprites;

    [Header("Hijos")]
    [Tooltip("Activa solo uno de los hijos al azar (variantes del mismo prefab)")]
    public bool activateOneRandomChild = false;

    void Start()
    {
        if (randomPosition)
            transform.position += new Vector3(
                Random.Range(-positionRange.x, positionRange.x),
                Random.Range(-positionRange.y, positionRange.y),
                Random.Range(-positionRange.z, positionRange.z));

        if (randomRotation)
            transform.rotation *= Quaternion.Euler(
                Random.Range(0f, rotationRange.x),
                Random.Range(0f, rotationRange.y),
                Random.Range(0f, rotationRange.z));

        if (randomScale)
            transform.localScale *= Random.Range(minScale, maxScale);

        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();

        if (sprites != null && sprites.Length > 0 && sr != null)
            sr.sprite = RandomUtils.Pick(sprites);

        if (randomColor)
        {
            Color c = colors != null && colors.Length > 0 ? RandomUtils.Pick(colors) : RandomUtils.RandomColor();
            if (sr != null) sr.color = c;
            else
            {
                Renderer r = GetComponentInChildren<Renderer>();
                if (r != null) r.material.color = c;
            }
        }

        if (activateOneRandomChild && transform.childCount > 0)
        {
            int chosen = Random.Range(0, transform.childCount);
            for (int i = 0; i < transform.childCount; i++)
                transform.GetChild(i).gameObject.SetActive(i == chosen);
        }
    }
}
