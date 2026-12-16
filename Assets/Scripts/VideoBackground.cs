using UnityEngine;
using UnityEngine.Video;

public class VideoBackground : MonoBehaviour
{
    [SerializeField] private VideoPlayer player;
    [SerializeField] private GameObject fallbackImage;

    private void Start()
    {
        fallbackImage.SetActive(true);

        player.playOnAwake = false;
        player.waitForFirstFrame = true;
        player.sendFrameReadyEvents = true;

        player.prepareCompleted += OnPrepared;
        player.frameReady += OnFrameReady;
        player.errorReceived += OnError;

        player.Prepare();
    }

    private void OnPrepared(VideoPlayer p)
    {
        p.Play();
    }

    private void OnFrameReady(VideoPlayer p, long frame)
    {
        fallbackImage.SetActive(false);
        p.frameReady -= OnFrameReady;
        p.sendFrameReadyEvents = false;
    }

    private void OnError(VideoPlayer p, string message)
    {
        Debug.LogWarning("Video failed: " + message);
        fallbackImage.SetActive(true);
    }

    private void OnDestroy()
    {
        player.prepareCompleted -= OnPrepared;
        player.frameReady -= OnFrameReady;
        player.errorReceived -= OnError;
    }
}