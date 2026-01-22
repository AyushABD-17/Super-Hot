using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHP = 100f;
    [SerializeField] private float destroyDelay = 2.0f; // set to death animation length

    private float hp;
    private bool dead;

    private EnemyAI enemyAI;

    private void Awake()
    {
        hp = maxHP;
        enemyAI = GetComponent<EnemyAI>();
    }

    public void TakeDamage(float dmg)
    {
        if (dead) return;

        hp -= dmg;
        if (hp <= 0f)
        {
            dead = true;

            if (enemyAI != null)
                enemyAI.Die();

            Destroy(gameObject, destroyDelay);
        }
    }
}
