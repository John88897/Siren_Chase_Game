using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Chunky, glossy game button (like Fruit Quest): rounded shape, dark outline,
// darker bottom lip, shine strip, drop shadow, outlined bold label.
// Hover = grows and brightens, press = squashes, idle = gentle breathing.
// Put this on a Button (it needs an Image). No sprites needed: the shape is drawn by code.
// The look appears when you press Play.
// NOTE: this script scales the button, so leave the button OUT of Christmas Decor > Pulse Buttons.
[RequireComponent(typeof(Button))]
[RequireComponent(typeof(Image))]
public class ChunkyButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public enum Preset { Green, Blue, Red, Gold, Purple, Custom }

    [Header("Look")]
    public Preset preset = Preset.Green;
    public Color customColour = new Color32(86, 184, 62, 255);
    public bool glossAndShadow = true;

    [Header("Label")]
    public TMP_Text label;                          // found automatically
    public bool styleLabel = true;                  // bold, white, dark outline
    public Color labelColour = Color.white;
    [Range(0f, 1f)] public float labelOutline = 0.25f;

    [Header("Animation")]
    public float hoverScale = 1.07f;
    public float pressScale = 0.93f;
    public float idlePulse = 0.025f;                // gentle breathing (0 = off)
    public float idleSpeed = 3f;
    public float smoothing = 14f;

    static Sprite bodySprite, glossSprite;

    Button button;
    Image image;
    Color baseColour;
    Vector3 baseScale = Vector3.one;
    bool hover, pressed;
    float current = 1f, tintNow, phase;

    void Awake()
    {
        button = GetComponent<Button>();
        image = GetComponent<Image>();
        if (label == null) label = GetComponentInChildren<TMP_Text>(true);

        baseColour = GetColour();
        phase = (GetInstanceID() & 0xFF) * 0.1f;

        EnsureSprites();

        button.transition = Selectable.Transition.None;      // we tint it ourselves
        image.sprite = bodySprite;
        image.type = Image.Type.Sliced;
        image.color = baseColour;

        if (glossAndShadow) AddGlossAndShadow();
        if (styleLabel) StyleLabel();
    }

    void OnEnable()
    {
        baseScale = transform.localScale;
    }

    void OnDisable()
    {
        transform.localScale = baseScale;
        hover = pressed = false;
        current = 1f;
    }

    // ================= animation =================

    void Update()
    {
        float dt = Time.unscaledDeltaTime;                   // works while the game is paused
        float k = 1f - Mathf.Exp(-smoothing * dt);

        float target = pressed ? pressScale : (hover ? hoverScale : 1f);
        current = Mathf.Lerp(current, target, k);

        float pulse = (hover || pressed) ? 0f : idlePulse * Mathf.Sin(Time.unscaledTime * idleSpeed + phase);
        transform.localScale = baseScale * (current * (1f + pulse));

        float tint = pressed ? -0.15f : (hover ? 0.18f : 0f);
        tintNow = Mathf.Lerp(tintNow, tint, k);
        image.color = tintNow >= 0f
            ? Color.Lerp(baseColour, Color.white, tintNow)
            : Color.Lerp(baseColour, Color.black, -tintNow);
    }

    public void OnPointerEnter(PointerEventData e) { hover = true; }
    public void OnPointerExit(PointerEventData e) { hover = false; pressed = false; }
    public void OnPointerDown(PointerEventData e) { pressed = true; }
    public void OnPointerUp(PointerEventData e) { pressed = false; }

    // ================= setup =================

    Color GetColour()
    {
        switch (preset)
        {
            case Preset.Green: return new Color32(86, 184, 62, 255);
            case Preset.Blue: return new Color32(43, 127, 219, 255);
            case Preset.Red: return new Color32(217, 54, 74, 255);
            case Preset.Gold: return new Color32(245, 176, 38, 255);
            case Preset.Purple: return new Color32(150, 80, 200, 255);
            default: return customColour;
        }
    }

    void StyleLabel()
    {
        if (label == null) return;
        label.fontStyle |= FontStyles.Bold;
        label.color = labelColour;
        label.outlineWidth = labelOutline;                    // makes its own material copy, other texts stay unchanged
        label.outlineColor = (Color32)Color.Lerp(baseColour, Color.black, 0.7f);
    }

    void AddGlossAndShadow()
    {
        GameObject g = new GameObject("Gloss", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform rt = (RectTransform)g.transform;
        rt.SetParent(transform, false);
        rt.SetAsFirstSibling();                               // behind the label
        rt.anchorMin = new Vector2(0.05f, 0.5f);
        rt.anchorMax = new Vector2(0.95f, 0.93f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image gi = g.GetComponent<Image>();
        gi.sprite = glossSprite;
        gi.type = Image.Type.Sliced;
        gi.color = new Color(1f, 1f, 1f, 0.22f);
        gi.raycastTarget = false;

        if (GetComponent<Shadow>() == null)
        {
            Shadow sh = gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.35f);
            sh.effectDistance = new Vector2(0f, -5f);
        }
    }

    // ================= sprites =================

    static void EnsureSprites()
    {
        if (bodySprite == null) bodySprite = MakeRounded(96, 30f, 32, true);
        if (glossSprite == null) glossSprite = MakeRounded(48, 16f, 16, false);
    }

    // Rounded rectangle, 9-sliced. shaded = outline ring, bottom lip and top-to-bottom gradient
    // (grayscale, so Image.color tints it).
    static Sprite MakeRounded(int size, float radius, int border, bool shaded)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float half = size * 0.5f;
        Color[] px = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // signed distance to the rounded rectangle (negative = inside)
                float qx = Mathf.Abs(x + 0.5f - half) - (half - radius);
                float qy = Mathf.Abs(y + 0.5f - half) - (half - radius);
                float outside = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude;
                float d = outside + Mathf.Min(Mathf.Max(qx, qy), 0f) - radius;
                float a = Mathf.Clamp01(0.5f - d);

                float v = 1f;
                if (shaded)
                {
                    float grad = Mathf.Lerp(0.82f, 1f, Mathf.InverseLerp(16f, size - 4f, y));
                    float lipMix = Mathf.Clamp01((y - 14f) / 3f);
                    float inner = Mathf.Lerp(0.62f, grad, lipMix);        // darker bottom lip
                    float ring = Mathf.Clamp01(d + 4.5f);                 // dark outline, 4 px
                    v = Mathf.Lerp(inner, 0.30f, ring);
                }

                px[y * size + x] = new Color(v, v, v, a);
            }
        }

        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f,
                             0, SpriteMeshType.FullRect, new Vector4(border, border, border, border));
    }
}