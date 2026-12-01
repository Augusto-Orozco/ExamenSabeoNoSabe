using TMPro;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Temporizador / cronómetro con texto opcional y eventos.
/// - CuentaRegresiva: de 'duration' a 0 → onFinished (puede dar Game Over o Victoria directo).
/// - Cronometro: cuenta hacia arriba (duration = límite opcional, 0 = sin límite).
/// Puedes tener varios en la misma escena (uno para el nivel, otro para un power-up, etc.).
/// </summary>
public class Timer : MonoBehaviour
{
    public enum Mode { CuentaRegresiva, Cronometro }

    [Header("Configuración")]
    public Mode mode = Mode.CuentaRegresiva;
    [Tooltip("Segundos. En Cronometro: 0 = sin límite")]
    public float duration = 60f;
    public bool startAutomatically = true;
    public bool loop = false;
    [Tooltip("Sigue corriendo aunque el juego esté en pausa")]
    public bool ignorePause = false;

    [Header("Al terminar")]
    public bool gameOverOnFinish = false;
    public bool victoryOnFinish = false;

    [Header("UI (opcional)")]
    public TMP_Text display;
    public string prefix = "";
    public bool showDecimals = false;
    [Tooltip("Cambiar de color cuando queden menos de X segundos (0 = desactivado)")]
    public float warningTime = 10f;
    public Color warningColor = Color.red;

    [Header("Eventos")]
    public UnityEvent onStarted;
    public UnityEvent onFinished;
    [Tooltip("Cada segundo, manda el valor actual (entero)")]
    public UnityEvent<int> onSecond;

    public float Elapsed { get; private set; }
    public float Remaining => Mathf.Max(0f, duration - Elapsed);
    /// Lo que se muestra: restante en cuenta regresiva, transcurrido en cronómetro.
    public float Value => mode == Mode.CuentaRegresiva ? Remaining : Elapsed;
    public float Progress01 => duration > 0f ? Mathf.Clamp01(Elapsed / duration) : 0f;
    public bool IsRunning { get; private set; }
    public bool IsFinished { get; private set; }

    Color baseColor = Color.white;

    void Awake()
    {
        if (display != null) baseColor = display.color;
    }

    void Start()
    {
        if (startAutomatically) StartTimer();
        else UpdateDisplay();
    }

    void Update()
    {
        if (!IsRunning) return;

        int previousSecond = Mathf.FloorToInt(Value);
        Elapsed += ignorePause ? Time.unscaledDeltaTime : Time.deltaTime;
        int currentSecond = Mathf.FloorToInt(Value);
        if (currentSecond != previousSecond) onSecond.Invoke(currentSecond);

        if (duration > 0f && Elapsed >= duration) Finish();
        UpdateDisplay();
    }

    // ---------------- Públicos (sirven para UnityEvents) ----------------

    public void StartTimer()
    {
        Elapsed = 0f;
        IsRunning = true;
        IsFinished = false;
        onStarted.Invoke();
        UpdateDisplay();
    }

    public void Pause() => IsRunning = false;
    public void Resume() { if (!IsFinished) IsRunning = true; }
    public void Stop() { IsRunning = false; }

    public void ResetTimer()
    {
        Elapsed = 0f;
        IsFinished = false;
        UpdateDisplay();
    }

    /// Agrega tiempo (en cuenta regresiva da más tiempo; en cronómetro suma).
    public void AddTime(float seconds)
    {
        if (mode == Mode.CuentaRegresiva) Elapsed -= seconds;
        else Elapsed += seconds;
        Elapsed = Mathf.Max(0f, Elapsed);
        UpdateDisplay();
    }

    public void SetDuration(float seconds) => duration = seconds;

    // ---------------- Interno ----------------

    void Finish()
    {
        Elapsed = duration;
        IsRunning = false;
        IsFinished = true;
        UpdateDisplay();
        onFinished.Invoke();

        GameManager gm = GameManager.Instance;
        if (gm != null)
        {
            if (gameOverOnFinish) gm.GameOver();
            else if (victoryOnFinish) gm.Victory();
        }

        if (loop) StartTimer();
    }

    void UpdateDisplay()
    {
        if (display == null) return;
        float v = Value;
        if (mode == Mode.CuentaRegresiva && !showDecimals) v = Mathf.Ceil(v);
        display.text = prefix + Format(v, showDecimals);

        bool warning = mode == Mode.CuentaRegresiva && warningTime > 0f && Remaining <= warningTime && duration > 0f;
        display.color = warning ? warningColor : baseColor;
    }

    /// Convierte segundos a "m:ss" o "m:ss.cc".
    public static string Format(float seconds, bool decimals = false)
    {
        seconds = Mathf.Max(0f, seconds);
        int m = Mathf.FloorToInt(seconds / 60f);
        int s = Mathf.FloorToInt(seconds % 60f);
        if (!decimals) return $"{m}:{s:00}";
        int cs = Mathf.FloorToInt((seconds * 100f) % 100f);
        return $"{m}:{s:00}.{cs:00}";
    }
}
