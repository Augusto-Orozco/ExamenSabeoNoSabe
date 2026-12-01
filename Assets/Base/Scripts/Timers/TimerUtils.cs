using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Cooldown para habilidades, disparos, dash, etc.
///   Cooldown dash = new Cooldown(1f);
///   if (InputHelper.KeyDown(Key.LeftShift) && dash.TryUse()) { ...hacer dash... }
/// También se puede poner como campo público y editar 'duration' en el Inspector.
/// </summary>
[Serializable]
public class Cooldown
{
    public float duration = 1f;
    float readyAt;

    public Cooldown() { }
    public Cooldown(float duration) { this.duration = duration; }

    public bool Ready => Time.time >= readyAt;
    public float Remaining => Mathf.Max(0f, readyAt - Time.time);
    /// 0 = recién usado, 1 = listo (para barras de UI).
    public float Progress01 => duration > 0f ? 1f - Remaining / duration : 1f;

    public void Trigger() => readyAt = Time.time + duration;

    public bool TryUse()
    {
        if (!Ready) return false;
        Trigger();
        return true;
    }

    public void ResetCooldown() => readyAt = 0f;
}

/// <summary>
/// Atajos para ejecutar código con retraso o repetido, desde cualquier MonoBehaviour:
///   this.Delay(2f, () => Debug.Log("2 segundos después"));
///   this.Repeat(1f, () => Debug.Log("cada segundo"), 5);   // 5 veces (-1 = infinito)
/// </summary>
public static class TimerExtensions
{
    public static Coroutine Delay(this MonoBehaviour owner, float seconds, Action action, bool realtime = false)
    {
        return owner.StartCoroutine(DelayRoutine(seconds, action, realtime));
    }

    public static Coroutine Repeat(this MonoBehaviour owner, float interval, Action action, int times = -1, bool realtime = false)
    {
        return owner.StartCoroutine(RepeatRoutine(interval, action, times, realtime));
    }

    static IEnumerator DelayRoutine(float seconds, Action action, bool realtime)
    {
        if (realtime) yield return new WaitForSecondsRealtime(seconds);
        else yield return new WaitForSeconds(seconds);
        action?.Invoke();
    }

    static IEnumerator RepeatRoutine(float interval, Action action, int times, bool realtime)
    {
        int count = 0;
        while (times < 0 || count < times)
        {
            if (realtime) yield return new WaitForSecondsRealtime(interval);
            else yield return new WaitForSeconds(interval);
            action?.Invoke();
            count++;
        }
    }
}
