using UnityEngine;

// Background music for a level.
// Put this on an empty GameObject (for example "BackgroundMusic") in each level scene.
// It makes its own AudioSource with the right settings (2D, looping), fades the music in,
// and prints a warning in the Console if something would stop you from hearing it.
// When the result screen opens, ResultSound pauses all game sounds, so this music stops then.
public class LevelMusic : MonoBehaviour
{
    public AudioClip music;
    [Range(0f, 1f)] public float volume = 0.4f;
    public float fadeInSeconds = 1.5f;
    public bool playOnStart = true;

    AudioSource src;

    void Awake()
    {
        src = GetComponent<AudioSource>();
        if (src == null) src = gameObject.AddComponent<AudioSource>();

        src.clip = music;
        src.loop = true;
        src.playOnAwake = false;
        src.spatialBlend = 0f;                  // 2D: the same volume everywhere (3D would fade with distance)
        src.mute = false;
        src.volume = fadeInSeconds > 0f ? 0f : volume;
    }

    void Start()
    {
        if (music == null)
        {
            Debug.LogWarning("LevelMusic on '" + name + "': no music clip assigned.", this);
            return;
        }
        if (FindFirstObjectByType<AudioListener>() == null)
            Debug.LogWarning("LevelMusic: there is no AudioListener in the scene (the Main Camera needs one).", this);

        AudioListener.pause = false;            // never start a level muted
        if (playOnStart) src.Play();
    }

    void Update()
    {
        if (src == null || src.clip == null) return;

        if (fadeInSeconds <= 0f) { src.volume = volume; return; }
        src.volume = Mathf.MoveTowards(src.volume, volume, volume / fadeInSeconds * Time.unscaledDeltaTime);
    }

    public void Stop()
    {
        if (src != null) src.Stop();
    }
}