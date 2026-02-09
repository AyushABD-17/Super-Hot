using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;

public class PlayFabAuthManager : MonoBehaviour
{
    public static PlayFabAuthManager Instance;

    private const string CUSTOM_ID_KEY = "PLAYFAB_CUSTOM_ID";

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

    public void Login(string username)
    {
        string customId;

        if (PlayerPrefs.HasKey(CUSTOM_ID_KEY))
            customId = PlayerPrefs.GetString(CUSTOM_ID_KEY);
        else
        {
            customId = System.Guid.NewGuid().ToString();
            PlayerPrefs.SetString(CUSTOM_ID_KEY, customId);
        }

        var request = new LoginWithCustomIDRequest
        {
            CustomId = customId,
            CreateAccount = true
        };

        PlayFabClientAPI.LoginWithCustomID(
            request,
            result =>
            {
                Debug.Log("PlayFab Login Success");
                SetDisplayName(username);
            },
            error => Debug.LogError(error.GenerateErrorReport())
        );
    }

    private void SetDisplayName(string username)
    {
        var request = new UpdateUserTitleDisplayNameRequest
        {
            DisplayName = username
        };

        PlayFabClientAPI.UpdateUserTitleDisplayName(
            request,
            result => Debug.Log("Display name set"),
            error => Debug.LogError(error.GenerateErrorReport())
        );
    }
}
