using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExtraBombItem : MonoBehaviour, IItemEffect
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
            bc.AddBomb();
            ItemEffectHelper.PlayPickupEffect(player, "PickupItemEffect");
            Debug.Log("ExtraBombItem applied to " + player.name + " | Bombs remaining: " + bc.bombsRemaining);
        }
        else
        {
            Debug.LogWarning("BombController not found on " + player.name);
        }
    }

}
