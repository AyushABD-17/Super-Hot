using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHP = 1f;
    [SerializeField] private float destroyDelay = 2f;

    private float hp;
    private bool dead;
    private EnemyAI enemyAI;

    // Reference to End Game UI
    private EndGameUI endGameUI;

    private void Awake()
    {
        hp = maxHP;
        enemyAI = GetComponent<EnemyAI>();

        // Find EndGameUI in scene (only needed for Player)
        endGameUI = FindObjectOfType<EndGameUI>();
    }

    public void TakeDamage(float damage)
    {
        if (dead) return;

        // Player hit reaction
        if (CompareTag("Player"))
        {
            PlayerController pc = GetComponent<PlayerController>();
            if (pc != null)
                pc.PlayHitEffect();
        }

        hp -= damage;

        if (hp <= 0f)
            Die();
    }

private void Die()
{
    dead = true;

    bool isPlayer = CompareTag("Player") ||
                    gameObject.layer == LayerMask.NameToLayer("Player");

    // 🔴 PLAYER DEATH
    if (isPlayer)
    {
        // ⏱ Stop score timer
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.EndTimer();

        // 📊 Show End Game + Upload Score + Leaderboard
        if (endGameUI != null)
            endGameUI.Show(false); // ❌ Player died

        return; // ⛔ IMPORTANT: do NOT run enemy logic
    }

    // 🟢 ENEMY DEATH (unchanged)
    if (enemyAI != null)
        enemyAI.Die();

    Destroy(gameObject, destroyDelay);
}
}
