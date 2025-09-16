using UnityEngine;

public static class GameData
{
    public static int playerCount;              // số người chơi (1 hoặc 2)
    public static int player1Character = -1;    // index nhân vật P1
    public static int player2Character = -1;    // index nhân vật P2
    public static int[] comCharacters;          // danh sách COM
    public static int selectedMapIndex = 0;     // map đã chọn
    public static int MatchTime=900 ;
}
