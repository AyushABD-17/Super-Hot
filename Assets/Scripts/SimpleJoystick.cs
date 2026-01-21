using UnityEngine;
using UnityEngine.EventSystems;

public class SimpleJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("UI")]
    [SerializeField] private RectTransform bg;
    [SerializeField] private RectTransform handle;

    [Header("Tuning")]
    [SerializeField] private float handleRange = 60f; // pixels

    public Vector2 InputVector { get; private set; }

    private Canvas canvas;
    private Camera uiCam;

    private void Awake()
    {
        canvas = GetComponentInParent<Canvas>();
        uiCam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        if (bg == null) bg = (RectTransform)transform;
        InputVector = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
    }

    public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(bg, eventData.position, uiCam, out pos);

        // Convert to -1..1 range
        Vector2 normalized = pos / handleRange;
        InputVector = Vector2.ClampMagnitude(normalized, 1f);

        handle.anchoredPosition = InputVector * handleRange;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        InputVector = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
    }
}
