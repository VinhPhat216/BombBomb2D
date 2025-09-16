using UnityEngine;
using UnityEngine.UI;

public class TutorialUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private Button tutorialButton;
    [SerializeField] private Button closeButton;

    private void Start()
    {
        // Ẩn panel khi bắt đầu
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);

        // Gắn sự kiện cho nút mở và nút đóng
        if (tutorialButton != null)
            tutorialButton.onClick.AddListener(ToggleTutorial);

        if (closeButton != null)
            closeButton.onClick.AddListener(CloseTutorial);
    }

    public void ToggleTutorial()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(true);
    }

    public void CloseTutorial()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
    }
}
