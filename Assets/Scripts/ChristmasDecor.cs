using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Christmas decoration + 2D animation for the Siren Chase result screen.
//  - falling snow behind the card
//  - a garland of twinkling lights on the top edge of the card
//  - WIN : colourful lights, confetti poppers, bouncing title
//  - LOSE: red/blue police-siren lights, title shakes
//  - pulsing buttons
//  - optional flying sleigh / Santa that plays your own sprite frames
// Everything is drawn from code (no extra art needed) and uses unscaled time,
// so it keeps animating while the game is paused (Time.timeScale = 0).
// Put this on ResultPanel. ResultScreen calls Play(true/false) for you.
public class ChristmasDecor : MonoBehaviour
{
    [Header("Connect")]
    public CanvasGroup panelGroup;          // CanvasGroup on ResultPanel (only used for the preview menu)
    public RectTransform card;              // the Card
    public TMP_Text titleText;              // TitleText
    public Button[] pulseButtons;           // PrimaryButton, MainMenuButton

    [Header("Snow")]
    public int snowCount = 70;
    public Vector2 snowSpeed = new Vector2(40f, 120f);   // slowest .. fastest (pixels/second)
    public Vector2 snowSize = new Vector2(6f, 18f);      // smallest .. biggest flake

    [Header("Garland lights (top edge of the card)")]
    public int bulbCount = 14;
    public float bulbSize = 22f;
    public float garlandSag = 26f;          // how far the middle of the garland hangs down
    public float garlandInset = 28f;        // gap from the left/right edge of the card

    [Header("Confetti (win only)")]
    public int confettiCount = 90;

    [Header("Optional: flying sleigh / Santa (your own sprites)")]
    public Image flyer;                     // an Image under ResultPanel. Leave empty to skip.
    public Sprite[] flyerFrames;            // frames of the animation (2 or more = animated)
    public float flyerFps = 8f;
    [Range(0f, 0.5f)] public float flyerHeight = 0.38f;  // 0 = middle of screen, 0.5 = top edge
    public float flyerDuration = 7f;        // seconds to cross the screen
    public float flyerPause = 2f;           // wait before the next flight

    [Header("Options")]
    [Tooltip("Tick ONLY on the Final Result scene, where the decoration should start by itself.")]
    public bool playOnStart = false;
    public bool startAsWin = true;

    // ---------- colours ----------
    static readonly Color Red = new Color32(230, 45, 60, 255);
    static readonly Color Green = new Color32(60, 200, 90, 255);
    static readonly Color Gold = new Color32(255, 200, 50, 255);
    static readonly Color Blue = new Color32(70, 150, 255, 255);
    static readonly Color PoliceBlue = new Color32(40, 100, 255, 255);
    static readonly Color Wire = new Color32(25, 90, 55, 255);
    static readonly Color[] Palette = { Red, Green, Gold, Blue };

    // ---------- internals ----------
    class Flake { public RectTransform rt; public Image img; public float x0, y, speed, sway, freq, phase; }
    class Piece { public RectTransform rt; public Image img; public Vector2 pos, vel; public float rot, spin, life, maxLife, delay; }
    class Bulb { public Image core, glow; public float phase; public Color colour; }

    RectTransform panel, snowLayer, confettiLayer, lightsLayer;
    readonly List<Flake> flakes = new List<Flake>();
    readonly List<Piece> pieces = new List<Piece>();
    readonly List<Bulb> bulbs = new List<Bulb>();
    Sprite snowSprite, glowSprite, discSprite, squareSprite;
    bool lightsBuilt, active, win;
    float t, flyTimer;

    // ================= setup =================

