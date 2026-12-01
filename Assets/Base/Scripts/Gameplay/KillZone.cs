using UnityEngine;

/// <summary>
/// Zona de muerte (collider con IsTrigger): vacío, lava, picos, agua.
/// Al jugador lo reaparece / mata / quita vida según 'playerAction'. A otros objetos los destruye (opcional).
/// </summary>
public class KillZone : MonoBehaviour
{
    public enum PlayerAction { Reaparecer, MatarConHealth, PerderVidaYReaparecer, GameOver, RecargarEscena }

    public string playerTag = "Player";
    public PlayerAction playerAction = PlayerAction.PerderVidaYReaparecer;
    [Tooltip("Destruir enemigos / objetos que caigan aquí")]
    public bool destroyOtherObjects = true;

    void OnTriggerEnter(Collider other) => Handle(other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : other.gameObject);
    void OnTriggerEnter2D(Collider2D other) => Handle(other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : other.gameObject);

    void Handle(GameObject go)
    {
        if (!go.CompareTag(playerTag))
        {
            if (destroyOtherObjects) Destroy(go);
            return;
        }

        Health health = go.GetComponent<Health>();
        GameManager gm = GameManager.Instance;

        switch (playerAction)
        {
            case PlayerAction.Reaparecer:
                RespawnPlayer(go, health);
                break;

            case PlayerAction.MatarConHealth:
                if (health != null) health.Kill();
                else SceneLoader.Reload();
                break;

            case PlayerAction.PerderVidaYReaparecer:
                if (gm != null) gm.LoseLife();
                if (gm == null || gm.Lives > 0) RespawnPlayer(go, health);
                break;

            case PlayerAction.GameOver:
                if (gm != null) gm.GameOver();
                else SceneLoader.Reload();
                break;

            case PlayerAction.RecargarEscena:
                SceneLoader.Reload();
                break;
        }
    }

    static void RespawnPlayer(GameObject player, Health health)
    {
        if (health != null) health.Respawn();
        else if (Checkpoint.HasCheckpoint) Checkpoint.MoveToRespawn(player, Checkpoint.Position);
        else SceneLoader.Reload();
    }
}
