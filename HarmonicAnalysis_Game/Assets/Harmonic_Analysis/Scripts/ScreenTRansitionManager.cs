using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTRansitionManager : MonoBehaviour
{
    public static SceneTRansitionManager Instance;

    [Header("UI Components")]
    [Tooltip("Assign a black UI Image here that covers the whole screen.")]
    [SerializeField] private Image _fadeImage;

    [Header("Settings")]
    [SerializeField] private float _fadeDuration = 1.0f;

    private void Awake()
    {
        // Singleton pattern: Ensure only one exists and it survives scene changes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Keeps this object alive across scenes
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Optional: Fade IN automatically when the game starts
        StartCoroutine(Fade(0f)); 
    }

    // Call this method from anywhere: SceneTransitionManager.Instance.SwitchScene("Level2");
    public void SwitchScene(string sceneName)
    {
        StartCoroutine(TransitionRoutine(sceneName));
    }

    private IEnumerator TransitionRoutine(string sceneName)
    {
        // 1. Fade to Black (Alpha 1)
        yield return StartCoroutine(Fade(1f));

        // 2. Load the Scene
        SceneManager.LoadScene(sceneName);

        // 3. Fade back to Transparent (Alpha 0)
        yield return StartCoroutine(Fade(0f));
    }

    private IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = _fadeImage.color.a;
        float time = 0;

        while (time < _fadeDuration)
        {
            time += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, time / _fadeDuration);
            
            // Apply color
            Color c = _fadeImage.color;
            c.a = alpha;
            _fadeImage.color = c;

            yield return null;
        }

        // Ensure we end exactly on the target
        Color finalColor = _fadeImage.color;
        finalColor.a = targetAlpha;
        _fadeImage.color = finalColor;
        
        // Optional: Disable the image if it is transparent to prevent blocking clicks
        _fadeImage.raycastTarget = (targetAlpha > 0);
    }
}