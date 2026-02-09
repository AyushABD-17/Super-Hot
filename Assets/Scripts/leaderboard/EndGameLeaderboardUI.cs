using UnityEngine;
using TMPro;
using System.Collections.Generic;
using PlayFab.ClientModels;

public class EndGameLeaderboardUI : MonoBehaviour
{
    [SerializeField] private Transform rowsParent;
    [SerializeField] private GameObject rowPrefab;

    public void ShowLeaderboard()
    {
        PlayFabLeaderboardManager.Instance.GetTop10(OnLoaded);
    }

    private void OnLoaded(List<PlayerLeaderboardEntry> entries)
    {
        Debug.Log("Leaderboard loaded count = " + entries.Count);
        foreach (Transform child in rowsParent)
            Destroy(child.gameObject);

        foreach (var e in entries)
        {
            GameObject row = Instantiate(rowPrefab, rowsParent);

            row.transform.Find("RankText").GetComponent<TMP_Text>().text =
                (e.Position + 1).ToString();

            row.transform.Find("UsernameText").GetComponent<TMP_Text>().text =
                string.IsNullOrEmpty(e.DisplayName) ? "Guest" : e.DisplayName;

            row.transform.Find("ScoreText").GetComponent<TMP_Text>().text =
                e.StatValue.ToString();
        }
    }
}
