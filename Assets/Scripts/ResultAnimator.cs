using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Entrance animation + layout fix for the Siren Chase result card.
// Put this on ResultPanel. It works with the existing ResultScreen (no changes needed):
// it waits until the panel starts to fade in, then plays:
//   WIN : title fades in -> subtitle pops -> 3 stars bounce in -> stat boxes pop
//         (TIME LEFT counts up) -> buttons pop
//   LOSE: title fades in -> subtitle pops -> button pops
// Objects are found by name: Card, TitleText, SubtitleText, StatsRow, TimeLeftChip, ButtonsRow.
// Uses unscaled time, so it also runs while the game is paused.
public class ResultAnimator : MonoBehaviour
{
    [Header("Auto-found by name (fill only if your names are different)")]
    public CanvasGroup panelGroup;
    public RectTransform card;
    public TMP_Text titleText;
    public TMP_Text subtitleText;
    public GameObject statsRow;
    public TMP_Text timeLeftChip;
    public RectTransform buttonsRow;

    [Header("Layout fix (fixes the full-screen white card)")]
    public bool fixLayout = true;
    public Vector2 cardSize = new Vector2(760f, 480f);
    public bool applyOverlay = true;
    public Color overlayColour = new Color(0.04f, 0.11f, 0.23f, 0.82f);

    [Header("Stars (win only)")]
    public bool showStars = true;
    [Tooltip("Seconds left needed for 3 stars")] public int threeStarsAt = 40;
    [Tooltip("Seconds left needed for 2 stars (otherwise 1 star)")] public int twoStarsAt = 20;
    public float starSize = 64f;
    public AudioClip starSound;             // optional: plays when each star pops
    [Range(0f, 1f)] public float starVolume = 0.8f;

    [Header("Final screen (all levels)")]
    [Tooltip("If the subtitle says 'Total time left: N', show N in the TIME LEFT chip too (otherwise the chip keeps its editor placeholder).")]
    public bool mirrorTotalFromSubtitle = true;
    [Tooltip("A total covers several levels, so the star thresholds are multiplied by this.")]
    public int levelCount = 2;

    [Header("Timing (seconds)")]
    public float starInterval = 0.22f;
    public float countUpDuration = 0.8f;

    static readonly Color StarGold = new Color32(255, 196, 40, 255);
    static readonly Color StarGrey = new Color32(205, 205, 205, 200);

    class Item
    {
        public RectTransform rt;
        public CanvasGroup cg;
        public float start, dur, pitch = 1f;
        public bool scale, star, earned, sounded;
    }

    readonly List<Item> items = new List<Item>();
    RectTransform starsRow;
    Image[] stars;
    Sprite starSprite;
    AudioSource audioSrc;

    bool played, win, decorOwnsTitleScale, totalMode;
    float t;

    // count-up of the TIME LEFT chip
    string chipPrefix = "", chipSuffix = "";
    int chipTarget = -1;
    float chipStart;

    // ================= setup =================

    void Awake()
    {
        if (panelGroup == null) panelGroup = GetComponent<CanvasGroup>();
        if (card == null) card = FindComponent<RectTransform>("Card");
        if (titleText == null) titleText = FindComponent<TMP_Text>("TitleText");
        if (subtitleText == null) subtitleText = FindComponent<TMP_Text>("SubtitleText");
        if (timeLeftChip == null) timeLeftChip = FindComponent<TMP_Text>("TimeLeftChip");
        if (buttonsRow == null) buttonsRow = FindComponent<RectTransform>("ButtonsRow");
        if (statsRow == null)
        {
            Transform s = FindDeep(transform, "StatsRow");
            if (s != null) statsRow = s.gameObject;
        }

        // ChristmasDecor already bounces / shakes the title, so don't fight it.
        decorOwnsTitleScale = GetComponent<ChristmasDecor>() != null;

        audioSrc = gameObject.AddComponent<AudioSource>();
        audioSrc.playOnAwake = false;
        audioSrc.spatialBlend = 0f;
        audioSrc.ignoreListenerPause = true;

        if (fixLayout) FixLayout();
    }

    void OnDestroy()
    {
        if (starSprite != null)
        {
            Texture2D tex = starSprite.texture;
            Destroy(starSprite);
            if (tex != null) Destroy(tex);
        }
    }

