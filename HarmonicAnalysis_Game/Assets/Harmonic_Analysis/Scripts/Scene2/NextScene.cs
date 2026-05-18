using UnityEngine;
using UnityEngine.SceneManagement;

public class NextScene : MonoBehaviour
{
    [SerializeField] private string _sceneName = "_Scene3";

    void OnTriggerEnter(Collider other)
    {
        // Check if the thing hitting the trigger is actually the Player (or the Hand)
        // This prevents random objects from triggering the level change accidentally.
        if (other.CompareTag("Player") || other.CompareTag("Hand")) 
        {
            LoadSceneWithFade();
        }
    }

    private void LoadSceneWithFade()
    {
        // 1. Check if the Transition Manager exists
        if (SceneTRansitionManager.Instance != null)
        {
            // Use the fade effect
            SceneTRansitionManager.Instance.SwitchScene(_sceneName);
        }
        else
        {
            // 2. Fallback: If Manager is missing, load instantly
            Debug.LogWarning("SceneTransitionManager missing! Loading instantly.");
            SceneManager.LoadScene(_sceneName);
        }
    }
}