using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Put this on an empty object in the Final Result scene.
// It reads the times saved by ResultScreen -> GameProgress
// and shows the same card as the levels, with PLAY AGAIN and MAIN MENU.
public class FinalResultScreen : MonoBehaviour
{
    [Header("Scene names (must be in Build Profiles > Scene List)")]
    public string firstLevelScene = "RaceArea01";
    public string mainMenuScene = "Welcome";

    [Header("Panel")]
    public CanvasGroup panelGroup;          // CanvasGroup on ResultPanel

    [Header("Texts")]
    public TMP_Text titleText;
    public TMP_Text subtitleText;
    public TMP_Text resultsText;            // optional: one line per level
    public TMP_Text totalText;              // optional

    [Header("Stats chips (optional)")]
    public TMP_Text timeLeftChip;
    public TMP_Text checkpointsChip;
    public TMP_Text caughtChip;

    [Header("Buttons")]
    public Button primaryButton;            // PLAY AGAIN
    public TMP_Text primaryButtonLabel;
    public Button mainMenuButton;           // MAIN MENU

    [Header("Colours")]
    public Color winColour = new Color32(30, 150, 60, 255);

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // show the panel
        if (panelGroup != null)
        {
            panelGroup.alpha = 1f;
            panelGroup.interactable = true;
            panelGroup.blocksRaycasts = true;
        }

        var sb = new StringBuilder();
        int total = 0;

        foreach (var r in GameProgress.Records)
        {
            sb.AppendLine(r.name + "  -  Time left: " + r.secondsLeft + " s");
            total += r.secondsLeft;
        }

        if (GameProgress.Count == 0) sb.Append("No levels completed yet.");

        SetText(titleText, "ALL LEVELS COMPLETE!", winColour);
        SetText(subtitleText, GameProgress.Count > 0
            ? "YOU WIN!  Total time left: " + total
            : "Play again?", winColour);

        SetText(resultsText, sb.ToString().TrimEnd());
        SetText(totalText, GameProgress.Count > 0 ? "TOTAL TIME LEFT: " + total + " s" : "");

        SetText(timeLeftChip, "TIME LEFT: " + total + " s");
        SetText(checkpointsChip, "LEVELS: " + GameProgress.Count);
        SetText(caughtChip, "CAUGHT: NO");

        if (primaryButtonLabel != null) primaryButtonLabel.text = "PLAY AGAIN";

        if (primaryButton != null)
        {
            primaryButton.onClick.RemoveAllListeners();
            primaryButton.onClick.AddListener(PlayAgain);
        }
        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.RemoveAllListeners();
            mainMenuButton.onClick.AddListener(GoToMainMenu);
        }
    }

    // PLAY AGAIN button
    public void PlayAgain()
    {
        GameProgress.Reset();
        SceneManager.LoadScene(firstLevelScene);
    }

    // MAIN MENU button
    public void GoToMainMenu()
    {
        GameProgress.Reset();
        SceneManager.LoadScene(mainMenuScene);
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