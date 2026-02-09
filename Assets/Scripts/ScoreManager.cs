using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public int liveScore;
    private float levelStartTime;
    private float totalTime;

    private bool finalized;
    private int cachedFinalScore; // ✅ NEW

    [SerializeField] private TMP_Text scoreText;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        StartTimer();
        UpdateUI();
    }

    // ⏱ TIMER
    public void StartTimer()
    {
        levelStartTime = Time.time;
    }

    public void EndTimer()
    {
        totalTime += Time.time - levelStartTime;
    }

    // 🎯 SCORE EVENTS
    public void AddEnemyKill()
    {
        liveScore += 100;
        UpdateUI();
    }

    public void AddEnemyKilled() // kept for compatibility
    {
        AddEnemyKill();
    }

    public void AddBulletFired()
    {
        liveScore = Mathf.Max(0, liveScore - 5);
        UpdateUI();
    }

    public void AddLevelCompleted()
    {
        liveScore += 500;
        UpdateUI();
    }

    // 🔐 FINAL SCORE — CALCULATED ONCE ONLY
    public int GetFinalScoreOnce()
    {
        if (finalized)
            return cachedFinalScore;

        finalized = true;
        cachedFinalScore = CalculateFinalScore();
        return cachedFinalScore;
    }

    // 🧮 SCORE FORMULA
    private int CalculateFinalScore()
    {
        int timeBonus = Mathf.Max(0, 3000 - Mathf.RoundToInt(totalTime * 10f));
        return liveScore + timeBonus;
    }

    // 🔄 RESET
    public void ResetScore()
    {
        liveScore = 0;
        totalTime = 0f;
        finalized = false;
        cachedFinalScore = 0;
        StartTimer();
        UpdateUI();
    }

    // 🖥 UI
    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {liveScore}";
    }

    public void SetScoreText(TMP_Text text)
    {
        scoreText = text;
        UpdateUI();
    }
}
