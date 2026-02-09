using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using System.Collections.Generic;

public class PlayFabLeaderboardManager : MonoBehaviour
{
    public static PlayFabLeaderboardManager Instance;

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

   public void UploadScore(int score, System.Action onUploaded)
{
    var request = new UpdatePlayerStatisticsRequest
    {
        Statistics = new List<StatisticUpdate>
        {
            new StatisticUpdate
            {
                StatisticName = "GlobalScore",
                Value = score
            }
        }
    };

    PlayFabClientAPI.UpdatePlayerStatistics(
        request,
        result =>
        {
            Debug.Log("✅ Score uploaded to PlayFab");
            onUploaded?.Invoke();   // ⭐ WAIT HERE
        },
        error =>
        {
            Debug.LogError("❌ Upload failed: " + error.GenerateErrorReport());
        }
    );
}


public void GetTop10(System.Action<List<PlayerLeaderboardEntry>> callback)
{
    var request = new GetLeaderboardRequest
    {
        StatisticName = "GlobalScore",
        StartPosition = 0,
        MaxResultsCount = 10,
        ProfileConstraints = new PlayerProfileViewConstraints
        {
            ShowDisplayName = true   // ⭐ REQUIRED
        }
    };

    PlayFabClientAPI.GetLeaderboard(
        request,
        result =>
        {
            Debug.Log($"✅ Leaderboard entries: {result.Leaderboard.Count}");
            callback(result.Leaderboard);
        },
        error =>
        {
            Debug.LogError("❌ Leaderboard fetch failed: " + error.GenerateErrorReport());
        }
    );
}
}
