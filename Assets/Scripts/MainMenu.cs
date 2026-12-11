using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Holds the button actions for the main menu.
/// The buttons in the Canvas are already wired to these methods.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Tooltip("Exact name of the scene to load. Add it in File > Build Settings.")]
    public string gameSceneName = "GameScene";

    public void NewGame()
    {
        Debug.Log("New Game pressed");
        SceneManager.LoadScene(gameSceneName);
    }

    public void ExitGame()
    {
        Debug.Log("Exit pressed");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
