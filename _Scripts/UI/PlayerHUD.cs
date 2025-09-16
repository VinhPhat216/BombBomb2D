using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    [Header("UI Elements")]
    public Image playerIcon;
    public TMP_Text nameText;

    [Header("Item Counts")]
    public TMP_Text extraHealthText;
    public TMP_Text kickBombText;
    public TMP_Text slowExplodeText;
    public TMP_Text extraBombText;
    public TMP_Text speedIncreaseText;
    public TMP_Text blastRadiusText;
    public TMP_Text coinText;

    // Hàm cập nhật số lượng item
    public void UpdateStats(int extraHealth, int kickBomb, int slowExplode, int extraBomb, int speed, int radius, int coin)
    {
        if (extraHealthText != null) extraHealthText.text = extraHealth.ToString();
        if (kickBombText != null) kickBombText.text = kickBomb.ToString();
        if (slowExplodeText != null) slowExplodeText.text = slowExplode.ToString();
        if (extraBombText != null) extraBombText.text = extraBomb.ToString();
        if (speedIncreaseText != null) speedIncreaseText.text = speed.ToString();
        if (blastRadiusText != null) blastRadiusText.text = radius.ToString();
        if (coinText != null) coinText.text = coin.ToString();
    }

    public void SetupHUD(Sprite icon, string playerName)
    {
        if (playerIcon != null) playerIcon.sprite = icon;
        if (nameText != null) nameText.text = playerName;

        // Reset stats ban đầu về 0
        UpdateStats(0, 0, 0, 0, 0, 0, 0);
    }

}
