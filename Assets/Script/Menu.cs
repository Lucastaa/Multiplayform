using UnityEngine;

public class SimpleMenu : MonoBehaviour
{
    public GameObject StartMenu;
    // Hàm chuyển cảnh
    public void LoadSampleScene()
    {
        StartMenu.SetActive(false);
    }

    // Hàm thoát game
    public void QuitGame()
    {
        Debug.Log("Game is exiting...");
        Application.Quit();

        // Dòng này để thoát được cả khi đang chạy trong Unity Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}