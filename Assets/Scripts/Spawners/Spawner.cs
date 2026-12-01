using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Spawner genérico 2D/3D: enemigos, obstáculos, monedas, meteoritos, lo que sea.
/// - Varios prefabs con pesos opcionales.
/// - Dónde: en este objeto, en puntos, en una caja, en un círculo o desde el borde de la pantalla (2D).
/// - Cuándo: intervalo aleatorio, dificultad que sube (intervalMultiplier), máximo vivos y total.
/// Control desde otros scripts/eventos: StartSpawning(), StopSpawning(), SpawnOne().
/// </summary>
public class Spawner : MonoBehaviour
{
    public enum SpawnArea { EsteObjeto, PuntosDeSpawn, Caja, Circulo, BordeDePantalla2D }

    [Header("Qué spawnear")]
    public GameObject[] prefabs;
    [Tooltip("Probabilidad relativa de cada prefab (mismo orden). Vacío = todos igual")]
    public float[] weights;

    [Header("Dónde")]
    public SpawnArea area = SpawnArea.EsteObjeto;
    public Transform[] spawnPoints;
    [Tooltip("Tamaño de la caja (ej. 10,0,0 = una línea horizontal arriba de la pantalla)")]
    public Vector3 boxSize = new Vector3(10f, 0f, 0f);
    public float radius = 5f;
    [Tooltip("Círculo en el piso (XZ) para 3D en vez de XY")]
    public bool circleOnGround3D = false;
    [Tooltip("Rotación Z aleatoria (2D)")]
    public bool randomRotationZ = false;
    [Tooltip("Rotación Y aleatoria (3D)")]
    public bool randomRotationY = false;

    [Header("Cuándo")]
    public bool spawnOnStart = true;
    public float startDelay = 0f;
    public float minInterval = 1f;
    public float maxInterval = 2f;
    [Tooltip("Multiplica el intervalo tras cada spawn (0.95 = cada vez más rápido, 1 = igual)")]
    public float intervalMultiplier = 1f;
    [Tooltip("Intervalo mínimo cuando sube la dificultad")]
    public float minIntervalLimit = 0.2f;
    [Tooltip("Cuántos salen en cada spawn")]
    public int amountPerSpawn = 1;

    [Header("Límites")]
    [Tooltip("Máximo de objetos vivos al mismo tiempo. 0 = sin límite")]
    public int maxAlive = 0;
    [Tooltip("Total a spawnear. 0 = infinito")]
    public int totalToSpawn = 0;

    [Header("Extras")]
    public bool parentToSpawner = false;
    [Tooltip("Destruir cada objeto después de X segundos. 0 = no")]
    public float lifetime = 0f;
    [Tooltip("No spawnear mientras el GameManager no esté en Jugando")]
    public bool onlyWhilePlaying = true;

    [Header("Eventos")]
    public UnityEvent<GameObject> onSpawn;
    [Tooltip("Ya salió el total (totalToSpawn)")]
    public UnityEvent onFinishedSpawning;
    [Tooltip("Ya salió el total y todos fueron destruidos (fin de oleada)")]
    public UnityEvent onAllDefeated;

    public int SpawnedCount { get; private set; }
    public bool IsSpawning { get; private set; }
    public int AliveCount { get { alive.RemoveAll(o => o == null); return alive.Count; } }

    readonly List<GameObject> alive = new List<GameObject>();
    Coroutine routine;
    float intervalFactor = 1f;

    void Start()
    {
        if (spawnOnStart) StartSpawning();
    }

    // ---------------- Públicos ----------------

    public void StartSpawning()
    {
        StopSpawning();
        SpawnedCount = 0;
        intervalFactor = 1f;
        routine = StartCoroutine(Loop());
    }

