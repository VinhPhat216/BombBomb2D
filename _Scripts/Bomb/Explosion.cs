using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    public AnimatedSpriteRenderer start;
    public AnimatedSpriteRenderer middle;
    public AnimatedSpriteRenderer end;

    // Đảm bảo mỗi player chỉ trúng 1 lần
    private HashSet<GameObject> damagedPlayers = new HashSet<GameObject>();

    public void SetActiveRenderer(AnimatedSpriteRenderer renderer)
    {
        start.enabled = renderer == start;
        middle.enabled = renderer == middle;
        end.enabled = renderer == end;
    }

    public void SetDirection(Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x);
        transform.rotation = Quaternion.AngleAxis(angle * Mathf.Rad2Deg, Vector3.forward);
    }

    public void DestroyAfter(float seconds)
    {
        Destroy(gameObject, seconds);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Item"))
        {
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Player"))
        {
            PlayerState state = other.GetComponent<PlayerState>();
            if (state != null)
            {
                state.TakeDamageExplosion(1);
            }
        }
    }

    private void OnDisable()
    {
        damagedPlayers.Clear(); // dọn danh sách nếu explosion được tắt/pool lại
    }
}

