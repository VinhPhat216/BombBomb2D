using UnityEngine;

public class Coins : MonoBehaviour, IItemEffect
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
        PlayerInventory inventory = player.GetComponentInParent<PlayerInventory>();
        if (inventory != null)
        {
            inventory.coin += 1;
            inventory.RefreshHUD();
        }

        PlayerState ps = player.GetComponentInParent<PlayerState>();
        if (ps != null)
        {
            ps.AddCoin(1);
            ItemEffectHelper.PlayPickupEffect(player, "PickupItemEffect");
        }

        Debug.Log("Coins Item applied to " + player.name);
    }
}