    void Awake()
    {
        if (panelGroup == null) panelGroup = GetComponent<CanvasGroup>();
        panel = (RectTransform)transform;

        snowSprite = MakeDisc(64, 2.5f, 1f);        // soft-edged dot
        glowSprite = MakeDisc(64, 1f, 2f);          // blurry glow
        discSprite = MakeDisc(64, 16f, 1f);         // hard circle
        squareSprite = MakeSquare();

        snowLayer = MakeLayer("SnowLayer", panel);
        snowLayer.SetAsFirstSibling();              // behind the card
        confettiLayer = MakeLayer("ConfettiLayer", panel);
        confettiLayer.SetAsLastSibling();           // in front of the card

        BuildSnow();
        BuildConfetti();

        if (flyer != null)
        {
            flyer.rectTransform.anchorMin = flyer.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            flyer.raycastTarget = false;
            flyer.preserveAspect = true;
            flyer.enabled = false;
        }
    }

    void Start()
    {
        if (playOnStart) Play(startAsWin);
    }

    void OnDestroy()
    {
        DestroySprite(snowSprite); DestroySprite(glowSprite);
        DestroySprite(discSprite); DestroySprite(squareSprite);
    }

    // ================= public =================

    // Called by ResultScreen when the screen opens.
    public void Play(bool isWin)
    {
        win = isWin;
        t = 0f;
        flyTimer = 0f;

        BuildLights();
        ScatterSnow();
        if (isWin) StartConfetti();
        active = true;
    }

    [ContextMenu("Preview WIN screen")]
    void PreviewWin() { Preview(true); }

    [ContextMenu("Preview LOSE screen")]
    void PreviewLose() { Preview(false); }

