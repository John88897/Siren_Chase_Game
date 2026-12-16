using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonAnimator : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float hoverScale = 1.1f;
    [SerializeField] private float pressScale = 0.92f;
    [SerializeField] private float smooth = 12f;

    [Header("Idle pulse (for PLAY)")]
    [SerializeField] private bool pulse = false;
    [SerializeField] private float pulseSpeed = 3f;
    [SerializeField] private float pulseAmount = 0.04f;

    private Vector3 baseScale;
    private float target = 1f;
    private bool hovering;

    private void Awake() { baseScale = transform.localScale; }

    private void OnEnable()
    {
        transform.localScale = baseScale;
        target = 1f;
        hovering = false;
    }

    private void Update()
    {
        float idle = (pulse && !hovering)
            ? 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount
            : 1f;

        Vector3 goal = baseScale * target * idle;
        transform.localScale = Vector3.Lerp(
            transform.localScale, goal, Time.unscaledDeltaTime * smooth);
    }

    public void OnPointerEnter(PointerEventData e) { hovering = true; target = hoverScale; }
    public void OnPointerExit(PointerEventData e)  { hovering = false; target = 1f; }
    public void OnPointerDown(PointerEventData e)  { target = pressScale; }
    public void OnPointerUp(PointerEventData e)    { target = hovering ? hoverScale : 1f; }
}