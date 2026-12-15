using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// In-level result overlay for Siren Chase:
//   05 Level Complete (win)  and  06 Game Over (BUSTED! / TIME'S UP!)
// Put this on ResultPanel (with a CanvasGroup) in EACH level scene.
// GameManager calls ShowWin / ShowBusted / ShowTimeUp when the round ends.
public class ResultScreen : MonoBehaviour
{
    [Header("This level")]
    public int levelNumber = 1;
    public string levelName = "LEVEL ONE";
    [Tooltip("Tick this on the last level: a win goes straight to the Final Result scene.")]
    public bool isLastLevel = false;

    [Header("Scene names (must be in Build Profiles > Scene List)")]
    public string nextLevelScene = "Level02";
    public string finalResultScene = "FinalResult";
    public string mainMenuScene = "MainMenu";

    [Header("Panel")]
    public CanvasGroup panelGroup;          // CanvasGroup on ResultPanel
    public RectTransform card;              // the white card (for the pop-in)
    public float fadeDuration = 0.4f;

    [Header("Texts")]
    public TMP_Text titleText;              // LEVEL 1 COMPLETE! / BUSTED! / TIME'S UP!
    public TMP_Text subtitleText;           // YOU WIN! Time left: 23 / The police caught you.

    [Header("Stats row (shown on win only)")]
    public GameObject statsRow;             // parent of the three chips
    public TMP_Text timeLeftChip;           // TIME LEFT: 23 s
    public TMP_Text checkpointsChip;        // CHECKPOINTS: 1 / 1
    public TMP_Text caughtChip;             // CAUGHT: NO

    [Header("Buttons")]
    public Button primaryButton;            // NEXT LEVEL (win) or RESTART LEVEL (lose)
    public TMP_Text primaryButtonLabel;     // the text inside primaryButton
    public Button mainMenuButton;

    [Header("Colours")]
    public Color winColour = new Color32(30, 150, 60, 255);
    public Color loseColour = new Color32(210, 40, 40, 255);

    [Header("Options")]
    public bool pauseGameOnShow = true;     // freezes the cars behind the screen
    public float finalResultDelay = 2.5f;   // last level only: seconds to show YOU WIN before the Final Result scene

    [Header("Christmas (optional)")]
    public ChristmasDecor decor;            // the ChristmasDecor on ResultPanel

    [Header("Sound (optional)")]
    public ResultSound sound;               // the ResultSound on ResultPanel

    bool shown;

    void Awake()
    {
        if (panelGroup == null) panelGroup = GetComponent<CanvasGroup>();
        HideInstant();

        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(GoToMainMenu);

        if (primaryButtonLabel == null && primaryButton != null)
    primaryButtonLabel = primaryButton.GetComponentInChildren<TMP_Text>(true);
    }


    // ---------- Called from GameManager ----------

    public void ShowWin(float timeLeft)
    {
        ShowWin(timeLeft, 1, 1);
    }

    public void ShowWin(float timeLeft, int checkpointsPassed, int checkpointsTotal)
    {
        if (shown) return;
        shown = true;

        int secondsLeft = Mathf.CeilToInt(Mathf.Max(0f, timeLeft));
        GameProgress.RecordLevel(levelNumber, levelName, secondsLeft);

        // Last level: show the win message for a moment, then go to 07 Final Result.
        if (isLastLevel)
        {
            StartCoroutine(LoadAfterDelay(finalResultScene, finalResultDelay));
            return;
        }

        SetText(titleText, "LEVEL " + levelNumber + " COMPLETE!", winColour);
        SetText(subtitleText, "YOU WIN!  Time left: " + secondsLeft, winColour);

        if (statsRow != null) statsRow.SetActive(true);
        SetText(timeLeftChip, "TIME LEFT: " + secondsLeft + " s");
        SetText(checkpointsChip, "CHECKPOINTS: " + checkpointsPassed + " / " + checkpointsTotal);
        SetText(caughtChip, "CAUGHT: NO");

        SetPrimary("NEXT LEVEL", () => LoadScene(nextLevelScene));
        Open();
        if (decor != null) decor.Play(true);
        if (sound != null) sound.PlayWin();
    }

    public void ShowBusted()
    {
        ShowLose("BUSTED!", "The police caught you.");
    }

    public void ShowTimeUp()
    {
        ShowLose("TIME'S UP!", "You ran out of time.");
    }

    void ShowLose(string title, string subtitle)
    {
        if (shown) return;
        shown = true;

        SetText(titleText, title, loseColour);
        SetText(subtitleText, subtitle, loseColour);
        if (statsRow != null) statsRow.SetActive(false);

       SetPrimary("RESTART LEVEL", RestartLevel);
if (mainMenuButton != null) mainMenuButton.gameObject.SetActive(false);
        Open();
        if (decor != null) decor.Play(false);
        if (sound != null) sound.PlayLose();
    }

    // ---------- Buttons ----------

    public void RestartLevel()
    {
        LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        GameProgress.Reset();
        LoadScene(mainMenuScene);
    }

    IEnumerator LoadAfterDelay(string sceneName, float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);   // works while the game is paused
        LoadScene(sceneName);
    }

    void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;                         // GameManager pauses audio when the round ends
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("Scene '" + sceneName + "' not found. Check the name and add it to File > Build Profiles > Scene List.");
            return;
        }
        SceneManager.LoadScene(sceneName);
    }

    // ---------- Helpers ----------

    void SetPrimary(string label, UnityEngine.Events.UnityAction action)
    {
        if (primaryButtonLabel != null) primaryButtonLabel.text = label;
        if (primaryButton != null)
        {
            primaryButton.onClick.RemoveAllListeners();
            primaryButton.onClick.AddListener(action);
        }
    }

    void Open()
    {
        if (pauseGameOnShow) Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        StartCoroutine(FadeIn());
    }

    void HideInstant()
    {
        if (panelGroup == null) return;
        panelGroup.alpha = 0f;
        panelGroup.interactable = false;
        panelGroup.blocksRaycasts = false;
    }

    IEnumerator FadeIn()
    {
        panelGroup.interactable = true;
        panelGroup.blocksRaycasts = true;

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;          // works while the game is paused
            float k = Mathf.Clamp01(t / fadeDuration);
            panelGroup.alpha = k;
            if (card != null)
                card.localScale = Vector3.one * Mathf.Lerp(0.8f, 1f, EaseOutBack(k));
            yield return null;
        }

        panelGroup.alpha = 1f;
        if (card != null) card.localScale = Vector3.one;
    }

    static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }

    static void SetText(TMP_Text label, string value)
    {
        if (label != null) label.text = value;
    }

    static void SetText(TMP_Text label, string value, Color colour)
    {
        if (label == null) return;
        label.text = value;
        label.color = colour;
    }
}