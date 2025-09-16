using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AIController : MonoBehaviour
{
    public float speed = 3f;
    public int comHealth = 3;
    public LayerMask obstacleLayer;

    private Rigidbody2D rb;
    private Vector2 moveDirection;
    private Vector2 lastMoveDirection = Vector2.down;

    [Header("Sprites")]
    private AnimatedSpriteRenderer spriteRendererUp;
    private AnimatedSpriteRenderer spriteRendererDown;
    private AnimatedSpriteRenderer spriteRendererLeft;
    private AnimatedSpriteRenderer spriteRendererRight;
    private AnimatedSpriteRenderer spriteRendererDeath;
    private AnimatedSpriteRenderer activeRenderer;

    [Header("Death Animation")]
    [SerializeField] private float deathFrameTime = 0.2f;

    private bool isDead = false;
    GamePlayManager gamePlayManager;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        spriteRendererUp = transform.Find("Up").GetComponent<AnimatedSpriteRenderer>();
        spriteRendererDown = transform.Find("Down").GetComponent<AnimatedSpriteRenderer>();
        spriteRendererLeft = transform.Find("Left").GetComponent<AnimatedSpriteRenderer>();
        spriteRendererRight = transform.Find("Right").GetComponent<AnimatedSpriteRenderer>();
        spriteRendererDeath = transform.Find("Death").GetComponent<AnimatedSpriteRenderer>();

        if (spriteRendererDeath != null) spriteRendererDeath.enabled = false;

        activeRenderer = spriteRendererDown; // mặc định nhìn xuống
    }

    private void Update()
    {
        if (isDead) return;

        if (moveDirection == Vector2.zero || IsBlocked(moveDirection))
        {
            PickNewDirection();
        }

        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        if (isDead) return;
        rb.velocity = moveDirection * speed;
    }

    private void PickNewDirection()
    {
        Vector2[] dirs = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        Vector2 newDir = dirs[Random.Range(0, dirs.Length)];

        int attempts = 0;
        while (IsBlocked(newDir) && attempts < 10)
        {
            newDir = dirs[Random.Range(0, dirs.Length)];
            attempts++;
        }

        moveDirection = IsBlocked(newDir) ? Vector2.zero : newDir;
    }

    private bool IsBlocked(Vector2 dir)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, 0.7f, obstacleLayer);
        return hit.collider != null;
    }

    private void UpdateAnimation()
    {
        if (moveDirection != Vector2.zero)
            lastMoveDirection = moveDirection;

        if (lastMoveDirection == Vector2.up) activeRenderer = spriteRendererUp;
        else if (lastMoveDirection == Vector2.down) activeRenderer = spriteRendererDown;
        else if (lastMoveDirection == Vector2.left) activeRenderer = spriteRendererLeft;
        else if (lastMoveDirection == Vector2.right) activeRenderer = spriteRendererRight;

        spriteRendererUp.enabled = (activeRenderer == spriteRendererUp);
        spriteRendererDown.enabled = (activeRenderer == spriteRendererDown);
        spriteRendererLeft.enabled = (activeRenderer == spriteRendererLeft);
        spriteRendererRight.enabled = (activeRenderer == spriteRendererRight);

        activeRenderer.idle = (moveDirection == Vector2.zero);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Explosion"))
        {
            comHealth -= 1;
            if (comHealth==0)
            {
                StartCoroutine(DieSequence());
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        // kiểm tra có phải Player trong danh sách activePlayers không
        if (GamePlayManager.activePlayers.Contains(collision.gameObject))
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();
            if (player != null)
            {
                AudioManager.Instance.PlaySFX(SFXType.ComTounchPlayer);
                player.DeathSequence();
            }
        }
    }



    private IEnumerator DieSequence()
    {
        isDead = true;
        rb.velocity = Vector2.zero;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        AudioManager.Instance.PlaySFX(SFXType.EnemyDeath);
        // Tắt hết renderer di chuyển
        spriteRendererUp.enabled = false;
        spriteRendererDown.enabled = false;
        spriteRendererLeft.enabled = false;
        spriteRendererRight.enabled = false;

        // Bật Death renderer
        if (spriteRendererDeath != null)
        {
            spriteRendererDeath.enabled = true;
            if (spriteRendererDeath.animationSprites.Length > 0)
            {
                yield return StartCoroutine(spriteRendererDeath.PlayDeathAnimation(spriteRendererDeath.animationSprites, deathFrameTime));
            }
        }

        Destroy(gameObject);
    }
}
