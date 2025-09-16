using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AnimatedSpriteRenderer : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    public Sprite idleSprite;
    public Sprite[] animationSprites;

    public float animationTime = 0.25f;
    private int animationFrame;

    public bool loop = true;
    public bool idle = true;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        spriteRenderer.enabled = true;
    }

    private void OnDisable()
    {
        spriteRenderer.enabled = false;
    }

    private void Start()
    {
        InvokeRepeating(nameof(NextFrame), animationTime, animationTime);
    }

    private void NextFrame()
    {
        if (animationSprites == null || animationSprites.Length == 0 || spriteRenderer == null)
            return;

        animationFrame++;

        if (loop && animationFrame >= animationSprites.Length)
        {
            animationFrame = 0;
        }

        if (idle)
        {
            spriteRenderer.sprite = idleSprite;
        }
        else if (animationFrame >= 0 && animationFrame < animationSprites.Length)
        {
            spriteRenderer.sprite = animationSprites[animationFrame];
        }
    }

    public void SetDirection(Vector2 direction)//COM dùng
    {
        if (direction.x > 0)
            transform.localScale = new Vector3(1, 1, 1); // quay phải
        else if (direction.x < 0)
            transform.localScale = new Vector3(-1, 1, 1); // quay trái
    }

    public void UpdateAIAnimation(Vector2 moveDir)
    {
        // Nếu không di chuyển
        if (moveDir == Vector2.zero)
        {
            idle = true;
            return;
        }

        idle = false;

        // Ưu tiên theo hướng nào lớn hơn
        if (Mathf.Abs(moveDir.x) > Mathf.Abs(moveDir.y))
        {
            // Trái - phải
            if (moveDir.x > 0)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
            else
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
        }
        else
        {
            // Lên - xuống
            if (moveDir.y > 0)
            {
                // Ví dụ: set màu khác hoặc đổi sprite idle = idleSpriteUp (nếu có)
                // Bạn có thể tạo thêm idleSpriteUp/Down nếu cần
                spriteRenderer.sprite = idleSprite;
            }
            else
            {
                spriteRenderer.sprite = idleSprite;
            }
        }
    }

    public IEnumerator PlayDeathAnimation(Sprite[] frames, float frameTime)
    {
        // Tắt loop khi play death
        loop = false;
        idle = false;

        for (int i = 0; i < frames.Length; i++)
        {
            spriteRenderer.sprite = frames[i];
            yield return new WaitForSeconds(frameTime);
        }
    }

}