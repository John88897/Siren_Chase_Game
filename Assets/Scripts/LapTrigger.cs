using UnityEngine;

public class LapTrigger : MonoBehaviour
{
    public bool isFinishLine;   // tick on the finish line, leave off on checkpoints
    public AudioClip sound;     // checkpoint sound (the finish sound is played by GameManager)

    bool used;                  // a checkpoint only counts once

    void OnTriggerEnter(Collider other)
    {
        // find the player even if the collider is on a child object
        Transform root = other.attachedRigidbody != null
            ? other.attachedRigidbody.transform
            : other.transform.root;

        if (!root.CompareTag("Player")) return;

        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm == null)
        {
            Debug.LogError(name + ": no GameManager found in the scene!");
            return;
        }

        if (isFinishLine)
        {
            gm.ReachFinish();
            return;
        }

        if (used) return;
        used = true;

        if (sound != null && Camera.main != null)
            AudioSource.PlayClipAtPoint(sound, Camera.main.transform.position);

        gm.ReachCheckpoint();
    }
}