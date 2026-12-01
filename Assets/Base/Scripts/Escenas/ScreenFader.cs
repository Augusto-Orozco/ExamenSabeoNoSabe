using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Fade a negro para transiciones. Se crea solo la primera vez que se usa (no hay que ponerlo en la escena).
/// Uso manual: ScreenFader.Instance.FadeOut(); ScreenFader.Instance.FadeIn();
/// </summary>
public class ScreenFader : MonoBehaviour
{
    static ScreenFader instance;

    CanvasGroup group;
    Image image;

    public bool IsFading { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => instance = null;

    public static ScreenFader Instance
    {
        get
        {
            if (instance == null) Create();
            return instance;
        }
    }

    static void Create()
    {
        GameObject go = new GameObject("[ScreenFader]");
        DontDestroyOnLoad(go);

        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;

        instance = go.AddComponent<ScreenFader>();
        instance.group = go.AddComponent<CanvasGroup>();
        instance.group.alpha = 0f;
        instance.group.blocksRaycasts = false;
        instance.group.interactable = false;

        GameObject imgGo = new GameObject("Fondo", typeof(RectTransform), typeof(Image));
        imgGo.transform.SetParent(go.transform, false);
        RectTransform rt = (RectTransform)imgGo.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        instance.image = imgGo.GetComponent<Image>();
        instance.image.color = Color.black;
    }

    public Color FadeColor
    {
        get => image.color;
        set => image.color = new Color(value.r, value.g, value.b, 1f);
    }

    public void FadeOut(float duration = 0.5f) => StartCoroutine(FadeTo(1f, duration));
    public void FadeIn(float duration = 0.5f) => StartCoroutine(FadeTo(0f, duration));

    /// Corrutina: yield return ScreenFader.Instance.FadeTo(1f, 0.5f);
    public IEnumerator FadeTo(float targetAlpha, float duration)
    {
        IsFading = true;
        group.blocksRaycasts = true;
        float start = group.alpha;

        if (duration > 0f)
        {
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                group.alpha = Mathf.Lerp(start, targetAlpha, t / duration);
                yield return null;
            }
        }

        group.alpha = targetAlpha;
        group.blocksRaycasts = targetAlpha > 0.01f;
        IsFading = false;
    }
}
