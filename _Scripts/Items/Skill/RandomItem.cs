using UnityEngine;

public class RandomItem : MonoBehaviour
{
    [Header("Danh sách prefab item có IItemEffect")]
    public GameObject[] itemPrefabs;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (itemPrefabs == null || itemPrefabs.Length == 0)
        {
            Debug.LogWarning("RandomItem: itemPrefabs chưa được thiết lập!");
            return;
        }

        // Random index
        int index = Random.Range(0, itemPrefabs.Length);
        GameObject prefab = itemPrefabs[index];

        if (prefab != null)
        {
            // Lấy IItemEffect từ prefab (không cần instantiate nếu chỉ dùng effect)
            IItemEffect effect = prefab.GetComponent<IItemEffect>();

            if (effect != null)
            {
                // Áp dụng effect
                effect.Apply(collision.gameObject);

                Debug.Log("RandomItem applied -> " + effect.GetType().Name + " to " + collision.name);

                // Cập nhật PlayerInventory nếu là item tăng stats
                PlayerInventory inv = collision.GetComponent<PlayerInventory>();
                if (inv != null)
                {
                    if (effect is ExtraHealthItem) inv.extraHealth++;
                    else if (effect is KickBombItem) inv.kickBomb++;
                    else if (effect is ExplodeSlowlyItem) inv.slowExplode++;
                    else if (effect is ExtraBombItem) inv.extraBomb++;
                    else if (effect is SpeedIncreaseItem) inv.speed++;
                    else if (effect is BlastRadiusItem) inv.radius++;
                    else if (effect is Coins) inv.coin++;

                    inv.RefreshHUD(); // cập nhật HUD
                }
            }
            else
            {
                Debug.LogError("Prefab " + prefab.name + " không có IItemEffect!");
            }
        }

        Destroy(gameObject); // Xóa item RandomItem sau khi nhặt
    }
}
