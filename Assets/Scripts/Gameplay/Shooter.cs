using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Dispara proyectiles. Dos modos:
/// - Jugador: click izquierdo / J. Puede apuntar al mouse (2D y 3D).
/// - Automatico: torretas / enemigos que disparan al jugador cuando está en rango.
/// Crea un hijo vacío "FirePoint" donde sale la bala y asígnalo (2D: su eje rojo apunta hacia donde dispara).
/// </summary>
public class Shooter : MonoBehaviour
{
    public enum Mode { Jugador, Automatico }

    [Header("Básico")]
    public GameObject projectilePrefab;
    [Tooltip("De dónde sale la bala. Vacío = este objeto")]
    public Transform firePoint;
    public Mode mode = Mode.Jugador;
    public bool is2D = true;
    [Tooltip("Disparos por segundo")]
    public float fireRate = 4f;
    [Tooltip("Mantener presionado para disparar seguido")]
    public bool holdToFire = true;

    [Header("Proyectil (0 = usar lo del prefab)")]
    public float projectileSpeed = 0f;
    public float projectileDamage = 0f;

    [Header("Varias balas (escopeta)")]
    public int projectilesPerShot = 1;
    [Tooltip("Ángulo total de apertura")]
    public float spreadAngle = 0f;

    [Header("Apuntado (modo Jugador)")]
    public bool aimAtMouse = false;

    [Header("Automático (torretas / enemigos)")]
    public Transform target;
    public string targetTag = "Player";
    public float range = 10f;
    public bool aimAtTarget = true;

    [Header("Extras")]
    public AudioClip shootSound;
    public UnityEvent onShoot;

    public bool CanShoot { get; set; } = true;

    float nextFireTime;
    PlayerMovement2D move2D;

    void Awake()
    {
        if (firePoint == null) firePoint = transform;
        move2D = GetComponentInParent<PlayerMovement2D>();
    }

    void Update()
    {
        if (!CanShoot || Time.timeScale <= 0f) return;

        bool wantsToShoot;
        if (mode == Mode.Jugador)
        {
            wantsToShoot = holdToFire ? InputHelper.FireHeld() : InputHelper.FireDown();
        }
        else
        {
            if (target == null && !string.IsNullOrEmpty(targetTag))
            {
                GameObject go = GameObject.FindGameObjectWithTag(targetTag);
                if (go != null) target = go.transform;
            }
            wantsToShoot = target != null && Vector3.Distance(transform.position, target.position) <= range;
        }

        if (wantsToShoot && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + 1f / Mathf.Max(0.01f, fireRate);
        }
    }

    /// Dispara una vez (también se puede llamar desde un UnityEvent).
    public void Shoot()
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning($"[Shooter] '{name}' no tiene projectilePrefab.", this);
            return;
        }

        Quaternion baseRotation = GetAimRotation();
        int count = Mathf.Max(1, projectilesPerShot);

        for (int i = 0; i < count; i++)
        {
            float angle = count > 1 ? Mathf.Lerp(-spreadAngle / 2f, spreadAngle / 2f, i / (float)(count - 1)) : 0f;
            Quaternion rot = baseRotation * (is2D ? Quaternion.Euler(0f, 0f, angle) : Quaternion.Euler(0f, angle, 0f));

            GameObject go = Instantiate(projectilePrefab, firePoint.position, rot);
            Projectile p = go.GetComponent<Projectile>();
            if (p != null)
            {
                if (projectileSpeed > 0f) p.speed = projectileSpeed;
                if (projectileDamage > 0f) p.damage = projectileDamage;
                if (!CompareTag("Untagged")) p.ignoreTag = gameObject.tag;
            }
        }

        AudioManager.Play(shootSound);
        onShoot.Invoke();
    }

    Quaternion GetAimRotation()
    {
        bool hasAim = false;
        Vector3 aimPoint = Vector3.zero;

        if (mode == Mode.Jugador && aimAtMouse)
        {
            hasAim = true;
            if (is2D) aimPoint = InputHelper.MouseWorldPosition2D();
            else
            {
                Camera cam = Camera.main;
                Ray ray = cam == null ? new Ray(firePoint.position, firePoint.forward)
                    : Cursor.lockState == CursorLockMode.Locked
                        ? cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)) // FPS: centro de la pantalla
                        : InputHelper.MouseRay(cam);
                aimPoint = Physics.Raycast(ray, out RaycastHit hit, 500f, ~0, QueryTriggerInteraction.Ignore)
                    ? hit.point
                    : ray.GetPoint(100f);
            }
        }
        else if (mode == Mode.Automatico && aimAtTarget && target != null)
        {
            hasAim = true;
            aimPoint = target.position;
        }

        if (hasAim)
        {
            Vector3 dir = aimPoint - firePoint.position;
            if (is2D)
            {
                float a = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                return Quaternion.Euler(0f, 0f, a);
            }
            return dir.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(dir) : firePoint.rotation;
        }

        // 2D sin apuntar: dispara hacia donde mira el jugador
        if (is2D && move2D != null && move2D.Facing < 0f)
            return firePoint.rotation * Quaternion.Euler(0f, 0f, 180f);

        return firePoint.rotation;
    }

    void OnDrawGizmosSelected()
    {
        if (mode != Mode.Automatico) return;
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
