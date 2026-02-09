using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;

public class MainMenuController : MonoBehaviour
{
    [Header("Buttons (Assign in Order)")]
    [SerializeField] private Button[] buttons;

    [Header("Intro Animation")]
    [SerializeField] private float animDuration = 0.5f;
    [SerializeField] private float staggerDelay = 0.15f;
    [SerializeField] private Ease animEase = Ease.OutBack;

    [Header("Scenes")]
    [SerializeField] private string gameSceneName = "SampleScene";

    private void Start()
    {
        PlayIntroAnimation();
    }

    // --------------------
    // INTRO ANIMATION
    // --------------------
    private void PlayIntroAnimation()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            Button btn = buttons[i];
            if (btn == null) continue;

            RectTransform rect = btn.GetComponent<RectTransform>();

            // Disable interaction during animation
            btn.interactable = false;

            // Start hidden
            rect.localScale = Vector3.zero;

            rect.DOScale(Vector3.one, animDuration)
                .SetDelay(i * staggerDelay)
                .SetEase(animEase)
                .OnComplete(() =>
                {
                    btn.interactable = true;
                });
        }
    }

    // --------------------
    // BUTTON ACTIONS
    // --------------------
    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenLeaderboard()
    {
        Debug.Log("Leaderboard opened");
        // leaderboardPanel.SetActive(true); ← later
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