    void FixLayout()
    {
        // ResultPanel fills the whole canvas
        RectTransform self = (RectTransform)transform;
        self.anchorMin = Vector2.zero;
        self.anchorMax = Vector2.one;
        self.offsetMin = Vector2.zero;
        self.offsetMax = Vector2.zero;

        if (applyOverlay)
        {
            Image bg = GetComponent<Image>();
            if (bg != null) bg.color = overlayColour;
        }

        // Card: centred, fixed size
        if (card != null)
        {
            card.anchorMin = card.anchorMax = card.pivot = new Vector2(0.5f, 0.5f);
            card.anchoredPosition = Vector2.zero;
            card.sizeDelta = cardSize;
        }
    }

    // ================= run =================

    void Update()
    {
        if (!played)
        {
            if (panelGroup != null && panelGroup.alpha > 0.01f) Begin();
            return;
        }

        t += Time.unscaledDeltaTime;

        foreach (Item it in items)
        {
            float k = Mathf.Clamp01((t - it.start) / it.dur);
            it.cg.alpha = Mathf.Clamp01(k * 2f);

            if (it.star)
            {
                if (it.earned)
                {
                    float s = EaseOutBack(k, 2.8f);
                    if (k >= 1f) s = 1f + 0.06f * Mathf.Sin(t * 4f + it.pitch * 5f);   // gentle shine
                    it.rt.localScale = Vector3.one * s;
                    it.rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-35f, 0f, k));

                    if (!it.sounded && t >= it.start)
                    {
                        it.sounded = true;
                        PlayStarSound(it.pitch);
                    }
                }
                else
                {
                    it.rt.localScale = Vector3.one * Mathf.Lerp(0.8f, 1f, k);
                }
            }
            else if (it.scale)
            {
                it.rt.localScale = Vector3.one * Mathf.LerpUnclamped(0.6f, 1f, EaseOutBack(k, 1.70158f));
            }
        }

        UpdateCountUp();
    }

    void Begin()
    {
        played = true;
        t = 0f;
        items.Clear();

        win = statsRow != null && statsRow.activeInHierarchy;   // ResultScreen hides the stats on a loss

        if (titleText != null) AddItem(titleText.rectTransform, 0.10f, 0.30f, !decorOwnsTitleScale);
        if (subtitleText != null) AddItem(subtitleText.rectTransform, 0.40f, 0.35f, true);

        if (win)
        {
            MirrorTotal();
            PrepareCountUp();

            if (showStars && card != null) BuildStars(Mathf.Max(0, chipTarget));
            else if (starsRow != null) starsRow.gameObject.SetActive(false);

            if (statsRow != null)
            {
                float s = 1.2f;
                chipStart = s;
                foreach (Transform box in statsRow.transform)
                {
                    if (!box.gameObject.activeSelf) continue;
                    AddItem((RectTransform)box, s, 0.30f, true);
                    s += 0.10f;
                }
            }

            if (buttonsRow != null) AddItem(buttonsRow, 1.6f, 0.35f, true);
        }
        else
        {
            if (starsRow != null) starsRow.gameObject.SetActive(false);
            if (buttonsRow != null) AddItem(buttonsRow, 0.8f, 0.35f, true);
        }
    }

    Item AddItem(RectTransform rt, float start, float dur, bool scale)
    {
        CanvasGroup cg = rt.GetComponent<CanvasGroup>();
        if (cg == null) cg = rt.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        if (scale) rt.localScale = Vector3.one * 0.6f;

        Item it = new Item { rt = rt, cg = cg, start = start, dur = dur, scale = scale };
        items.Add(it);
        return it;
    }

    // ================= count-up =================

    // The final screen shows "Total time left: N" in the subtitle. Copy N into the chip,
    // otherwise the chip keeps its editor placeholder text (for example 23 s).
    void MirrorTotal()
    {
        totalMode = false;
        if (!mirrorTotalFromSubtitle || subtitleText == null || timeLeftChip == null) return;

        Match m = Regex.Match(subtitleText.text, @"total\s+time\s+left\s*:?\s*(\d+)", RegexOptions.IgnoreCase);
        if (!m.Success) return;

        totalMode = true;
        timeLeftChip.text = "TOTAL TIME LEFT: " + m.Groups[1].Value + " s";
    }

    void PrepareCountUp()
    {
        chipTarget = -1;
        if (timeLeftChip == null) return;

        string text = timeLeftChip.text;
        Match m = Regex.Match(text, @"\d+");
        if (!m.Success) return;

        chipPrefix = text.Substring(0, m.Index);
        chipSuffix = text.Substring(m.Index + m.Length);
        chipTarget = int.Parse(m.Value);
        timeLeftChip.text = chipPrefix + "0" + chipSuffix;
    }

    void UpdateCountUp()
    {
        if (!win || timeLeftChip == null || chipTarget < 0) return;

        float k = Mathf.Clamp01((t - chipStart) / countUpDuration);
        float eased = 1f - Mathf.Pow(1f - k, 3f);
        timeLeftChip.text = chipPrefix + Mathf.RoundToInt(chipTarget * eased) + chipSuffix;
    }

    // ================= stars =================

    void BuildStars(int secondsLeft)
    {
        int mult = totalMode ? Mathf.Max(1, levelCount) : 1;      // a total covers several levels
        int earned = secondsLeft >= threeStarsAt * mult ? 3 : (secondsLeft >= twoStarsAt * mult ? 2 : 1);

        if (starsRow == null) CreateStarsRow();
        starsRow.gameObject.SetActive(true);

        for (int i = 0; i < 3; i++)
        {
            bool got = i < earned;
            stars[i].color = got ? StarGold : StarGrey;

            Item it = AddItem(stars[i].rectTransform, 0.6f + i * starInterval, got ? 0.45f : 0.30f, false);
            it.star = true;
            it.earned = got;
            it.pitch = 1f + i * 0.18f;
            if (got) stars[i].rectTransform.localScale = Vector3.zero;
        }
    }

    void CreateStarsRow()
    {
        GameObject go = new GameObject("Stars", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
        starsRow = (RectTransform)go.transform;
        starsRow.SetParent(card, false);
        int index = subtitleText != null ? subtitleText.transform.GetSiblingIndex() + 1 : 1;
        starsRow.SetSiblingIndex(index);                       // title, subtitle, STARS, stats, buttons

        HorizontalLayoutGroup h = go.GetComponent<HorizontalLayoutGroup>();
        h.childAlignment = TextAnchor.MiddleCenter;
        h.spacing = 12f;
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = false;
        h.childForceExpandHeight = false;

        go.GetComponent<LayoutElement>().preferredHeight = starSize + 6f;

        starSprite = MakeStarSprite(96);
        stars = new Image[3];
        for (int i = 0; i < 3; i++)
        {
            GameObject s = new GameObject("Star" + (i + 1), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
            s.transform.SetParent(starsRow, false);

            Image img = s.GetComponent<Image>();
            img.sprite = starSprite;
            img.preserveAspect = true;
            img.raycastTarget = false;

            LayoutElement le = s.GetComponent<LayoutElement>();
            le.preferredWidth = starSize;
            le.preferredHeight = starSize;
            stars[i] = img;
        }
    }

    void PlayStarSound(float pitch)
    {
        if (starSound == null || audioSrc == null) return;
        audioSrc.pitch = pitch;
        audioSrc.PlayOneShot(starSound, starVolume);
    }

    // ================= helpers =================

    static float EaseOutBack(float x, float c1)
    {
        float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }

    T FindComponent<T>(string childName) where T : Component
    {
        Transform tr = FindDeep(transform, childName);
        return tr != null ? tr.GetComponent<T>() : null;
    }

    static Transform FindDeep(Transform root, string name)
    {
        foreach (Transform child in root)
        {
            if (child.name == name) return child;
            Transform found = FindDeep(child, name);
            if (found != null) return found;
        }
        return null;
    }

    // White five-point star, drawn with anti-aliasing (tinted by Image.color).
    static Sprite MakeStarSprite(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float c = size * 0.5f;
        float outer = size * 0.48f;
        float inner = outer * 0.42f;
        Vector2[] poly = new Vector2[10];
        for (int i = 0; i < 10; i++)
        {
            float a = (90f + i * 36f) * Mathf.Deg2Rad;
            float r = (i % 2 == 0) ? outer : inner;
            poly[i] = new Vector2(c + Mathf.Cos(a) * r, c + Mathf.Sin(a) * r);
        }

        Color[] px = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int hit = 0;
                for (int sy = 0; sy < 3; sy++)
                {
                    for (int sx = 0; sx < 3; sx++)
                    {
                        Vector2 p = new Vector2(x + (sx + 0.5f) / 3f, y + (sy + 0.5f) / 3f);
                        if (Inside(poly, p)) hit++;
                    }
                }
                px[y * size + x] = new Color(1f, 1f, 1f, hit / 9f);
            }
        }

        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }

    static bool Inside(Vector2[] poly, Vector2 p)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
        {
            if (((poly[i].y > p.y) != (poly[j].y > p.y)) &&
                (p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x))
            {
                inside = !inside;
            }
        }
        return inside;
    }
}