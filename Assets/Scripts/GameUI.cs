using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    // Call this from the Restart button
    public void RestartLevel()
    {
        // Loads the currently active scene again
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        // Optional safety: reset timescale (in case you paused or slow-mo)
        Time.timeScale = 1f;
    }
}
