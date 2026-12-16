using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Animates the individual letters of a TextMeshPro text.
//   Pop-in : letters pop in one by one (starts when the text becomes visible)
//   Wave   : letters bob up and down in a wave
//   Shimmer: a bright highlight sweeps across the letters
//   Rainbow: letters cycle through colours
// Put this on any TMP text (a title, a button label...). Uses unscaled time,
// so it also works while the game is paused.
[RequireComponent(typeof(TMP_Text))]
public class AnimatedText : MonoBehaviour
{
    [Header("Pop-in")]
    public bool popIn = true;
    public float popInterval = 0.05f;               // delay between letters
    public float popDuration = 0.35f;
    [Tooltip("Play the pop-in every time the text becomes visible (e.g. when the result screen fades in).")]
    public bool playWhenVisible = true;

    [Header("Wave")]
    public bool wave = true;
    public float waveHeight = 6f;                   // pixels
    public float waveSpeed = 5f;
    public float waveDelay = 0.35f;                 // phase shift per letter

    [Header("Shimmer")]
    public bool shimmer = false;
    public Color shimmerColour = new Color32(255, 235, 130, 255);
    public float shimmerSpeed = 8f;                 // letters per second
    public float shimmerWidth = 3f;                 // letters
    public float shimmerPause = 1.2f;               // seconds between sweeps

    [Header("Rainbow")]
    public bool rainbow = false;
    public float rainbowSpeed = 0.5f;

    TMP_Text text;
    float startTime = -1000f;
    bool wasVisible;
    readonly List<CanvasGroup> groups = new List<CanvasGroup>();

    void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        wasVisible = false;
        if (!playWhenVisible) Replay();
    }

    public void Replay()
    {
        startTime = Time.unscaledTime;
    }

    void LateUpdate()
    {
        if (text == null) return;
        if (playWhenVisible) CheckVisible();

        text.ForceMeshUpdate();
        TMP_TextInfo info = text.textInfo;
        int count = info.characterCount;
        if (count == 0) return;

        float now = Time.unscaledTime;
        float since = now - startTime;

        // position of the shimmer highlight
        float sweepLength = count + shimmerWidth * 2f + shimmerPause * shimmerSpeed;
        float shimmerPos = (now * shimmerSpeed) % sweepLength - shimmerWidth;

        for (int i = 0; i < count; i++)
        {
            TMP_CharacterInfo ch = info.characterInfo[i];
            if (!ch.isVisible) continue;

            int mi = ch.materialReferenceIndex;
            int vi = ch.vertexIndex;
            Vector3[] verts = info.meshInfo[mi].vertices;
            Color32[] cols = info.meshInfo[mi].colors32;

            Vector3 centre = (verts[vi] + verts[vi + 2]) * 0.5f;
            float scale = 1f, alpha = 1f;
            Vector3 offset = Vector3.zero;

            if (popIn)
            {
                float k = Mathf.Clamp01((since - i * popInterval) / popDuration);
                scale = EaseOutBack(k);
                alpha = Mathf.Clamp01(k * 2f);
            }

            if (wave)
                offset.y = Mathf.Sin(now * waveSpeed + i * waveDelay) * waveHeight * alpha;

            Color32 c = cols[vi];
            if (rainbow)
                c = Color.HSVToRGB(Mathf.Repeat(now * rainbowSpeed + i * 0.08f, 1f), 0.65f, 1f);
            if (shimmer)
            {
                float glow = Mathf.Clamp01(1f - Mathf.Abs(i - shimmerPos) / Mathf.Max(0.01f, shimmerWidth));
                c = Color32.Lerp(c, shimmerColour, glow);
            }
            c.a = (byte)(c.a * alpha);

            for (int j = 0; j < 4; j++)
            {
                verts[vi + j] = (verts[vi + j] - centre) * scale + centre + offset;
                cols[vi + j] = c;
            }
        }

        text.UpdateVertexData();
    }

    // Restart the pop-in when the text (or a parent CanvasGroup) goes from hidden to visible.
    void CheckVisible()
    {
        groups.Clear();
        GetComponentsInParent(true, groups);

        float a = 1f;
        foreach (CanvasGroup g in groups)
        {
            a *= g.alpha;
            if (g.ignoreParentGroups) break;
        }

        bool visible = a > 0.05f;
        if (visible && !wasVisible) Replay();
        wasVisible = visible;
    }

    static float EaseOutBack(float x)
    {
        const float c1 = 2.2f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }
}