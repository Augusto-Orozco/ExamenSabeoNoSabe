using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Vida para jugador, enemigos u objetos destructibles (2D y 3D).
/// - Invulnerabilidad con parpadeo después de un golpe.
/// - Enemigo: se destruye al morir y puede dar puntos.
/// - Jugador (isPlayer): al morir pierde vida y reaparece en el último Checkpoint, o Game Over, o recarga escena.
/// - Barra opcional (Slider o Image tipo Filled) y texto.
///   GetComponent<Health>().TakeDamage(1);
/// </summary>
public class Health : MonoBehaviour
{
    public enum PlayerDeathAction { PerderVidaYReaparecer, GameOver, RecargarEscena, Nada }

    [Header("Vida")]
    public float maxHealth = 3f;
    [Tooltip("Segundos sin recibir daño después de un golpe")]
    public float invulnerabilityTime = 0.5f;
    public bool blinkWhenHit = true;

    [Header("Enemigo / objeto")]
    public bool destroyOnDeath = true;
    public float destroyDelay = 0f;
    [Tooltip("Puntos que da al morir")]
    public int scoreOnDeath = 0;
    public GameObject deathEffect;

    [Header("Jugador")]
    public bool isPlayer = false;
    public PlayerDeathAction playerDeathAction = PlayerDeathAction.PerderVidaYReaparecer;
    [Tooltip("Sacudir la cámara al recibir daño (necesita CameraShake en la cámara)")]
    public bool shakeCameraOnHit = false;

    [Header("Sonidos (opcionales)")]
    public AudioClip hurtSound;
    public AudioClip deathSound;

    [Header("UI (opcional)")]
    public Slider healthSlider;
    [Tooltip("Image con Image Type = Filled")]
    public Image healthFill;
    public TMP_Text healthText;

    [Header("Eventos")]
    public UnityEvent onDamaged;
    public UnityEvent onHealed;
    public UnityEvent onDeath;
    public UnityEvent onRespawn;
    [Tooltip("Manda la vida de 0 a 1")]
    public UnityEvent<float> onHealthChanged;

    public float Current { get; private set; }
    public bool IsDead { get; private set; }
    public bool IsInvulnerable { get; private set; }
    public float Normalized => maxHealth > 0f ? Current / maxHealth : 0f;

    Vector3 startPosition;
    Renderer[] renderers;

    void Awake()
    {
        Current = maxHealth;
        startPosition = transform.position;
        renderers = GetComponentsInChildren<Renderer>();
    }

    void Start() => RefreshUI();

    // ---------------- Públicos ----------------

    public void TakeDamage(float amount)
    {
        if (IsDead || IsInvulnerable || amount <= 0f) return;

        Current = Mathf.Max(0f, Current - amount);
        onDamaged.Invoke();
        AudioManager.Play(hurtSound);
        if (shakeCameraOnHit) CameraShake.ShakeCamera();
        Changed();

        if (Current <= 0f)
        {
            Die();
            return;
        }
        if (invulnerabilityTime > 0f) StartCoroutine(InvulnerabilityRoutine());
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;
        Current = Mathf.Min(maxHealth, Current + amount);
        onHealed.Invoke();
        Changed();
    }

    public void Kill()
    {
        if (IsDead) return;
        Current = 0f;
        Changed();
        Die();
    }

    public void ResetHealth()
    {
        IsDead = false;
        Current = maxHealth;
        Changed();
    }

    /// Regresa al último Checkpoint (o a donde empezó) con la vida llena.
    public void Respawn()
    {
        StopAllCoroutines();
        SetRenderers(true);
        IsInvulnerable = false;
        ResetHealth();
        Checkpoint.MoveToRespawn(gameObject, startPosition);
        onRespawn.Invoke();
        if (invulnerabilityTime > 0f) StartCoroutine(InvulnerabilityRoutine());
    }

    // ---------------- Interno ----------------

    void Die()
    {
        IsDead = true;
        StopAllCoroutines();
        SetRenderers(true);
        onDeath.Invoke();
        AudioManager.Play(deathSound);
        if (deathEffect != null) Instantiate(deathEffect, transform.position, Quaternion.identity);

        GameManager gm = GameManager.Instance;
        if (scoreOnDeath != 0 && gm != null) gm.AddScore(scoreOnDeath);

        if (isPlayer)
        {
            switch (playerDeathAction)
            {
                case PlayerDeathAction.PerderVidaYReaparecer:
                    if (gm != null) gm.LoseLife();
                    if (gm == null || gm.Lives > 0) Respawn();
                    break;
                case PlayerDeathAction.GameOver:
                    if (gm != null) gm.GameOver();
                    else SceneLoader.Reload();
                    break;
                case PlayerDeathAction.RecargarEscena:
                    SceneLoader.Reload();
                    break;
            }
            return;
        }

        if (destroyOnDeath) Destroy(gameObject, destroyDelay);
    }

    IEnumerator InvulnerabilityRoutine()
    {
        IsInvulnerable = true;
        float t = 0f;
        bool visible = true;
        while (t < invulnerabilityTime)
        {
            if (blinkWhenHit)
            {
                visible = !visible;
                SetRenderers(visible);
            }
            yield return new WaitForSeconds(0.1f);
            t += 0.1f;
        }
        SetRenderers(true);
        IsInvulnerable = false;
    }

    void SetRenderers(bool visible)
    {
        if (renderers == null) return;
        foreach (Renderer r in renderers)
            if (r != null) r.enabled = visible;
    }

    void Changed()
    {
        RefreshUI();
        onHealthChanged.Invoke(Normalized);
    }

    void RefreshUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = Current;
        }
        if (healthFill != null) healthFill.fillAmount = Normalized;
        if (healthText != null) healthText.text = $"{Mathf.CeilToInt(Current)}/{Mathf.CeilToInt(maxHealth)}";
    }
}
