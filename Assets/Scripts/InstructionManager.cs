using UnityEngine;
using TMPro;

public class InstructionManager : MonoBehaviour
{
    public static InstructionManager Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text instructionText;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        panel.SetActive(false);
    }

    public void ShowInstruction(string message)
    {
        instructionText.text = message;
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Continue()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
    }
}
