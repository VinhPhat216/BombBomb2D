using UnityEngine;
using System.Collections;

public class PlayerState : MonoBehaviour
{
    [SerializeField] private PlayerController controller;

    [Header("State")]
    public int currentHealth = 2;
    public int maxHealth = 5;

    [Header("Coins")]
    public int coins = 0;

    [Header("Skills")]
    public bool canKickBomb = false;

    private bool isInvincible = false;
    [SerializeField] private float invincibilityDuration = 1f;//khi trúng bomb ,miễn sát thương từ bomb trong 1s

    private void Awake()
    {
        if (controller == null)
            controller = GetComponent<PlayerController>();
    }

    public void AddCoin(int amount)
    {
        coins += amount;
    }

    public void AddHealth(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
    }

    public void TakeDamageExplosion(int amount)
    {
        if (isInvincible) return;

        currentHealth = Mathf.Clamp(currentHealth - amount, 0, maxHealth);

        if (currentHealth <= 0)
        {
            controller.DeathSequence();
        }
        else
        {
            StartCoroutine(InvincibilityFrames());
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            controller.DeathSequence();
        }
    }

    public void AddSpeed(float amount)
    {
        controller.moveSpeed += amount;
    }

    private IEnumerator InvincibilityFrames()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibilityDuration);
        isInvincible = false;
    }
}