    void Preview(bool isWin)
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("Press Play first, then use this menu.");
            return;
        }
        if (panelGroup != null)
        {
            panelGroup.alpha = 1f;
            panelGroup.interactable = true;
            panelGroup.blocksRaycasts = true;
        }
        Play(isWin);
    }

    // ================= build =================

    void BuildSnow()
    {
        for (int i = 0; i < snowCount; i++)
        {
            float size = Random.Range(snowSize.x, snowSize.y);
            Image img = MakeImage("Flake", snowLayer, snowSprite, new Vector2(size, size));
            img.color = new Color(1f, 1f, 1f, Random.Range(0.45f, 0.95f));
            img.enabled = false;

            flakes.Add(new Flake
            {
                rt = img.rectTransform,
                img = img,
                speed = Mathf.Lerp(snowSpeed.x, snowSpeed.y, Mathf.InverseLerp(snowSize.x, snowSize.y, size)),
                sway = Random.Range(10f, 40f),
                freq = Random.Range(0.6f, 1.6f),
                phase = Random.Range(0f, 6.28f)
            });
        }
    }

    void ScatterSnow()
    {
        Rect a = panel.rect;
        foreach (Flake f in flakes)
        {
            f.x0 = Random.Range(-a.width * 0.5f, a.width * 0.5f);
            f.y = Random.Range(-a.height * 0.5f, a.height * 0.5f);
            f.img.enabled = true;
        }
    }

    void BuildConfetti()
    {
        Color[] colours = { Red, Green, Gold, Blue, Color.white };
        for (int i = 0; i < confettiCount; i++)
        {
            Image img = MakeImage("Confetti", confettiLayer, squareSprite, new Vector2(10f, 16f));
            img.color = colours[Random.Range(0, colours.Length)];
            img.enabled = false;
            pieces.Add(new Piece { rt = img.rectTransform, img = img });
        }
    }

    void StartConfetti()
    {
        if (card == null) return;
        Vector2 c = confettiLayer.InverseTransformPoint(card.position);
        float halfW = card.rect.width * 0.5f;
        float halfH = card.rect.height * 0.5f;

        for (int i = 0; i < pieces.Count; i++)
        {
            Piece p = pieces[i];
            float side = (i % 2 == 0) ? -1f : 1f;                 // two poppers: bottom-left and bottom-right
            p.pos = c + new Vector2(side * halfW * 0.9f, -halfH * 0.8f);
            p.vel = new Vector2(-side * Random.Range(150f, 450f), Random.Range(550f, 1150f));
            p.rot = Random.Range(0f, 360f);
            p.spin = Random.Range(-400f, 400f);
            p.maxLife = p.life = Random.Range(2.2f, 3.6f);
            p.delay = Random.Range(0f, 0.4f);
            p.img.enabled = false;
        }
    }

    void BuildLights()
    {
        if (lightsBuilt || card == null) return;
        lightsBuilt = true;
        Canvas.ForceUpdateCanvases();

        GameObject go = new GameObject("GarlandLights", typeof(RectTransform), typeof(LayoutElement));
        go.GetComponent<LayoutElement>().ignoreLayout = true;   // keep the Card's layout group out of it
        lightsLayer = (RectTransform)go.transform;
        lightsLayer.SetParent(card, false);
        lightsLayer.anchorMin = lightsLayer.anchorMax = new Vector2(0.5f, 0.5f);
        lightsLayer.sizeDelta = Vector2.zero;
        lightsLayer.SetAsLastSibling();

        // wire
        int segments = Mathf.Max(1, bulbCount - 1);
        for (int i = 0; i < segments * 5; i++)
        {
            float u = i / (float)(segments * 5);
            Image dot = MakeImage("Wire", lightsLayer, discSprite, new Vector2(4f, 4f));
            dot.color = Wire;
            dot.rectTransform.anchoredPosition = GarlandPoint(u);
        }

        // bulbs
        for (int i = 0; i < bulbCount; i++)
        {
            float u = bulbCount > 1 ? i / (float)(bulbCount - 1) : 0.5f;
            Vector2 pos = GarlandPoint(u);

            Image glow = MakeImage("Glow", lightsLayer, glowSprite, new Vector2(bulbSize * 2.4f, bulbSize * 2.4f));
            Image core = MakeImage("Bulb", lightsLayer, discSprite, new Vector2(bulbSize, bulbSize));
            glow.rectTransform.anchoredPosition = pos;
            core.rectTransform.anchoredPosition = pos;

            bulbs.Add(new Bulb { core = core, glow = glow, phase = i * 0.9f, colour = Palette[i % Palette.Length] });
        }
    }

    // Point on the hanging garland, u = 0 (left) .. 1 (right), relative to the card centre.
    Vector2 GarlandPoint(float u)
    {
        float w = card.rect.width;
        float top = card.rect.height * 0.5f - 8f;
        float x = Mathf.Lerp(-w * 0.5f + garlandInset, w * 0.5f - garlandInset, u);
        float y = top - garlandSag * 4f * u * (1f - u);
        return new Vector2(x, y);
    }

    // ================= update =================

    void Update()
    {
        if (!active) return;

        float dt = Time.unscaledDeltaTime;
        t += dt;
        Rect area = panel.rect;

        UpdateSnow(dt, area);
        UpdateBulbs();
        UpdateTitle();
        UpdateButtons();
        UpdateConfetti(dt);
        UpdateFlyer(dt, area);
    }

    void UpdateSnow(float dt, Rect area)
    {
        float bottom = -area.height * 0.5f - 20f;
        float topEdge = area.height * 0.5f + 20f;

        foreach (Flake f in flakes)
        {
            f.y -= f.speed * dt;
            if (f.y < bottom)
            {
                f.y = topEdge;
                f.x0 = Random.Range(-area.width * 0.5f, area.width * 0.5f);
            }
            f.rt.anchoredPosition = new Vector2(f.x0 + Mathf.Sin(t * f.freq + f.phase) * f.sway, f.y);
        }
    }

    void UpdateBulbs()
    {
        for (int i = 0; i < bulbs.Count; i++)
        {
            Bulb b = bulbs[i];
            Color c;
            float a;

            if (win)
            {
                c = b.colour;                                           // Christmas colours, twinkling
                a = 0.55f + 0.45f * Mathf.Sin(t * 4f + b.phase);
            }
            else
            {
                bool left = i < bulbs.Count / 2;                        // police siren: red | blue
                bool on = (((int)(t * 4f)) & 1) == 0;
                bool lit = left ? on : !on;
                c = left ? Red : PoliceBlue;
                a = lit ? 1f : 0.15f;
            }

            b.core.color = new Color(c.r, c.g, c.b, a);
            b.glow.color = new Color(c.r, c.g, c.b, a * 0.45f);
        }
    }

    void UpdateTitle()
    {
        if (titleText == null) return;

        float s = 1f + 0.04f * Mathf.Sin(t * 3f);
        float rot = Mathf.Sin(t * 2f) * (win ? 2f : 0.8f);

        if (win && t < 0.5f) s += Mathf.Sin(t / 0.5f * Mathf.PI) * 0.25f;          // pop-in bounce
        if (!win && t < 0.6f) rot += Mathf.Sin(t * 60f) * 6f * (1f - t / 0.6f);    // shake

        RectTransform rt = titleText.rectTransform;
        rt.localScale = Vector3.one * s;
        rt.localRotation = Quaternion.Euler(0f, 0f, rot);
    }

    void UpdateButtons()
    {
        if (pulseButtons == null) return;
        for (int i = 0; i < pulseButtons.Length; i++)
        {
            if (pulseButtons[i] == null) continue;
            float s = 1f + 0.04f * Mathf.Sin(t * 4f + i * 1.5f);
            pulseButtons[i].transform.localScale = Vector3.one * s;
        }
    }

    void UpdateConfetti(float dt)
    {
        foreach (Piece p in pieces)
        {
            if (p.life <= 0f) continue;

            if (p.delay > 0f)
            {
                p.delay -= dt;
                if (p.delay > 0f) continue;
                p.img.enabled = true;
            }

            p.life -= dt;
            if (p.life <= 0f) { p.img.enabled = false; continue; }

            p.vel.y -= 1100f * dt;                      // gravity
            p.vel.x *= 1f - 0.8f * dt;                  // air drag
            p.pos += p.vel * dt;
            p.rot += p.spin * dt;

            p.rt.anchoredPosition = p.pos;
            p.rt.localRotation = Quaternion.Euler(0f, 0f, p.rot);
            float flutter = Mathf.Abs(Mathf.Cos(t * 8f + p.spin));
            p.rt.localScale = new Vector3(1f, 0.3f + 0.7f * flutter, 1f);

            Color c = p.img.color;
            c.a = Mathf.Clamp01(p.life / 0.5f);         // fade out in the last 0.5 s
            p.img.color = c;
        }
    }

    void UpdateFlyer(float dt, Rect area)
    {
        if (flyer == null) return;

        flyTimer += dt;
        float cycle = flyerDuration + flyerPause;
        float local = flyTimer % cycle;

        if (local >= flyerDuration)
        {
            flyer.enabled = false;
            return;
        }

        flyer.enabled = true;
        float k = local / flyerDuration;
        float size = flyer.rectTransform.rect.width;
        float x = Mathf.Lerp(-area.width * 0.5f - size, area.width * 0.5f + size, k);
        float y = area.height * flyerHeight + Mathf.Sin(k * Mathf.PI * 6f) * 18f;   // gentle bobbing
        flyer.rectTransform.anchoredPosition = new Vector2(x, y);

        if (flyerFrames != null && flyerFrames.Length > 1)
            flyer.sprite = flyerFrames[(int)(t * flyerFps) % flyerFrames.Length];
    }

    // ================= helpers =================

    static RectTransform MakeLayer(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        RectTransform rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return rt;
    }

    static Image MakeImage(string name, Transform parent, Sprite sprite, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;

        Image img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;                       // never block the buttons
        return img;
    }

    // White disc. edge = how sharp the rim is, power = falloff (2 = blurry glow).
    static Sprite MakeDisc(int size, float edge, float power)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float r = size * 0.5f;
        Color[] px = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r)) / r;
                float a = Mathf.Pow(Mathf.Clamp01((1f - d) * edge), power);
                px[y * size + x] = new Color(1f, 1f, 1f, a);
            }
        }
        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }

    static Sprite MakeSquare()
    {
        Texture2D tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        Color[] px = new Color[16];
        for (int i = 0; i < px.Length; i++) px[i] = Color.white;
        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 100f);
    }

    static void DestroySprite(Sprite s)
    {
        if (s == null) return;
        Texture2D tex = s.texture;
        Destroy(s);
        if (tex != null) Destroy(tex);
    }
}