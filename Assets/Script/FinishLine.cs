using UnityEngine;
using UnityEngine.Events;

public class FinishLine : MonoBehaviour
{
    [Header("Finish Settings")]
    [Tooltip("The tag of the player object")]
    public string playerTag = "Player";
    
    [Tooltip("Event triggered when the player reaches the finish line")]
    public UnityEvent onFinish;

    private bool _isFinished = false;
    private UIManager _uiManager;

    private void Start()
    {
        // Find the UIManager in the scene
        _uiManager = Object.FindFirstObjectByType<UIManager>();
        
        if (_uiManager == null)
        {
            Debug.LogWarning("UIManager not found in the scene!");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only trigger once and only if it's the player
        if (!_isFinished && other.CompareTag(playerTag))
        {
            Finish();
        }
    }

    private void Finish()
    {
        _isFinished = true;
        Debug.Log("Player reached the finish line!");
        
        // Open the winning panel via UIManager
        if (_uiManager != null)
        {
            //Cursor.visible = true;
            _uiManager.OpenWinningPanel();
        }
        
        // Invoke any extra events assigned in the inspector
        onFinish?.Invoke();
    }
}
