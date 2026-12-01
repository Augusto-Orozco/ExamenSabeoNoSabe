using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Cambios de escena con fade opcional.
/// - Como componente: ponlo en un objeto y llama sus métodos desde el OnClick de un botón.
/// - Desde código: SceneLoader.Load("Nivel2"); SceneLoader.Reload(); SceneLoader.LoadNext(); SceneLoader.Quit();
/// IMPORTANTE: las escenas deben estar en File > Build Profiles > Scene List.
/// </summary>
public class SceneLoader : MonoBehaviour
{
    [Header("Configuración")]
    public bool useFade = true;
    public float fadeDuration = 0.5f;
    [Tooltip("Espera antes de cambiar (segundos reales)")]
    public float delay = 0f;
    [Tooltip("Si es la última escena, LoadNextScene regresa a la primera")]
    public bool wrapAround = true;

    [Header("Opcional: cargar sola al iniciar (splash / intro)")]
    [Tooltip("Vacío = no hace nada")]
    public string autoLoadScene = "";
    public float autoLoadAfter = 3f;

    static bool isLoading;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => isLoading = false;

    void Start()
    {
        if (!string.IsNullOrEmpty(autoLoadScene)) Load(autoLoadScene, autoLoadAfter, useFade, fadeDuration);
    }

    // ---------------- Para botones (OnClick) ----------------

    public void LoadScene(string sceneName) => Load(sceneName, delay, useFade, fadeDuration);
    public void LoadSceneByIndex(int index) => LoadIndex(index, delay, useFade, fadeDuration);
    public void LoadNextScene() => LoadNext(wrapAround, delay, useFade, fadeDuration);
    public void LoadPreviousScene() => LoadIndex(Mathf.Max(0, CurrentIndex - 1), delay, useFade, fadeDuration);
    public void ReloadScene() => Reload(delay, useFade, fadeDuration);
    public void QuitGame() => Quit();

    // ---------------- Estáticos ----------------

    public static int CurrentIndex => SceneManager.GetActiveScene().buildIndex;
    public static string CurrentName => SceneManager.GetActiveScene().name;
    public static bool IsLoading => isLoading;

    public static void Load(string sceneName, float delay = 0f, bool fade = true, float fadeDuration = 0.5f)
    {
        if (string.IsNullOrEmpty(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"[SceneLoader] La escena '{sceneName}' no existe o no está en File > Build Profiles > Scene List.");
            return;
        }
        Begin(() => SceneManager.LoadScene(sceneName), delay, fade, fadeDuration);
    }

    public static void LoadIndex(int index, float delay = 0f, bool fade = true, float fadeDuration = 0.5f)
    {
        if (index < 0 || index >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError($"[SceneLoader] No hay escena con índice {index}. Revisa File > Build Profiles > Scene List.");
            return;
        }
        Begin(() => SceneManager.LoadScene(index), delay, fade, fadeDuration);
    }

    public static void LoadNext(bool wrap = true, float delay = 0f, bool fade = true, float fadeDuration = 0.5f)
    {
        int next = CurrentIndex + 1;
        if (next >= SceneManager.sceneCountInBuildSettings)
        {
            if (!wrap) { Debug.LogWarning("[SceneLoader] Ya es la última escena."); return; }
            next = 0;
        }
        LoadIndex(next, delay, fade, fadeDuration);
    }

    public static void Reload(float delay = 0f, bool fade = true, float fadeDuration = 0.5f)
    {
        int index = CurrentIndex;
        if (index >= 0) LoadIndex(index, delay, fade, fadeDuration);
        else Load(CurrentName, delay, fade, fadeDuration);
    }

    public static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---------------- Interno ----------------

    static void Begin(Action load, float delay, bool fade, float fadeDuration)
    {
        if (isLoading) return;
        isLoading = true;
        // El ScreenFader persiste entre escenas, por eso la corrutina corre ahí.
        ScreenFader.Instance.StartCoroutine(Routine(load, delay, fade, fadeDuration));
    }

    static IEnumerator Routine(Action load, float delay, bool fade, float fadeDuration)
    {
        if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
        if (fade) yield return ScreenFader.Instance.FadeTo(1f, fadeDuration);

        Time.timeScale = 1f;
        load();
        yield return null;
        isLoading = false;

        if (fade) yield return ScreenFader.Instance.FadeTo(0f, fadeDuration);
    }
}
