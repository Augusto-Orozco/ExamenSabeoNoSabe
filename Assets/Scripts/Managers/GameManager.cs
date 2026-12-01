using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Game Manager genérico (singleton): puntos, vidas, récord, pausa, Game Over, Victoria y paneles de UI.
/// Uno por escena de juego. Accede desde cualquier lado con GameManager.Instance.
///   GameManager.Instance.AddScore(10);
///   GameManager.Instance.LoseLife();
///   GameManager.Instance.Victory();
/// Todos los paneles y textos son opcionales: asigna solo los que uses.
/// Pausa con Esc / P.
/// </summary>
public class GameManager : MonoBehaviour
{
    public enum GameState { Jugando, Pausa, GameOver, Victoria }

    public static GameManager Instance { get; private set; }

    [Header("Partida")]
    public int startingLives = 3;
    [Tooltip("Ganar al llegar a estos puntos. 0 = desactivado")]
    public int scoreToWin = 0;
    [Tooltip("Ganar cuando se recojan todos los Collectible de la escena")]
    public bool winWhenAllCollected = false;
    [Tooltip("Congelar el juego (timeScale 0) en Game Over / Victoria")]
    public bool freezeOnEnd = true;
    public bool pauseWithKey = true;
    [Tooltip("Ocultar/bloquear el cursor mientras se juega (FPS / 3ra persona)")]
    public bool lockCursorWhilePlaying = false;

    [Header("Escenas y guardado")]
    public string menuSceneName = "Menu";
    [Tooltip("Escena a la que va NextLevel(). Vacío = la siguiente del Build")]
    public string nextLevelSceneName = "";
    public string bestScoreKey = "BestScore";

    [Header("Paneles (opcionales)")]
    public GameObject hudPanel;
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject victoryPanel;

    [Header("Textos (opcionales)")]
    public TMP_Text scoreText;
    public string scoreFormat = "Puntos: {0}";
    public TMP_Text livesText;
    public string livesFormat = "Vidas: {0}";
    public TMP_Text bestScoreText;
    public string bestScoreFormat = "Récord: {0}";
    [Tooltip("Textos de puntaje final (ej. uno en Game Over y otro en Victoria)")]
    public TMP_Text[] finalScoreTexts;
    public string finalScoreFormat = "Puntaje final: {0}";

    [Header("Sonidos (opcionales)")]
    public AudioClip gameOverSound;
    public AudioClip victorySound;

    [Header("Eventos")]
    public UnityEvent onGameStart;
    public UnityEvent onPause;
    public UnityEvent onResume;
    public UnityEvent onGameOver;
    public UnityEvent onVictory;
    public UnityEvent<int> onScoreChanged;
    public UnityEvent<int> onLivesChanged;

    /// Para suscribirse desde código: GameManager.Instance.StateChanged += MiMetodo;
    public event Action<GameState> StateChanged;

