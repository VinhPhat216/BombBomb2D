using UnityEngine;

public class Bomb : MonoBehaviour
{
    private Rigidbody2D rb;
    private Collider2D col;

    public Vector2Int CurrentCell { get; set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        // Khi mới đặt bom → player có thể đi xuyên qua
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        col.isTrigger = true;
    }

    // Khi player rời khỏi bom → bom trở thành vật cản
    public void Solidify()
    {
        col.isTrigger = false;
        rb.bodyType = RigidbodyType2D.Static;
    }

    // Khi player có thể kick → bom thành dynamic và bị đẩy đi
    public void EnableKick(Vector2 direction, float force = 5f)
    {
        col.isTrigger = false;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.velocity = Vector2.zero; // reset trước khi add force
        rb.AddForce(direction.normalized * force, ForceMode2D.Impulse);
    }

    public void UpdateCell()
    {
        CurrentCell = Vector2Int.RoundToInt(transform.position);
    }
}
