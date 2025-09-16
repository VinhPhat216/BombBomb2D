using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("Item Counts")]
    public int extraHealth = 0;
    public int kickBomb = 0;
    public int slowExplode = 0;
    public int extraBomb = 0;
    public int speed = 0;
    public int radius = 0;
    public int coin = 0;

    [HideInInspector] public int hudIndex; // set từ GamePlayManager

    private void Start()
    {
        RefreshHUD();
    }

    // Dùng enum thay vì string
    public void AddItem(ItemPickup.ItemType itemType, int amount = 1)
    {
        switch (itemType)
        {
            case ItemPickup.ItemType.ExtraHealth: extraHealth += amount; break;
            case ItemPickup.ItemType.KickBomb: kickBomb += amount; break;
            case ItemPickup.ItemType.SlowExplode: slowExplode += amount; break;
            case ItemPickup.ItemType.ExtraBomb: extraBomb += amount; break;
            case ItemPickup.ItemType.Speed: speed += amount; break;
            case ItemPickup.ItemType.Radius: radius += amount; break;
            case ItemPickup.ItemType.Coin: coin += amount; break;
        }

        RefreshHUD();
    }

    // cập nhật HUD
    public void RefreshHUD()
    {
        if (GamePlayManager.Instance == null) return;
        if (hudIndex < 0 || hudIndex >= GamePlayManager.Instance.hudPanels.Length) return;

        GamePlayManager.Instance.hudPanels[hudIndex].UpdateStats(
            extraHealth, kickBomb, slowExplode, extraBomb, speed, radius, coin
        );
    }
}
