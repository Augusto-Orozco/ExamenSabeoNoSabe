using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Funciones para randomizar. Todas estáticas:
///   if (RandomUtils.Chance(0.3f)) ...               // 30 %
///   GameObject e = RandomUtils.Pick(enemigos);
///   GameObject r = RandomUtils.PickWeighted(items, pesos);
///   RandomUtils.Shuffle(cartas);
///   Vector3 p = RandomUtils.PointInBox(centro, tamaño);
/// </summary>
public static class RandomUtils
{
    // ---------------- Probabilidad y números ----------------

    /// probability entre 0 y 1 (0.25 = 25 %).
    public static bool Chance(float probability) => Random.value < probability;

    /// percent entre 0 y 100.
    public static bool ChancePercent(float percent) => Random.value * 100f < percent;

    /// Entero incluyendo el máximo (Random.Range normal excluye el máximo con ints).
    public static int RangeInclusive(int min, int max) => Random.Range(min, max + 1);

    /// -1 o 1.
    public static int Sign() => Random.value < 0.5f ? -1 : 1;

    /// Simula un dado: Dice(6) → 1..6
    public static int Dice(int sides = 6) => Random.Range(1, sides + 1);

    // ---------------- Listas / arreglos ----------------

    public static T Pick<T>(IList<T> list)
    {
        if (list == null || list.Count == 0) return default;
        return list[Random.Range(0, list.Count)];
    }

    /// Elige con probabilidades relativas (pesos 1,1,3 → el tercero sale 60 % de las veces).
    public static T PickWeighted<T>(IList<T> items, IList<float> weights)
    {
        if (items == null || items.Count == 0) return default;
        if (weights == null || weights.Count != items.Count) return Pick(items);
        return items[WeightedIndex(weights)];
    }

    public static int WeightedIndex(IList<float> weights)
    {
        float total = 0f;
        for (int i = 0; i < weights.Count; i++) total += Mathf.Max(0f, weights[i]);
        if (total <= 0f) return Random.Range(0, weights.Count);

        float r = Random.value * total;
        for (int i = 0; i < weights.Count; i++)
        {
            r -= Mathf.Max(0f, weights[i]);
            if (r < 0f) return i;
        }
        return weights.Count - 1;
    }

    /// Revuelve la lista en su lugar (Fisher-Yates).
    public static void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    /// Elige 'count' elementos sin repetir.
    public static List<T> PickUnique<T>(IList<T> list, int count)
    {
        List<T> copy = new List<T>(list);
        Shuffle(copy);
        if (count < copy.Count) copy.RemoveRange(count, copy.Count - count);
        return copy;
    }

    /// Índice aleatorio distinto al anterior (para no repetir lo mismo dos veces seguidas).
    public static int IndexExcept(int count, int previous)
    {
        if (count <= 1) return 0;
        int i = Random.Range(0, count - 1);
        return i >= previous ? i + 1 : i;
    }

    // ---------------- Posiciones ----------------

    public static Vector3 PointInBox(Vector3 center, Vector3 size)
    {
        return center + new Vector3(
            Random.Range(-size.x / 2f, size.x / 2f),
            Random.Range(-size.y / 2f, size.y / 2f),
            Random.Range(-size.z / 2f, size.z / 2f));
    }

    public static Vector3 PointInBounds(Bounds b) => PointInBox(b.center, b.size);

    public static Vector2 PointInCircle(Vector2 center, float radius) => center + Random.insideUnitCircle * radius;

    public static Vector2 PointOnCircleEdge(Vector2 center, float radius) => center + Direction2D() * radius;

    public static Vector3 PointInSphere(Vector3 center, float radius) => center + Random.insideUnitSphere * radius;

    /// Punto en el piso (plano XZ) alrededor de un centro, para 3D.
    public static Vector3 PointOnGround(Vector3 center, float radius)
    {
        Vector2 c = Random.insideUnitCircle * radius;
        return new Vector3(center.x + c.x, center.y, center.z + c.y);
    }

    /// Punto aleatorio dentro de lo que ve la cámara (2D). margin en unidades del mundo.
    public static Vector3 PointOnScreen2D(Camera cam = null, float margin = 0.5f)
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return Vector3.zero;
        float dist = Mathf.Abs(cam.transform.position.z);
        Vector3 min = cam.ViewportToWorldPoint(new Vector3(0f, 0f, dist));
        Vector3 max = cam.ViewportToWorldPoint(new Vector3(1f, 1f, dist));
        return new Vector3(Random.Range(min.x + margin, max.x - margin), Random.Range(min.y + margin, max.y - margin), 0f);
    }

    // ---------------- Direcciones, rotaciones, colores ----------------

    public static Vector2 Direction2D()
    {
        float a = Random.Range(0f, Mathf.PI * 2f);
        return new Vector2(Mathf.Cos(a), Mathf.Sin(a));
    }

    public static Vector3 Direction3D() => Random.onUnitSphere;

    public static Quaternion RotationZ() => Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
    public static Quaternion RotationY() => Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

    /// Color vivo aleatorio.
    public static Color RandomColor(float alpha = 1f) => Random.ColorHSV(0f, 1f, 0.6f, 1f, 0.8f, 1f, alpha, alpha);
}
