using UnityEngine;
using UnityEngine.SceneManagement;

// Put this on an empty object in the Welcome scene (01).
public class MainMenu : MonoBehaviour
{
    [Header("Scene names (must be in Build Profiles > Scene List)")]
    public string firstLevelScene = "RaceArea01";

    [Header("UI")]
    public GameObject howToPanel;   // the How to Play panel (02), hidden at start

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        GameProgress.Reset();
        if (howToPanel != null) howToPanel.SetActive(false);
    }

    // PLAY button
    public void PlayGame()
    {
        GameProgress.Reset();
        SceneManager.LoadScene(firstLevelScene);
    }

    // HOW TO PLAY button -> true, BACK button -> false
    public void ShowHowTo(bool show)
    {
        if (howToPanel != null) howToPanel.SetActive(show);
    }

    // QUIT button
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit game (does nothing inside the Editor)");
    }
}