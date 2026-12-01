using UnityEngine;

/// <summary>
/// Zona (collider con IsTrigger) que cambia de escena cuando entra el jugador. Sirve para puertas, metas, portales.
/// Funciona en 2D y 3D.
/// </summary>
public class SceneTrigger : MonoBehaviour
{
    [Tooltip("Nombre de la escena. Vacío + loadNext = siguiente escena del Build")]
    public string sceneName = "";
    public bool loadNextInstead = false;
    public string requiredTag = "Player";

    [Header("Transición")]
    public bool useFade = true;
    public float fadeDuration = 0.5f;
    public float delay = 0f;

    void OnTriggerEnter(Collider other) => Try(other.gameObject);
    void OnTriggerEnter2D(Collider2D other) => Try(other.gameObject);

    void Try(GameObject other)
    {
        if (!string.IsNullOrEmpty(requiredTag) && !other.CompareTag(requiredTag)) return;

        if (loadNextInstead || string.IsNullOrEmpty(sceneName))
            SceneLoader.LoadNext(true, delay, useFade, fadeDuration);
        else
            SceneLoader.Load(sceneName, delay, useFade, fadeDuration);
    }
}
