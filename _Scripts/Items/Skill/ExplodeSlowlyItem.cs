using UnityEngine;

public class ExplodeSlowlyItem : MonoBehaviour, IItemEffect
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
        // Lấy BombController từ root player
        BombController bc = player.GetComponentInParent<BombController>();
        if (bc != null)
        {
            bc.AddTime(0.5f);
            ItemEffectHelper.PlayPickupEffect(player, "PickupItemEffect");
            Debug.Log("ExplodeSlowlyItem applied to " + player.name);
        }
        else
        {
            Debug.LogWarning("BombController not found on " + player.name);
        }
    }
}
