using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Mensaje que aparece unos segundos y se desvanece ("¡Checkpoint!", "+1 vida", "¡Oleada 2!").
/// Ponlo en un TextMeshPro de la UI. Desde cualquier lado: TemporaryMessage.Show("Hola");
/// (versión generalizada de AvisoTemporal de Licuadominó)
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class TemporaryMessage : MonoBehaviour
{
    public static TemporaryMessage Instance { get; private set; }

    public float visibleSeconds = 2f;
    public float fadeSeconds = 0.5f;

    TMP_Text text;
    Color defaultColor;
    Coroutine routine;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Instance = null;

    void Awake()
    {
        Instance = this;
        text = GetComponent<TMP_Text>();
        defaultColor = text.color;
        text.text = "";
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    /// Para UnityEvents (un parámetro string).
    public void ShowMessage(string message) => Display(message, defaultColor, visibleSeconds);

    public void Display(string message, Color color, float seconds)
    {
        if (routine != null) StopCoroutine(routine);
        text.text = message;
        text.color = color;
        text.alpha = 1f;
        routine = StartCoroutine(FadeRoutine(seconds));
    }

    public static void Show(string message)
    {
        if (Instance != null) Instance.Display(message, Instance.defaultColor, Instance.visibleSeconds);
        else Debug.Log("[Mensaje] " + message);
    }

    public static void Show(string message, Color color, float seconds = 2f)
    {
        if (Instance != null) Instance.Display(message, color, seconds);
        else Debug.Log("[Mensaje] " + message);
    }

    IEnumerator FadeRoutine(float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
        for (float t = 0f; t < fadeSeconds; t += Time.unscaledDeltaTime)
        {
            text.alpha = 1f - t / fadeSeconds;
            yield return null;
        }
        text.text = "";
        routine = null;
    }
}
