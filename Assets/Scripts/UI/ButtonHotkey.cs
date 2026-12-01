using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Presiona una tecla para "clickear" un botón (ej. Enter = Jugar, R = Reintentar, M = Menú).
/// Ponlo en el mismo objeto del Button. Solo funciona si el botón está visible e interactuable.
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonHotkey : MonoBehaviour
{
    public Key key = Key.Enter;

    Button button;

    void Awake() => button = GetComponent<Button>();

    void Update()
    {
        if (button.IsActive() && button.interactable && InputHelper.KeyDown(key))
            button.onClick.Invoke();
    }
}
