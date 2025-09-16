using UnityEngine;
using TMPro;

public class TimeSelectUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private int startMinutes = 15;
    private int selectedSeconds;

    private void Start()
    {
        // Nếu GameData có giá trị trước, dùng luôn
        selectedSeconds = GameData.MatchTime > 0 ? GameData.MatchTime : startMinutes * 60;
        UpdateTimeText();
    }

    public void IncreaseTime()
    {
        selectedSeconds += 60;
        UpdateTimeText();
    }

    public void DecreaseTime()
    {
        if (selectedSeconds > 60)
        {
            selectedSeconds -= 60;
            UpdateTimeText();
        }
    }

    private void UpdateTimeText()
    {
        int minutes = selectedSeconds / 60;
        int seconds = selectedSeconds % 60;
        timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // Lưu thời gian vào GameData
    public void ConfirmTime()
    {
        GameData.MatchTime = selectedSeconds;
        Debug.Log("MatchTime set to: " + GameData.MatchTime);
    }
}
