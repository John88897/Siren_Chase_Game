using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Scene names (must match exactly)")]
    [SerializeField] private string levelOneScene = "LevelOne";
    [SerializeField] private string levelTwoScene = "LevelTwo";

    [Header("UI")]
    [SerializeField] private GameObject[] mainButtons;
    [SerializeField] private GameObject levelSelectPanel;

    [Header("Sound (optional)")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip clickSound;

  private void Start()
{
    Time.timeScale = 1f;
    Cursor.visible = true;
    Cursor.lockState = CursorLockMode.None;

    if (levelSelectPanel == null)
    {
        Transform found = FindDeep(FindFirstObjectByType<Canvas>().transform, "LevelSelectPanel");
        if (found != null) levelSelectPanel = found.gameObject;
    }

    if (levelSelectPanel == null)
    {
        Debug.LogError("Cannot find LevelSelectPanel. Create it under MainPanel.", this);
        return;
    }

    ShowLevelSelect(false);
}

private Transform FindDeep(Transform parent, string childName)
{
    foreach (Transform child in parent)
    {
        if (child.name == childName) return child;
        Transform result = FindDeep(child, childName);
        if (result != null) return result;
    }
    return null;
}

    public void OpenLevelSelect()  { Click(); ShowLevelSelect(true); }
    public void CloseLevelSelect() { Click(); ShowLevelSelect(false); }
    public void PlayLevelOne()     { Click(); SceneManager.LoadScene(levelOneScene); }
    public void PlayLevelTwo()     { Click(); SceneManager.LoadScene(levelTwoScene); }

    public void QuitGame()
    {
        Click();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void ShowLevelSelect(bool show)
    {
        levelSelectPanel.SetActive(show);
        foreach (GameObject b in mainButtons)
            b.SetActive(!show);
    }

    private void Click()
    {
        if (sfxSource != null && clickSound != null)
            sfxSource.PlayOneShot(clickSound);
    }
}