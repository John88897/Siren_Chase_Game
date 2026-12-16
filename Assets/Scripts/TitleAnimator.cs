using UnityEngine;

public class TitleAnimator : MonoBehaviour
{
    [Header("Intro drop-in")]
    [SerializeField] private float introDuration = 0.8f;
    [SerializeField] private float dropDistance = 300f;

    [Header("Idle float")]
    [SerializeField] private float floatSpeed = 1.5f;
    [SerializeField] private float floatHeight = 8f;

    [Header("Idle pulse")]
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseAmount = 0.03f;

    private RectTransform rect;
    private Vector2 basePos;
    private Vector3 baseScale;
    private float timer;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        basePos = rect.anchoredPosition;
        baseScale = rect.localScale;
    }

    private void OnEnable()
    {
        timer = 0f;
    }

    private void Update()
    {
        timer += Time.unscaledDeltaTime;

        float t = Mathf.Clamp01(timer / introDuration);
        float eased = EaseOutBack(t);
        float introOffset = (1f - eased) * dropDistance;

        float idle = t >= 1f ? 1f : 0f;
        float floatOffset = Mathf.Sin(Time.unscaledTime * floatSpeed) * floatHeight * idle;
        float pulse = 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount * idle;

        rect.anchoredPosition = basePos + new Vector2(0f, introOffset + floatOffset);
        rect.localScale = baseScale * pulse;
    }

    private float EaseOutBack(float x)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }
}