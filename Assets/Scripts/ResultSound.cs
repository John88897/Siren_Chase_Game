using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Sound for the Siren Chase result screen.
//  - win jingle + optional Christmas music loop
//  - lose sting (busted / time's up)
//  - button click and hover sounds
// Leave any clip empty to skip it. Put this on ResultPanel.
// ResultScreen calls PlayWin() / PlayLose() for you.
public class ResultSound : MonoBehaviour
{
    [Header("Clips (leave any empty to skip it)")]
    public AudioClip winJingle;             // short happy sound when you win
    public AudioClip loseSting;             // short sad / siren sound when you lose
    public AudioClip clickSound;            // button click
    public AudioClip hoverSound;            // optional: mouse over a button
    public AudioClip backgroundLoop;        // optional: Christmas music loop (win screen)

    [Header("Buttons that get click / hover sounds")]
    public Button[] buttons;                // PrimaryButton, MainMenuButton

    [Header("Volume")]
    [Range(0f, 1f)] public float sfxVolume = 1f;
    [Range(0f, 1f)] public float musicVolume = 0.4f;

    [Header("Options")]
    [Tooltip("Pauses the car engines and other game sounds while the result screen is open.")]
    public bool pauseGameSounds = true;
    [Tooltip("Tick ONLY on the Final Result scene, where the sound should start by itself.")]
    public bool playOnStart = false;
    public bool startAsWin = true;

    AudioSource sfx, music;

    void Awake()
    {
        AudioListener.pause = false;            // safety: never start a scene muted

        sfx = MakeSource(false);
        music = MakeSource(true);

        if (buttons == null) return;
        foreach (Button b in buttons)
        {
            if (b == null) continue;
            b.onClick.AddListener(PlayClick);
            AddHover(b);
        }
    }

    void Start()
    {
        if (!playOnStart) return;
        if (startAsWin) PlayWin(); else PlayLose();
    }

    void OnDestroy()
    {
        AudioListener.pause = false;            // never leave the next scene muted
    }

    // ================= public =================

    public void PlayWin()
    {
        PauseGame();
        if (winJingle != null) sfx.PlayOneShot(winJingle, sfxVolume);

        if (backgroundLoop != null)
        {
            music.clip = backgroundLoop;
            music.volume = musicVolume;
            music.PlayDelayed(winJingle != null ? winJingle.length : 0f);   // start after the jingle
        }
    }

    public void PlayLose()
    {
        PauseGame();
        if (loseSting != null) sfx.PlayOneShot(loseSting, sfxVolume);
    }

    public void PlayClick()
    {
        PlayPersistent(clickSound, sfxVolume);
    }

    void PlayHover()
    {
        if (hoverSound != null) sfx.PlayOneShot(hoverSound, sfxVolume * 0.6f);
    }

    [ContextMenu("Preview WIN sound")]
    void PreviewWin()
    {
        if (!Application.isPlaying) { Debug.LogWarning("Press Play first, then use this menu."); return; }
        PlayWin();
    }

    [ContextMenu("Preview LOSE sound")]
    void PreviewLose()
    {
        if (!Application.isPlaying) { Debug.LogWarning("Press Play first, then use this menu."); return; }
        PlayLose();
    }

    // ================= helpers =================

    void PauseGame()
    {
        if (pauseGameSounds) AudioListener.pause = true;
    }

    AudioSource MakeSource(bool loop)
    {
        AudioSource s = gameObject.AddComponent<AudioSource>();
        s.playOnAwake = false;
        s.loop = loop;
        s.spatialBlend = 0f;                    // 2D sound
        s.ignoreListenerPause = true;           // keeps playing while game sounds are paused
        return s;
    }

    void AddHover(Button b)
    {
        EventTrigger trigger = b.GetComponent<EventTrigger>();
        if (trigger == null) trigger = b.gameObject.AddComponent<EventTrigger>();

        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        entry.callback.AddListener(data => PlayHover());
        trigger.triggers.Add(entry);
    }

    // The click often loads a new scene right away, so it plays on a temporary
    // object that survives the scene change and removes itself afterwards.
    static void PlayPersistent(AudioClip clip, float volume)
    {
        if (clip == null) return;

        GameObject go = new GameObject("ClickSound");
        DontDestroyOnLoad(go);

        AudioSource s = go.AddComponent<AudioSource>();
        s.clip = clip;
        s.volume = volume;
        s.spatialBlend = 0f;
        s.ignoreListenerPause = true;
        s.Play();

        Destroy(go, clip.length + 0.2f);
    }
}