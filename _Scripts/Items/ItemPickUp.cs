//using UnityEngine;

//public class ItemPickUp : MonoBehaviour
//{
//    private IItemEffect itemEffect;

//    private void Awake()
//    {
//        itemEffect = GetComponent<IItemEffect>();
//    }

//    private void OnTriggerEnter2D(Collider2D collision)
//    {

//    }
//}

using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public enum ItemType { ExtraHealth, KickBomb, SlowExplode, ExtraBomb, Speed, Radius, Coin }
    public ItemType itemType;
    public IItemEffect itemEffect;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            AudioManager.Instance.PlaySFX(SFXType.PickUpItem);

            PlayerInventory inventory = collision.GetComponentInParent<PlayerInventory>();
            if (inventory != null)
            {
                inventory.AddItem(itemType);
            }

            // áp dụng hiệu ứng item cho root Player
            if (itemEffect != null)
            {
                GameObject playerRoot = collision.GetComponentInParent<PlayerState>()?.gameObject;
                if (playerRoot != null)
                    itemEffect.Apply(playerRoot);
            }

            Destroy(gameObject);
        }
    }

}

