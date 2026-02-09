using UnityEngine;

public class CrosshairController : MonoBehaviour
{
    [Header("Parts")]
    public RectTransform up;
    public RectTransform down;
    public RectTransform left;
    public RectTransform right;

    [Header("Spread")]
    public float idleGap = 10f;
    public float moveGap = 18f;
    public float lerpSpeed = 12f;

    [Header("Read Player")]
    public PlayerController player;

    private float currentGap;

    void Start()
    {
        currentGap = idleGap;
        ApplyGap(currentGap);
    }

    void Update()
    {
        if (player == null) return;

        // If player active -> slightly larger crosshair
        float targetGap = player.IsPlayerActive() ? moveGap : idleGap;

        // Use unscaled time so it looks smooth in slow-mo
        float t = 1f - Mathf.Exp(-lerpSpeed * Time.unscaledDeltaTime);
        currentGap = Mathf.Lerp(currentGap, targetGap, t);

        ApplyGap(currentGap);
    }

    void ApplyGap(float gap)
    {
        if (up) up.anchoredPosition = new Vector2(0, gap);
        if (down) down.anchoredPosition = new Vector2(0, -gap);
        if (left) left.anchoredPosition = new Vector2(-gap, 0);
        if (right) right.anchoredPosition = new Vector2(gap, 0);
    }
}
