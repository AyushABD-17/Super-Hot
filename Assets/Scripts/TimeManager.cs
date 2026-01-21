using UnityEngine;

/// <summary>
/// SUPERHOT-style time controller.
/// Time runs fast when player moves/looks, slow when idle.
/// Smooth transitions using Mathf.Lerp.
/// Also scales Time.fixedDeltaTime to keep physics stable.
/// </summary>
public class TimeManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController player;
    // [SerializeField] private PlayerController_Mobile player; // assign in Inspector

    [Header("Time Settings")]
    [SerializeField] private float activeTimeScale = 1.0f;
    [SerializeField] private float idleTimeScale = 0.05f;

    [Tooltip("How fast timeScale blends toward target. Higher = snappier.")]
    [SerializeField] private float lerpSpeed = 6f;

    // Store Unity's default fixed timestep so we can scale it properly.
    private float defaultFixedDeltaTime;

    private void Awake()
    {
        defaultFixedDeltaTime = Time.fixedDeltaTime;
    }

    private void Update()
    {
        if (player == null) return;

        float target = player.IsPlayerActive() ? activeTimeScale : idleTimeScale;

        // Use unscaledDeltaTime so smoothing doesn't become extremely slow
        // when timeScale is near zero.
        float t = 1f - Mathf.Exp(-lerpSpeed * Time.unscaledDeltaTime);
        Time.timeScale = Mathf.Lerp(Time.timeScale, target, t);

        // Keep physics consistent as timeScale changes.
        Time.fixedDeltaTime = defaultFixedDeltaTime * Time.timeScale;
    }
}
