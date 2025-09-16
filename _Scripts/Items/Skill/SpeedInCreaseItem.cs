using UnityEngine;

public class SpeedIncreaseItem : MonoBehaviour, IItemEffect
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
        PlayerController pc = player.GetComponentInParent<PlayerController>();
        if (pc != null)
        {
            pc.AddSpeed(1); // hoặc 0.5f nếu muốn float
            ItemEffectHelper.PlayPickupEffect(player, "PickupItemEffect");
            Debug.Log("SpeedIncreaseItem applied to " + player.name);
        }
        else
        {
            Debug.LogWarning("PlayerController not found on " + player.name);
        }
    }
}
