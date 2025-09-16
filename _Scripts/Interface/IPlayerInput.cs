using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPlayerInput
{
    Vector2 GetMoveDirection();   // Trả về hướng di chuyển (Vector2.up, Vector2.down, ...)
    bool PlaceBomb();             // Trả về true nếu đặt bomb
}
