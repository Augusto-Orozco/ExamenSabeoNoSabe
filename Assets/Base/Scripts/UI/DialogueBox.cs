using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Caja de diálogo con efecto máquina de escribir. Avanza con Enter / Espacio / click / E.
/// Setup: Panel con un TMP_Text (y opcional otro TMP_Text para el nombre). Escribe las líneas en el Inspector.
/// Iniciar: llama StartDialogue() desde un Interactable o TriggerEvent, o activa 'playOnStart'.
/// Formato opcional por línea "Nombre: texto" → pone el nombre en speakerText.
/// </summary>
public class DialogueBox : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Panel que se muestra/oculta")]
    public GameObject panel;
    public TMP_Text bodyText;
    public TMP_Text speakerText;

    [Header("Contenido")]
    [TextArea(2, 4)] public string[] lines;

    [Header("Opciones")]
    public float charactersPerSecond = 40f;
    public bool playOnStart = false;
    [Tooltip("Pausar el juego mientras dura el diálogo")]
    public bool pauseGame = false;
    public AudioClip typeSound;

    [Header("Eventos")]
    public UnityEvent onDialogueStart;
    public UnityEvent onDialogueEnd;

    public bool IsOpen { get; private set; }
    public bool IsTyping { get; private set; }

    /// Hay algún diálogo abierto (Interactable lo usa para no reabrir/reiniciar con la misma tecla).
    public static bool AnyOpen => openCount > 0;
    /// Frame en que se cerró el último diálogo.
    public static int LastClosedFrame { get; private set; } = -1;
    static int openCount;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { openCount = 0; LastClosedFrame = -1; }

    int index;
    Coroutine typing;
    float previousTimeScale = 1f;
    int openedFrame;

    void Start()
    {
        if (panel != null) panel.SetActive(false);
        if (playOnStart) StartDialogue();
    }

    void Update()
    {
        if (!IsOpen || Time.frameCount == openedFrame) return;

        bool advance = InputHelper.ConfirmDown() || InputHelper.JumpDown() || InputHelper.FireDown() || InputHelper.InteractDown();
        if (!advance) return;

        if (IsTyping) CompleteLine();
        else NextLine();
    }

    public void StartDialogue()
    {
        if (lines == null || lines.Length == 0) return;
        if (!IsOpen) openCount++;
        IsOpen = true;
        openedFrame = Time.frameCount;
        index = 0;
        if (panel != null) panel.SetActive(true);
        if (pauseGame)
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
        }
        onDialogueStart.Invoke();
        ShowLine();
    }

    /// Iniciar con otras líneas desde código.
    public void StartDialogue(string[] newLines)
    {
        lines = newLines;
        StartDialogue();
    }

    public void NextLine()
    {
        index++;
        if (index >= lines.Length) EndDialogue();
        else ShowLine();
    }

    public void EndDialogue()
    {
        if (typing != null) StopCoroutine(typing);
        IsTyping = false;
        if (IsOpen) openCount--;
        IsOpen = false;
        LastClosedFrame = Time.frameCount;
        if (panel != null) panel.SetActive(false);
        if (pauseGame) Time.timeScale = previousTimeScale;
        onDialogueEnd.Invoke();
    }

    void ShowLine()
    {
        string line = lines[index];
        string speaker = "";

        int colon = line.IndexOf(':');
        if (speakerText != null && colon > 0 && colon < 25)
        {
            speaker = line.Substring(0, colon).Trim();
            line = line.Substring(colon + 1).Trim();
        }
        if (speakerText != null) speakerText.text = speaker;

        if (typing != null) StopCoroutine(typing);
        typing = StartCoroutine(TypeRoutine(line));
    }

    IEnumerator TypeRoutine(string line)
    {
        IsTyping = true;
        bodyText.text = line;
        bodyText.maxVisibleCharacters = 0;
        bodyText.ForceMeshUpdate();
        int total = bodyText.textInfo.characterCount;

        float shown = 0f;
        while (shown < total)
        {
            int before = (int)shown;
            shown += charactersPerSecond * Time.unscaledDeltaTime;
            bodyText.maxVisibleCharacters = (int)shown;
            if (typeSound != null && (int)shown != before && (int)shown % 2 == 0) AudioManager.Play(typeSound);
            yield return null;
        }

        CompleteLine();
    }

    void OnDisable()
    {
        if (IsOpen) EndDialogue();
    }

    void CompleteLine()
    {
        if (typing != null) StopCoroutine(typing);
        typing = null;
        bodyText.maxVisibleCharacters = 99999;
        IsTyping = false;
    }
}
