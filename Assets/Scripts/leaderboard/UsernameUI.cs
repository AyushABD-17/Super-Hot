using UnityEngine;
using TMPro;

public class UsernameUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private GameObject usernamePanel;

    public void OnConfirmUsername()
    {
        string username = usernameInput.text.Trim();

        if (username.Length < 3 || username.Length > 12)
        {
            Debug.Log("Username must be 3–12 characters");
            return;
        }

        // ✅ Correct call
        PlayFabAuthManager.Instance.Login(username);

        usernamePanel.SetActive(false);
    }
}
