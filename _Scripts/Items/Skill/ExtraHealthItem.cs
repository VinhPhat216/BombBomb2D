using UnityEngine;

public class ExtraHealthItem : MonoBehaviour, IItemEffect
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
        PlayerState ps = player.GetComponentInParent<PlayerState>();
        if (ps != null)
        {
            ps.AddHealth(1);
            ItemEffectHelper.PlayPickupEffect(player, "PickupItemEffect");
            Debug.Log("ExtraHealthItem applied to " + player.name);
        }
        else
        {
            Debug.LogWarning("PlayerState not found on " + player.name);
        }
    }
}