    public void StopSpawning()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        IsSpawning = false;
    }

    /// Destruye todo lo que este spawner creó.
    public void ClearAll()
    {
        foreach (GameObject go in alive)
            if (go != null) Destroy(go);
        alive.Clear();
    }

    public GameObject SpawnOne()
    {
        GameObject prefab = PickPrefab();
        if (prefab == null)
        {
            Debug.LogWarning($"[Spawner] '{name}' no tiene prefabs asignados.", this);
            return null;
        }

        Vector3 pos = GetSpawnPosition(out Quaternion rot, prefab);
        if (randomRotationZ) rot *= RandomUtils.RotationZ();
        if (randomRotationY) rot *= RandomUtils.RotationY();

        GameObject go = Instantiate(prefab, pos, rot, parentToSpawner ? transform : null);
        if (lifetime > 0f) Destroy(go, lifetime);

        alive.Add(go);
        SpawnedCount++;
        onSpawn.Invoke(go);
        return go;
    }

    // ---------------- Interno ----------------

    IEnumerator Loop()
    {
        IsSpawning = true;
        if (startDelay > 0f) yield return new WaitForSeconds(startDelay);

        while (totalToSpawn <= 0 || SpawnedCount < totalToSpawn)
        {
            bool canSpawn = !onlyWhilePlaying || GameManager.Instance == null || GameManager.Instance.IsPlaying;

            if (canSpawn)
            {
                for (int i = 0; i < Mathf.Max(1, amountPerSpawn); i++)
                {
                    if (totalToSpawn > 0 && SpawnedCount >= totalToSpawn) break;
                    if (maxAlive > 0 && AliveCount >= maxAlive) break;
                    SpawnOne();
                }
            }

            float wait = Random.Range(minInterval, maxInterval) * intervalFactor;
            if (intervalMultiplier != 1f)
            {
                intervalFactor *= intervalMultiplier;
                wait = Mathf.Max(minIntervalLimit, wait);
            }
            yield return new WaitForSeconds(Mathf.Max(0.01f, wait));
        }

        IsSpawning = false;
        onFinishedSpawning.Invoke();

        while (AliveCount > 0) yield return new WaitForSeconds(0.25f);
        routine = null;
        onAllDefeated.Invoke();
    }

    GameObject PickPrefab()
    {
        if (prefabs == null || prefabs.Length == 0) return null;
        if (weights != null && weights.Length == prefabs.Length) return RandomUtils.PickWeighted(prefabs, weights);
        return RandomUtils.Pick(prefabs);
    }

    Vector3 GetSpawnPosition(out Quaternion rotation, GameObject prefab)
    {
        rotation = prefab.transform.rotation;
        Vector3 p = transform.position;

        switch (area)
        {
            case SpawnArea.PuntosDeSpawn:
                Transform point = spawnPoints != null && spawnPoints.Length > 0 ? RandomUtils.Pick(spawnPoints) : null;
                if (point != null)
                {
                    rotation = point.rotation;
                    return point.position;
                }
                return p;

            case SpawnArea.Caja:
                return RandomUtils.PointInBox(p, boxSize);

            case SpawnArea.Circulo:
                Vector2 c = Random.insideUnitCircle * radius;
                return circleOnGround3D ? p + new Vector3(c.x, 0f, c.y) : p + (Vector3)c;

            case SpawnArea.BordeDePantalla2D:
                return ScreenEdgePoint();

            default:
                return p;
        }
    }

    Vector3 ScreenEdgePoint()
    {
        Camera cam = Camera.main;
        if (cam == null) return transform.position;

        const float m = 0.08f; // un poco fuera de la pantalla
        Vector2 vp;
        switch (Random.Range(0, 4))
        {
            case 0: vp = new Vector2(Random.value, 1f + m); break;   // arriba
            case 1: vp = new Vector2(Random.value, -m); break;       // abajo
            case 2: vp = new Vector2(-m, Random.value); break;       // izquierda
            default: vp = new Vector2(1f + m, Random.value); break;  // derecha
        }
        float dist = Mathf.Abs(cam.transform.position.z - transform.position.z);
        Vector3 w = cam.ViewportToWorldPoint(new Vector3(vp.x, vp.y, dist));
        w.z = transform.position.z;
        return w;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f);
        switch (area)
        {
            case SpawnArea.Caja:
                Gizmos.DrawWireCube(transform.position, boxSize);
                break;
            case SpawnArea.Circulo:
                if (circleOnGround3D) Gizmos.DrawWireSphere(transform.position, radius);
                else
                {
                    const int seg = 32;
                    for (int i = 0; i < seg; i++)
                    {
                        float a1 = i * Mathf.PI * 2f / seg, a2 = (i + 1) * Mathf.PI * 2f / seg;
                        Gizmos.DrawLine(transform.position + new Vector3(Mathf.Cos(a1), Mathf.Sin(a1)) * radius,
                                        transform.position + new Vector3(Mathf.Cos(a2), Mathf.Sin(a2)) * radius);
                    }
                }
                break;
            case SpawnArea.PuntosDeSpawn:
                if (spawnPoints != null)
                    foreach (Transform t in spawnPoints)
                        if (t != null) Gizmos.DrawWireSphere(t.position, 0.3f);
                break;
            default:
                Gizmos.DrawWireSphere(transform.position, 0.3f);
                break;
        }
    }
}