    public GameState State { get; private set; } = GameState.Jugando;
    public int Score { get; private set; }
    public int Lives { get; private set; }
    public int BestScore { get; private set; }
    public bool IsPlaying => State == GameState.Jugando;
    public bool IsOver => State == GameState.GameOver || State == GameState.Victoria;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Instance = null;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[GameManager] Hay más de un GameManager en la escena. Se destruye el extra.", this);
            Destroy(gameObject);
            return;
        }
        Instance = this;
        BestScore = PlayerPrefs.GetInt(bestScoreKey, 0);
        Lives = startingLives;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        Time.timeScale = 1f;
        SetState(GameState.Jugando);
        RefreshUI();
        onGameStart.Invoke();
    }

    void Update()
    {
        if (pauseWithKey && InputHelper.PauseDown()) TogglePause();
    }

    // ---------------- Puntos y vidas ----------------

    public void AddScore(int amount)
    {
        if (IsOver) return;
        Score = Mathf.Max(0, Score + amount);
        onScoreChanged.Invoke(Score);
        RefreshUI();
        if (scoreToWin > 0 && Score >= scoreToWin) Victory();
    }

    public void SetScore(int value)
    {
        Score = Mathf.Max(0, value);
        onScoreChanged.Invoke(Score);
        RefreshUI();
    }

    public void AddLife() => AddLives(1);

    public void AddLives(int amount)
    {
        Lives += amount;
        onLivesChanged.Invoke(Lives);
        RefreshUI();
    }

    public void LoseLife()
    {
        if (IsOver) return;
        Lives = Mathf.Max(0, Lives - 1);
        onLivesChanged.Invoke(Lives);
        RefreshUI();
        if (Lives <= 0) GameOver();
    }

    /// Lo llaman los Collectible al ser recogidos.
    public void NotifyCollected(int remaining)
    {
        if (winWhenAllCollected && remaining <= 0) Victory();
    }

    // ---------------- Estados ----------------

    public void Pause()
    {
        if (State != GameState.Jugando) return;
        Time.timeScale = 0f;
        SetState(GameState.Pausa);
        onPause.Invoke();
    }

    public void Resume()
    {
        if (State != GameState.Pausa) return;
        Time.timeScale = 1f;
        SetState(GameState.Jugando);
        onResume.Invoke();
    }

    public void TogglePause()
    {
        if (State == GameState.Jugando) Pause();
        else if (State == GameState.Pausa) Resume();
    }

    public void GameOver()
    {
        if (IsOver) return;
        SaveBestScore();
        if (freezeOnEnd) Time.timeScale = 0f;
        SetState(GameState.GameOver);
        AudioManager.Play(gameOverSound);
        onGameOver.Invoke();
    }

    public void Victory()
    {
        if (IsOver) return;
        SaveBestScore();
        if (freezeOnEnd) Time.timeScale = 0f;
        SetState(GameState.Victoria);
        AudioManager.Play(victorySound);
        onVictory.Invoke();
    }

    // ---------------- Escenas (para botones) ----------------

    public void Restart()
    {
        Checkpoint.Clear();
        SceneLoader.Reload();
    }

    public void NextLevel()
    {
        Checkpoint.Clear();
        if (string.IsNullOrEmpty(nextLevelSceneName)) SceneLoader.LoadNext();
        else SceneLoader.Load(nextLevelSceneName);
    }

    public void GoToMenu()
    {
        Checkpoint.Clear();
        SceneLoader.Load(menuSceneName);
    }

    public void QuitGame() => SceneLoader.Quit();

    public void ResetBestScore()
    {
        BestScore = 0;
        PlayerPrefs.DeleteKey(bestScoreKey);
        RefreshUI();
    }

    // ---------------- Interno ----------------

    void SetState(GameState newState)
    {
        State = newState;

        Show(hudPanel, newState == GameState.Jugando || newState == GameState.Pausa);
        Show(pausePanel, newState == GameState.Pausa);
        Show(gameOverPanel, newState == GameState.GameOver);
        Show(victoryPanel, newState == GameState.Victoria);

        if (lockCursorWhilePlaying)
        {
            bool lockIt = newState == GameState.Jugando;
            Cursor.lockState = lockIt ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !lockIt;
        }

        RefreshUI();
        StateChanged?.Invoke(newState);
    }

    void SaveBestScore()
    {
        if (Score <= BestScore) return;
        BestScore = Score;
        PlayerPrefs.SetInt(bestScoreKey, BestScore);
        PlayerPrefs.Save();
    }

    void RefreshUI()
    {
        if (scoreText != null) scoreText.text = string.Format(scoreFormat, Score);
        if (livesText != null) livesText.text = string.Format(livesFormat, Lives);
        if (bestScoreText != null) bestScoreText.text = string.Format(bestScoreFormat, BestScore);
        if (finalScoreTexts != null)
            foreach (TMP_Text t in finalScoreTexts)
                if (t != null) t.text = string.Format(finalScoreFormat, Score);
    }

    static void Show(GameObject go, bool visible)
    {
        if (go != null && go.activeSelf != visible) go.SetActive(visible);
    }
}
