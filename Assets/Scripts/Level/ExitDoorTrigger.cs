using UnityEngine;

public class ExitDoorTrigger : MonoBehaviour
{
    [SerializeField] private LevelManager levelManager;

    private void OnTriggerEnter(Collider other)
    {
        // Debug.Log("EXIT DOOR TRIGGERED BY: " + other.name);

        if (!other.CompareTag("Player")) return;

        if (levelManager == null)
        {
            // Debug.LogError("LEVEL MANAGER IS NULL ON EXIT DOOR");
            return;
        }

        // Debug.Log("CALLING GoToNextLevel()");
        levelManager.GoToNextLevel();
    }
}
