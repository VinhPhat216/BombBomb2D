using UnityEngine;

public class SuddenDeath : MonoBehaviour, IItemEffect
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
        // Lấy PlayerState từ root (tránh chạm vào child)
        PlayerState ps = player.GetComponentInParent<PlayerState>();
        if (ps != null)
        {
            ps.TakeDamage(1);
            ItemEffectHelper.PlayPickupEffect(player, "PickupItemEffect");
            Debug.Log("SuddenDeath applied to " + player.name);
        }
    }
}