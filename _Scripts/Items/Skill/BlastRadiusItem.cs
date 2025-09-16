using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BlastRadiusItem : MonoBehaviour, IItemEffect
{
    private void Awake()
    {
        // Bắt buộc collider là trigger để OnTriggerEnter2D hoạt động
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra tag Player
        if (collision.CompareTag("Player"))
        {
            Apply(collision.gameObject);

            // Xoá item sau khi nhặt
            Destroy(gameObject);
        }
    }

    public void Apply(GameObject player)
    {
        BombController bc = player.GetComponentInParent<BombController>();
        if (bc != null)
        {
            bc.AddExplosionRadius();
            ItemEffectHelper.PlayPickupEffect(player, "PickupItemEffect");
            Debug.Log("BlastRadiusItem applied to " + player.name + " | New radius: " + bc.explosionRadius);
        }
        else
        {
            Debug.LogWarning("BombController not found on " + player.name);
        }
    }
}
