using UnityEngine;

public class KickBombItem : MonoBehaviour, IItemEffect
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Apply(collision.gameObject);
            Destroy(gameObject);
        }
    }

    public void Apply(GameObject player)
    {
        // Lấy PlayerState từ root player
        PlayerState state = player.GetComponentInParent<PlayerState>();
        if (state != null)
        {
            state.canKickBomb = true;
            ItemEffectHelper.PlayPickupEffect(player, "PickupItemEffect");
            Debug.Log("KickBomb applied to " + player.name);
        }
        else
        {
            Debug.LogWarning("PlayerState not found on " + player.name);
        }
    }
}
