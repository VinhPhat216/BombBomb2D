using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GamePlayManager : MonoBehaviour
{
    [Header("Characters & Maps")]
    public GameObject[] characterPrefabs;   // mảng chứa prefab nhân vật
    public Transform[] spawnPoints;         // vị trí spawn trên trong GamePlay
    public GameObject[] mapPrefabs;         // prefab map

    [Header("HUD Panels")]
    public PlayerHUD[] hudPanels;

    public static GamePlayManager Instance { get; private set; }

    public static List<GameObject> activePlayers = new List<GameObject>();

    private int remainingTime;

    private void Awake()
    {
        // đảm bảo chỉ có 1 Instance duy nhất (Singleton)
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        int matchTime = GameData.MatchTime;
        Debug.Log("Gameplay MatchTime: " + matchTime);

        Debug.Log($"[GamePlayManager] PlayerCount={GameData.playerCount}, " +
          $"P1={GameData.player1Character}, P2={GameData.player2Character}");


        // phát nhạc gameplay ngẫu nhiên
        BGMType[] menuBGMs = { BGMType.GamePlay1, BGMType.GamePlay2, BGMType.GamePlay3 };
        int randomIndex = Random.Range(0, menuBGMs.Length);
        AudioManager.Instance.PlayBGM(menuBGMs[randomIndex]);

        int playerCount = GameData.playerCount;
        int p1Char = GameData.player1Character;
        int p2Char = GameData.player2Character;
        int[] comChars = GameData.comCharacters;
        int selectedMapIndex = GameData.selectedMapIndex;

        SpawnMap(selectedMapIndex);

        // === Player 1 ===
        if (IsValidChar(p1Char))
        {
            GameObject p1 = SpawnPlayer(characterPrefabs[p1Char], spawnPoints[0].position);
            SetupPlayer(p1, 0, "Player 1");
        }

        // === Player 2 (nếu có) ===
        if (playerCount >= 2 && IsValidChar(p2Char))
        {
            GameObject p2 = SpawnPlayer(characterPrefabs[p2Char], spawnPoints[1].position);
            SetupPlayer(p2, 1, "Player 2");

            // chỉnh input riêng cho Player 2
            PlayerController pc2 = p2.GetComponent<PlayerController>();
            BombController bc2 = p2.GetComponent<BombController>();

            if (pc2 != null)
            {
                pc2.inputUp = KeyCode.UpArrow;
                pc2.inputDown = KeyCode.DownArrow;
                pc2.inputLeft = KeyCode.LeftArrow;
                pc2.inputRight = KeyCode.RightArrow;
            }
            if (bc2 != null)
            {
                bc2.placeBomb = KeyCode.Return;
            }
        }

        // === COM players ===
        if (comChars != null)
        {
            for (int i = 0; i < comChars.Length; i++)
            {
                int charIndex = comChars[i];
                if (IsValidChar(charIndex))
                {
                    GameObject com = SpawnPlayer(characterPrefabs[charIndex], spawnPoints[playerCount + i].position);
                    SetupPlayer(com, playerCount + i, "COM");

                    // tắt input điều khiển tay
                    PlayerController pc = com.GetComponent<PlayerController>();
                    if (pc != null) pc.enabled = false;

                    BombController bc = com.GetComponent<BombController>();
                    if (bc != null) bc.enabled = false;

                    // gắn AI
                    AIController ai = com.GetComponent<AIController>();
                    if (ai == null) ai = com.AddComponent<AIController>();
                    ai.obstacleLayer = LayerMask.GetMask("Stage");
                }
            }
        }
    }

    private IEnumerator RunTimer()
    {
        while (remainingTime > 0)
        {
            remainingTime--;
            yield return new WaitForSeconds(1f);
        }
        // xử lý kết thúc trận đấu
        Debug.Log("Time's up!");
    }

    // ==== HÀM HỖ TRỢ ====
    private bool IsValidChar(int index)
    {
        return index >= 0 && index < characterPrefabs.Length;
    }

    public GameObject SpawnPlayer(GameObject prefab, Vector3 position)
    {
        GameObject player = Instantiate(prefab, position, Quaternion.identity);
        activePlayers.Add(player);
        return player;
    }

    private void SetupPlayer(GameObject playerObj, int hudIndex, string displayName)
    {
        // Lấy sprite từ child "Down"
        Transform downChild = playerObj.transform.Find("Down");
        if (downChild != null)
        {
            SpriteRenderer sr = downChild.GetComponent<SpriteRenderer>();
            if (sr != null && hudPanels.Length > hudIndex)
            {
                hudPanels[hudIndex].SetupHUD(sr.sprite, displayName);
            }
        }

        // Gắn PlayerInventory để cập nhật item
        PlayerInventory inv = playerObj.GetComponent<PlayerInventory>();
        if (inv == null) inv = playerObj.AddComponent<PlayerInventory>();
        inv.hudIndex = hudIndex;
    }

    private void SpawnMap(int selectedMapIndex)
    {
        if (selectedMapIndex < 0 || selectedMapIndex >= mapPrefabs.Length) return;

        GameObject map = Instantiate(mapPrefabs[selectedMapIndex], Vector3.zero, Quaternion.identity);
        map.name = "SelectedMap";
    }
}



