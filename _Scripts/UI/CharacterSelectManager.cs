using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CharacterSelectManager : MonoBehaviour
{
    public static CharacterSelectManager Instance;

    [Header("Character Select")]
    public Button[] characterButtons;          // Nút chọn nhân vật
    public TextMeshProUGUI[] characterLabels;  // Label hiển thị P1 / P2
    private int[] playerSelections;            // index nhân vật đã chọn (-1 nếu chưa chọn)

    [Header("Map Select")]
    public Image mapPreview;
    public Sprite[] mapSprites;
    private int selectedMapIndex = 0;

    [Header("Map Navigation Buttons")]
    public Button leftButton;
    public Button rightButton;

    [Header("Game Mode")]
    public int playerCount; // được set từ MainMenu (1 hoặc 2)

    [Header("Character Mapping")]
    public int[] buttonToPrefabIndex; // ánh xạ từ button sang prefab


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // Lấy playerCount từ GameData
        playerCount = GameData.playerCount;

        playerSelections = new int[playerCount];
        for (int i = 0; i < playerCount; i++)
            playerSelections[i] = -1;
    }

    private void Start()
    {
        BGMType[] menuBGMs = { BGMType.Select1, BGMType.Select2 };
        int randomIndex = Random.Range(0, menuBGMs.Length);
        AudioManager.Instance.PlayBGM(menuBGMs[randomIndex]);

        UpdateMapPreview();
        SetupCharacterButtons();
        SetupMapButtons();
    }

    private void SetupCharacterButtons()
    {
        for (int i = 0; i < characterButtons.Length; i++)
        {
            int index = i;
            characterButtons[i].onClick.AddListener(() => SelectCharacter(index));
        }
    }

    private void SelectCharacter(int index)
    {
        // Nếu nhân vật này đã được chọn -> tên người chơi báo đỏ
        for (int p = 0; p < playerCount; p++)
        {
            if (playerSelections[p] == index)
            {
                StartCoroutine(FlashRed(characterLabels[index]));
                return;
            }
        }

        // Gán cho nhân vật chưa được người chơi chọn
        for (int p = 0; p < playerCount; p++)
        {
            if (playerSelections[p] == -1)
            {
                playerSelections[p] = index;
                characterLabels[index].text = "Player " + (p + 1);
                return;
            }
        }
    }

    private System.Collections.IEnumerator FlashRed(TextMeshProUGUI label)
    {
        if (label == null) yield break;

        Color original = label.color;
        label.color = Color.red;

        yield return new WaitForSeconds(0.3f);
        label.color = original;
    }

    //Nút chọn map trái phải
    private void SetupMapButtons()
    {
        if (leftButton != null) leftButton.onClick.AddListener(PrevMap);
        if (rightButton != null) rightButton.onClick.AddListener(NextMap);
    }

    public void NextMap()
    {
        selectedMapIndex = (selectedMapIndex + 1) % mapSprites.Length;
        UpdateMapPreview();
    }

    public void PrevMap()
    {
        selectedMapIndex = (selectedMapIndex - 1 + mapSprites.Length) % mapSprites.Length;
        UpdateMapPreview();
    }

    //Cập nhật ảnh map ra bên ngoài
    private void UpdateMapPreview()
    {
        if (mapPreview != null && mapSprites.Length > 0)
            mapPreview.sprite = mapSprites[selectedMapIndex];
    }

    public void BackSelect()
    {
        SceneManager.LoadScene("MainMenu_Scene");
    }

    //Nút Play để bắt đầu GamePlay
    public void PlaySelect()
    {
        // Bắt buộc chọn đủ nhân vật
        if (playerSelections.Any(x => x == -1))
        {
            return;
        }

        // Lưu vào GameData
        GameData.playerCount = playerCount;
        GameData.player1Character = playerSelections[0];
        if (playerCount >= 2) GameData.player2Character = playerSelections[1];
        GameData.selectedMapIndex = selectedMapIndex;

        // Sinh ra COM
        List<int> allChars = Enumerable.Range(0, characterButtons.Length).ToList();
        allChars.Remove(GameData.player1Character);
        if (playerCount >= 2) allChars.Remove(GameData.player2Character);

        int comCount = 4 - playerCount;
        GameData.comCharacters = allChars.Take(comCount).ToArray();

        TimeSelectUI timeSelectUI = FindObjectOfType<TimeSelectUI>();
        if (timeSelectUI != null)
            timeSelectUI.ConfirmTime();

        SceneManager.LoadScene("GamePlay_Scene");
    }
}
