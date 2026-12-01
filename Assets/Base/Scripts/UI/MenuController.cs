using UnityEngine;

/// <summary>
/// Menú con paneles (Principal, Instrucciones, Créditos, Opciones...). Solo uno visible a la vez.
/// Botones → OnClick → MenuController.ShowPanel(int) o ShowPanel(GameObject). Esc regresa al panel inicial.
/// Para cambiar de escena desde un botón usa UIActions.LoadScene o SceneLoader.LoadScene.
/// </summary>
public class MenuController : MonoBehaviour
{
    [Tooltip("Todos los paneles del menú, en orden")]
    public GameObject[] panels;
    public int startPanel = 0;
    public bool backWithEscape = true;
    [Tooltip("Sonido al cambiar de panel (opcional)")]
    public AudioClip clickSound;

    public int CurrentPanel { get; private set; } = -1;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        ShowPanel(startPanel);
    }

    void Update()
    {
        if (backWithEscape && CurrentPanel != startPanel && InputHelper.CancelDown()) Back();
    }

    public void ShowPanel(int index)
    {
        if (panels == null) return;
        for (int i = 0; i < panels.Length; i++)
            if (panels[i] != null) panels[i].SetActive(i == index);
        CurrentPanel = index;
        if (Time.frameCount > 1) AudioManager.Play(clickSound);
    }

    public void ShowPanel(GameObject panel)
    {
        int index = System.Array.IndexOf(panels, panel);
        if (index >= 0) ShowPanel(index);
        else if (panel != null) panel.SetActive(true);
    }

    public void Back() => ShowPanel(startPanel);

    public void HideAll()
    {
        if (panels == null) return;
        foreach (GameObject p in panels)
            if (p != null) p.SetActive(false);
        CurrentPanel = -1;
    }
}
