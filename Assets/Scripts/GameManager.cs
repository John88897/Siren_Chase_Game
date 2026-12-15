using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Level Settings")]
    public float timeLimit = 90f;          // Level 1 = 90, Level 2 = 70
    public int checkpointsRequired = 1;    // Level 1 = 1, Level 2 = 2
    public float startDelay = 3f;          // timer waits for the 3-2-1 countdown

    [Header("UI (drag from Canvas)")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI checkpointText;   // optional: "CHECKPOINT 0 / 2"
    public ResultScreen resultScreen;        // the ResultPanel in this scene
    public GameObject restartButton;         // optional old button (only used if no ResultScreen)

    [Header("Status Colors")]
    public Color infoColor       = Color.white;
    public Color checkpointColor = new Color(1f, 0.85f, 0.2f);   // yellow
    public Color warningColor    = new Color(1f, 0.55f, 0f);     // orange
    public Color winColor        = new Color(0.2f, 1f, 0.3f);    // green
    public Color loseColor       = new Color(1f, 0.25f, 0.25f);  // red

    [Header("Sounds")]
    public AudioSource sfx;      // Audio Source on this object
    public AudioClip winClip;
    public AudioClip loseClip;

    float timeLeft;
    float startTimer;
    int checkpointsPassed;
    bool gameOver;

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (sfx != null) sfx.ignoreListenerPause = true;

        timeLeft = timeLimit;
        startTimer = 0f;
        checkpointsPassed = 0;
        gameOver = false;

        if (checkpointsRequired > 1)
            ShowStatus("Pass all " + checkpointsRequired + " checkpoints, reach the finish line and avoid the police!", infoColor);
        else
            ShowStatus("Finish one lap in time and avoid the police!", infoColor);

        UpdateTimerText();
        UpdateCheckpointText();
        if (restartButton != null) restartButton.SetActive(false);
    }

    void Update()
    {
        if (gameOver) return;

        // wait for the start countdown before the clock begins
        if (startTimer < startDelay)
        {
            startTimer += Time.deltaTime;
            return;
        }

        timeLeft -= Time.deltaTime;
        UpdateTimerText();

        if (timeLeft <= 0f) TimeUp();
    }

    // ---------- UI helpers ----------

    void ShowStatus(string message, Color color)
    {
        if (statusText == null) return;
        statusText.text = message;
        statusText.color = color;
    }

    void UpdateTimerText()
    {
        if (timerText == null) return;
        timerText.text = "Time: " + Mathf.CeilToInt(Mathf.Max(0f, timeLeft));
        timerText.color = timeLeft <= 10f ? loseColor : Color.white;
    }

    void UpdateCheckpointText()
    {
        if (checkpointText != null)
            checkpointText.text = "CHECKPOINT " + checkpointsPassed + " / " + checkpointsRequired;
    }

    void Freeze()
    {
        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    // ---------- Called by LapTrigger ----------

    public void ReachCheckpoint()
    {
        if (gameOver || checkpointsPassed >= checkpointsRequired) return;

        checkpointsPassed++;
        UpdateCheckpointText();

        if (checkpointsPassed >= checkpointsRequired)
            ShowStatus("All checkpoints passed! Head to the finish line.", checkpointColor);
        else
            ShowStatus("Checkpoint " + checkpointsPassed + " / " + checkpointsRequired + " reached!", checkpointColor);
    }

    public void ReachFinish()
    {
        if (gameOver) return;

        if (checkpointsPassed < checkpointsRequired)
        {
            ShowStatus("Pass all checkpoints first! (" + checkpointsPassed + " / " + checkpointsRequired + ")", warningColor);
            return;
        }

        Win();
    }

    // ---------- Win / lose ----------

    public void Win()
    {
        if (gameOver) return;
        gameOver = true;

        if (sfx != null && winClip != null) sfx.PlayOneShot(winClip);
        ShowStatus("CONGRATULATIONS!\nTime left: " + Mathf.CeilToInt(timeLeft), winColor);
        Freeze();

        if (resultScreen != null)
            resultScreen.ShowWin(timeLeft, checkpointsPassed, checkpointsRequired);
        else if (restartButton != null)
            restartButton.SetActive(true);
    }

    // Called by PoliceChase when the police hit the player
    public void Busted()
    {
        if (gameOver) return;
        gameOver = true;

        if (sfx != null && loseClip != null) sfx.PlayOneShot(loseClip);
        ShowStatus("BUSTED! The police caught you.", loseColor);
        Freeze();

        if (resultScreen != null) resultScreen.ShowBusted();
        else if (restartButton != null) restartButton.SetActive(true);
    }

    public void TimeUp()
    {
        if (gameOver) return;
        gameOver = true;

        if (sfx != null && loseClip != null) sfx.PlayOneShot(loseClip);
        ShowStatus("TIME'S UP! You lose.", loseColor);
        Freeze();

        if (resultScreen != null) resultScreen.ShowTimeUp();
        else if (restartButton != null) restartButton.SetActive(true);
    }

    // Kept so older scripts that call Lose("...") still work
    public void Lose(string message = "TIME'S UP! You lose.")
    {
        if (message != null && message.ToUpper().Contains("BUSTED")) Busted();
        else TimeUp();
    }

    // Only used by the old Restart button (when no ResultScreen is assigned)
    public void Restart()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}