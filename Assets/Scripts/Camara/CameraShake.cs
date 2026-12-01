using UnityEngine;

/// <summary>
/// Sacudir la cámara (golpes, explosiones). Ponlo en la Main Camera junto con CameraFollow o ThirdPersonCamera.
/// Desde código: CameraShake.ShakeCamera(0.2f, 0.3f);
/// Desde un UnityEvent: llama Shake() (usa los valores por defecto).
/// </summary>
[DefaultExecutionOrder(10000)] // corre después de los scripts que mueven la cámara
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    public float defaultDuration = 0.2f;
    public float defaultMagnitude = 0.2f;

    float timeLeft;
    float duration;
    float magnitude;
    Vector3 lastOffset;
    Vector3 appliedPosition;
    bool applied;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Instance = null;

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Shake() => Shake(defaultDuration, defaultMagnitude);

    public void Shake(float shakeDuration, float shakeMagnitude)
    {
        duration = Mathf.Max(0.01f, shakeDuration);
        timeLeft = duration;
        magnitude = shakeMagnitude;
    }

    public static void ShakeCamera(float shakeDuration = 0.2f, float shakeMagnitude = 0.2f)
    {
        if (Instance != null) Instance.Shake(shakeDuration, shakeMagnitude);
    }

    void LateUpdate()
    {
        // Si nadie movió la cámara desde el último frame, quitamos el offset anterior.
        if (applied && transform.position == appliedPosition) transform.position -= lastOffset;
        applied = false;
        lastOffset = Vector3.zero;

        if (timeLeft <= 0f) return;

        timeLeft -= Time.unscaledDeltaTime;
        float strength = magnitude * Mathf.Clamp01(timeLeft / duration);
        Vector2 r = Random.insideUnitCircle * strength;
        lastOffset = transform.right * r.x + transform.up * r.y;

        transform.position += lastOffset;
        appliedPosition = transform.position;
        applied = true;
    }
}
