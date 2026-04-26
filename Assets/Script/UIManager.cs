using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject winningPanel;

    void Start()
    {
        if (winningPanel != null)
        {
            winningPanel.SetActive(false);
        }
    }

    public void OpenWinningPanel()
    {
        if (winningPanel != null)
        {
            winningPanel.SetActive(true);
            // Optional: Unlock cursor if it was locked (common in Starter Assets)
            Cursor.lockState = CursorLockMode.None;
            
        }
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene("MainScene");
        Debug.Log("PlayerClickedPlayAgain");
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}
