using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void StartOnePlayer()
    {
        GameData.playerCount = 1;
        SceneManager.LoadScene("Select_Scene"); // sang màn chọn nhân vật
    }

    public void StartTwoPlayers()
    {
        GameData.playerCount = 2;
        SceneManager.LoadScene("Select_Scene");
    }
}
