using UnityEngine;
using UnityEngine.SceneManagement; 

public class SceneSwitcher : MonoBehaviour
{
    [Tooltip("Type the EXACT name of the scene you want to load.")]
    [SerializeField] private string _sceneName;

    // Call this function from your Button's OnClick event
    public void LoadTargetScene()
    {
        if (string.IsNullOrEmpty(_sceneName))
        {
            Debug.LogError("Scene name is empty! Please type a scene name in the Inspector.");
            return;
        }

        // 1. Check if the Transition Manager exists in the scene
        if (SceneTRansitionManager.Instance != null)
        {
            Debug.Log($"Transitioning to scene: {_sceneName}");
            // Use the fade effect
            SceneTRansitionManager.Instance.SwitchScene(_sceneName);
        }
        else
        {
            // 2. Fallback: If Manager is missing, load instantly (prevents button from breaking during testing)
            Debug.LogWarning("SceneTransitionManager not found! Loading instantly.");
            SceneManager.LoadScene(_sceneName);
        }
    }
}