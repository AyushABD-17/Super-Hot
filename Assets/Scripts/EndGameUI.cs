using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameUI : MonoBehaviour
{
    [SerializeField] private GameObject endGamePanel;
    [SerializeField] private TMP_Text gameOverText;
    [SerializeField] private EndGameLeaderboardUI leaderboardUI;


    private void Awake()
    {
        endGamePanel.SetActive(false);
    }

    // 🚨 SINGLE ENTRY POINT
   public void Show(bool allLevelsCompleted)
{
    gameOverText.text = allLevelsCompleted
        ? "ALL LEVELS COMPLETED"
        : "GAME OVER";

    endGamePanel.SetActive(true);

    // ⏳ delay pause so UI + leaderboard can build
    Invoke(nameof(PauseGame), 0.05f);

    Cursor.lockState = CursorLockMode.None;
    Cursor.visible = true;

    int finalScore = ScoreManager.Instance.GetFinalScoreOnce();

    PlayFabLeaderboardManager.Instance.UploadScore(
        finalScore,
        () =>
        {
            leaderboardUI.ShowLeaderboard(); // ONLY place
        }
    );
}

private void PauseGame()
{
    Time.timeScale = 0f;
}

    public void PlayAgain()
    {
        ResetState();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quit()
    {
        ResetState();
        SceneManager.LoadScene(0);
    }

    private void ResetState()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        ScoreManager.Instance.ResetScore();
    }
}
