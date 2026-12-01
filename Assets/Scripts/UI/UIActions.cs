using UnityEngine;

/// <summary>
/// Navaja suiza para botones. Ponlo en el Canvas y desde el OnClick de cualquier botón elige:
/// cargar escena, reiniciar, salir, pausar, mostrar/ocultar paneles, sonidos, volumen, pantalla completa, abrir link.
/// </summary>
public class UIActions : MonoBehaviour
{
    // ---------------- Escenas ----------------
    public void LoadScene(string sceneName) => SceneLoader.Load(sceneName);
    public void LoadSceneByIndex(int index) => SceneLoader.LoadIndex(index);
    public void LoadNextScene() => SceneLoader.LoadNext();
    public void ReloadScene() => SceneLoader.Reload();
    public void QuitGame() => SceneLoader.Quit();

    // ---------------- Juego (usa el GameManager si existe) ----------------
    public void PauseGame()
    {
        if (GameManager.Instance != null) GameManager.Instance.Pause();
        else Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        if (GameManager.Instance != null) GameManager.Instance.Resume();
        else Time.timeScale = 1f;
    }

    public void TogglePause()
    {
        if (GameManager.Instance != null) GameManager.Instance.TogglePause();
        else Time.timeScale = Time.timeScale > 0f ? 0f : 1f;
    }

    public void RestartGame()
    {
        if (GameManager.Instance != null) GameManager.Instance.Restart();
        else SceneLoader.Reload();
    }

    public void GoToMenu(string menuScene) => SceneLoader.Load(menuScene);

    // ---------------- Paneles ----------------
    public void ShowPanel(GameObject panel) { if (panel != null) panel.SetActive(true); }
    public void HidePanel(GameObject panel) { if (panel != null) panel.SetActive(false); }
    public void TogglePanel(GameObject panel) { if (panel != null) panel.SetActive(!panel.activeSelf); }

    // ---------------- Audio ----------------
    public void PlaySound(AudioClip clip) => AudioManager.Play(clip);

    public void SetMusicVolume(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(value);
    }

    public void SetSfxVolume(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetSfxVolume(value);
    }

    public void ToggleMute() => AudioListener.volume = AudioListener.volume > 0f ? 0f : 1f;

    // ---------------- Otros ----------------
    public void ToggleFullscreen() => Screen.fullScreen = !Screen.fullScreen;
    public void OpenURL(string url) => Application.OpenURL(url);
    public void Log(string message) => Debug.Log(message);
    public void ShowMessage(string message) => TemporaryMessage.Show(message);
}
