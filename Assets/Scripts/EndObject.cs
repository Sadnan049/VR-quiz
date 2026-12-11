using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndObject : MonoBehaviour
{
    [Header("Optional: your own 'You Win' UI panel (leave empty to use the built-in text)")]
    [SerializeField] private GameObject winPanel;

    [Header("Seconds to show the win message before loading the next scene")]
    [SerializeField] private float delay = 2f;

    private bool finished;   // stops the trigger from firing twice

    private void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (finished || !other.CompareTag("Player")) return;
        finished = true;
        StartCoroutine(WinRoutine());
    }

    private IEnumerator WinRoutine()
    {
        if (winPanel != null) winPanel.SetActive(true);

        yield return new WaitForSeconds(delay);

        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextScene < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            Debug.Log("No more scenes! Game complete.");
            // Last level: the win message stays on screen.
        }
    }

    // Built-in fallback message, used only when no winPanel is assigned
    private void OnGUI()
    {
        if (!finished || winPanel != null) return;

        var style = new GUIStyle(GUI.skin.label)
        {
            fontSize = 64,
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        style.normal.textColor = Color.yellow;

        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "YOU WIN!", style);
    }
}