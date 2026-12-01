using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>
/// Entrada centralizada con el Input System nuevo (teclado, mouse y control).
/// Úsalo desde cualquier script: InputHelper.Horizontal(), InputHelper.JumpDown(), InputHelper.KeyDown(Key.R)...
/// </summary>
public static class InputHelper
{
    static Keyboard K => Keyboard.current;
    static Mouse M => Mouse.current;
    static Gamepad G => Gamepad.current;

    // ---------------- Ejes ----------------

    /// WASD / flechas / stick izquierdo. Magnitud máxima 1.
    public static Vector2 Move()
    {
        Vector2 v = Vector2.zero;
        if (K != null)
        {
            if (K.aKey.isPressed || K.leftArrowKey.isPressed) v.x -= 1f;
            if (K.dKey.isPressed || K.rightArrowKey.isPressed) v.x += 1f;
            if (K.sKey.isPressed || K.downArrowKey.isPressed) v.y -= 1f;
            if (K.wKey.isPressed || K.upArrowKey.isPressed) v.y += 1f;
        }
        if (G != null)
        {
            Vector2 stick = G.leftStick.ReadValue();
            if (stick.sqrMagnitude > v.sqrMagnitude) v = stick;
        }
        return Vector2.ClampMagnitude(v, 1f);
    }

    public static float Horizontal() => Move().x;
    public static float Vertical() => Move().y;

    /// Movimiento del mouse (o stick derecho) para mirar / mover cámara.
    public static Vector2 LookDelta(float gamepadMultiplier = 10f)
    {
        Vector2 d = M != null ? M.delta.ReadValue() : Vector2.zero;
        if (G != null) d += G.rightStick.ReadValue() * gamepadMultiplier;
        return d;
    }

    /// Rueda del mouse: positivo = arriba.
    public static float Scroll() => M != null ? M.scroll.ReadValue().y : 0f;

    // ---------------- Botones ----------------

    public static bool JumpDown() => Pressed(K?.spaceKey) || Pressed(G?.buttonSouth);
    public static bool JumpHeld() => Held(K?.spaceKey) || Held(G?.buttonSouth);
    public static bool JumpUp() => Released(K?.spaceKey) || Released(G?.buttonSouth);

    /// W / flecha arriba (útil para saltar en plataformas).
    public static bool UpDown() => Pressed(K?.wKey) || Pressed(K?.upArrowKey);
    public static bool UpHeld() => Held(K?.wKey) || Held(K?.upArrowKey);
    public static bool UpUp() => Released(K?.wKey) || Released(K?.upArrowKey);

    public static bool SprintHeld() => Held(K?.leftShiftKey) || Held(G?.leftStickButton);

    /// Click izquierdo / J / gatillo derecho.
    public static bool FireDown() => Pressed(M?.leftButton) || Pressed(K?.jKey) || Pressed(G?.rightTrigger);
    public static bool FireHeld() => Held(M?.leftButton) || Held(K?.jKey) || Held(G?.rightTrigger);

    /// Click derecho / K / gatillo izquierdo.
    public static bool AltFireDown() => Pressed(M?.rightButton) || Pressed(K?.kKey) || Pressed(G?.leftTrigger);
    public static bool AltFireHeld() => Held(M?.rightButton) || Held(K?.kKey) || Held(G?.leftTrigger);

    /// E / botón oeste (X en Xbox).
    public static bool InteractDown() => Pressed(K?.eKey) || Pressed(G?.buttonWest);

    /// Esc / P / Start.
    public static bool PauseDown() => Pressed(K?.escapeKey) || Pressed(K?.pKey) || Pressed(G?.startButton);

    /// Enter / A del control.
    public static bool ConfirmDown() => Pressed(K?.enterKey) || Pressed(K?.numpadEnterKey) || Pressed(G?.buttonSouth);

    /// Esc / B del control.
    public static bool CancelDown() => Pressed(K?.escapeKey) || Pressed(G?.buttonEast);

    // ---------------- Teclas específicas ----------------

    public static bool KeyDown(Key key) => K != null && key != Key.None && K[key].wasPressedThisFrame;
    public static bool KeyHeld(Key key) => K != null && key != Key.None && K[key].isPressed;
    public static bool KeyUp(Key key) => K != null && key != Key.None && K[key].wasReleasedThisFrame;

    public static bool AnyKeyDown() =>
        (K != null && K.anyKey.wasPressedThisFrame) ||
        (M != null && (M.leftButton.wasPressedThisFrame || M.rightButton.wasPressedThisFrame));

    // ---------------- Mouse ----------------

    public static Vector2 MouseScreenPosition() => M != null ? M.position.ReadValue() : Vector2.zero;

    /// Posición del mouse en el mundo (2D, z = 0).
    public static Vector3 MouseWorldPosition2D(Camera cam = null)
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return Vector3.zero;
        Vector3 p = MouseScreenPosition();
        p.z = Mathf.Abs(cam.transform.position.z);
        Vector3 w = cam.ScreenToWorldPoint(p);
        w.z = 0f;
        return w;
    }

    /// Rayo desde la cámara hacia el mouse (3D).
    public static Ray MouseRay(Camera cam = null)
    {
        if (cam == null) cam = Camera.main;
        return cam != null ? cam.ScreenPointToRay(MouseScreenPosition()) : new Ray(Vector3.zero, Vector3.forward);
    }

    // ---------------- Internos ----------------

    static bool Pressed(ButtonControl b) => b != null && b.wasPressedThisFrame;
    static bool Held(ButtonControl b) => b != null && b.isPressed;
    static bool Released(ButtonControl b) => b != null && b.wasReleasedThisFrame;
}
