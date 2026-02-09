using UnityEngine;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private List<LevelController> levels;
    [SerializeField] private EndGameUI endGameUI;
    private int currentLevel = 0;

    private void Start()
    {
        Debug.Log(levels.Count);

        for (int i = 0; i < levels.Count; i++)
            levels[i].gameObject.SetActive(i == 0);

        currentLevel = 0;
    }

    public void GoToNextLevel()
    {
        Debug.Log("GoToNextLevel() called");

        // 🔴 GAME FINISHED
       if (currentLevel + 1 >= levels.Count)
{
    endGameUI.Show(true);
    return;
}


        // 🔁 NORMAL LEVEL PROGRESSION
        levels[currentLevel].gameObject.SetActive(false);
        currentLevel++;

        levels[currentLevel].gameObject.SetActive(true);
    }
}
