using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Dispara un UnityEvent cada X segundos aleatorios (con probabilidad opcional).
/// Ej: sonidos de ambiente, un enemigo que salta de vez en cuando, luces que parpadean, cambiar de dirección.
/// También: TriggerWithChance() desde otro evento (ej. 30 % de soltar un item al morir).
/// </summary>
public class RandomEvent : MonoBehaviour
{
    [Header("Repetición automática")]
    public bool runAutomatically = true;
    public float minInterval = 2f;
    public float maxInterval = 5f;

    [Header("Probabilidad")]
    [Tooltip("0..1. Probabilidad de que ocurra cada vez")]
    [Range(0f, 1f)] public float chance = 1f;

    public UnityEvent onTrigger;

    void OnEnable()
    {
        if (runAutomatically) StartCoroutine(Loop());
    }

    IEnumerator Loop()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minInterval, maxInterval));
            TriggerWithChance();
        }
    }

    public void TriggerWithChance()
    {
        if (RandomUtils.Chance(chance)) onTrigger.Invoke();
    }
}
