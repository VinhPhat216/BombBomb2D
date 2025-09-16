using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject buttonGroup;    
    [SerializeField] private GameObject optionPanel;   
    [SerializeField] private GameObject gameModePanel;

    private void Start()
    {
        AudioManager.Instance.PlayBGM(BGMType.MainMenu);
    }
    public void BackToMenu()
    {
        buttonGroup.SetActive(true);
        optionPanel.SetActive(false);
        gameModePanel.SetActive(false);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // thoát Play Mode khi đang test
#else
        Application.Quit(); // thoát hẳn khi build game
#endif
        Debug.Log("Game Quit");
    }

    // --- Option Panel Control ---
    public void OpenOptions()
    {
        buttonGroup.SetActive(false);
        optionPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        optionPanel.SetActive(false);
        buttonGroup.SetActive(true);
    }

    // --- Game Mode Control ---
    public void PlayGame()
    {
        buttonGroup.SetActive(false);
        gameModePanel.SetActive(true); // hiện panel chọn chế độ
    }

    public void SelectGameMode(int mode)
    {
        PlayerPrefs.SetInt("GameMode", mode);
        // 0 = 1P vs 3COM, 1 = 2P vs 2COM
        SceneManager.LoadScene("Select_Scene");
    }

    public void CloseGameMode()
    {
        gameModePanel.SetActive(false);
        buttonGroup.SetActive(true);
    }
}