using UnityEngine;
using TMPro;

public class ScoreUIBinder : MonoBehaviour
{
    private void Start()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.SetScoreText(
                GetComponent<TextMeshProUGUI>()
            );
        }
    }
}
