using UnityEngine;
using System.Collections.Generic;

public class LevelController : MonoBehaviour
{
    [Header("Next Level Guide")]
    [SerializeField] private GameObject pathIndicator;

    [Header("Level Settings")]
    [SerializeField] private bool isFinalLevel = false; // ⭐ STEP 6 FLAG

    private List<EnemyAI> enemies = new List<EnemyAI>();
    private int aliveEnemies;

    [SerializeField] private GameObject exitDoor;

    private void Awake()
    {
        enemies.AddRange(GetComponentsInChildren<EnemyAI>());
        aliveEnemies = enemies.Count;

        if (exitDoor != null)
            exitDoor.SetActive(false);
    }

    public void OnEnemyKilled()
    {
        aliveEnemies--;

        if (aliveEnemies <= 0)
        {
            ScoreManager.Instance.AddLevelCompleted();
            CompleteLevel();
        }
    }

    private void CompleteLevel()
    {
        Debug.Log($"{name} COMPLETED");

        // 🏆 FINAL LEVEL → END GAME
        if (isFinalLevel)
        {
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.EndTimer();

            FindObjectOfType<EndGameUI>().Show(true); // ✅ WIN
            return;
        }

        // ➡ NORMAL LEVEL
        if (exitDoor != null)
            exitDoor.SetActive(true);

        if (pathIndicator != null)
            pathIndicator.SetActive(true);
    }
}
