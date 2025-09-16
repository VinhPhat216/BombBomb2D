using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject pausePanel;     // Panel khi pause
    public GameObject settingPanel;   // Panel setting (nếu có)

    [Header("Buttons")]
    public Button pauseButton;
    public Button resumeButton;
    public Button restartButton;
    public Button settingButton;
    public Button menuButton;
    public Button settingBackButton;

    //private bool isPaused = false;

    void Start()
    {
        // Gán sự kiện cho các nút
        pauseButton.onClick.AddListener(PauseGame);
        resumeButton.onClick.AddListener(ResumeGame);
        restartButton.onClick.AddListener(RestartGame);
        settingButton.onClick.AddListener(OpenSetting);
        menuButton.onClick.AddListener(GoToMenu);
        settingBackButton.onClick.AddListener(CloseSetting);

        // Ẩn pause panel khi bắt đầu game
        pausePanel.SetActive(false);
        if (settingPanel != null) settingPanel.SetActive(false);
    }

    public void PauseGame()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;  // Dừng game
        //isPaused = true;
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        if (settingPanel != null) settingPanel.SetActive(false);
        Time.timeScale = 1f;  // Tiếp tục game
        //isPaused = false;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Load lại scene hiện tại
    }

    public void OpenSetting()
    {
        if (settingPanel != null)
        {
            settingPanel.SetActive(true);
            pausePanel.SetActive(false);
        }
    }

    public void CloseSetting()
    {
        if (settingPanel != null)
        {
            settingPanel.SetActive(false);
        }
        PauseGame();
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu_Scene"); // thay bằng tên scene menu của bạn
    }
}
