using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SequentialActivator : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("How fast they appear (in seconds).")]
    [SerializeField] private float _delayBetween = 0.5f;

    [Header("The Objects")]
    [Tooltip("Drag your 6 number panels here in the order you want them to appear.")]
    [SerializeField] private List<GameObject> _panelsToEnable;

    // Call this function from your Button's "When Select" event
    public void StartSequence()
    {
        // Optional: Hide them all first just in case
        HideAll();
        
        // Start the sequence
        StopAllCoroutines();
        StartCoroutine(ShowNumbersRoutine());
    }

    public void HideAll()
    {
        foreach (var panel in _panelsToEnable)
        {
            if (panel != null) panel.SetActive(false);
        }
    }

    private IEnumerator ShowNumbersRoutine()
    {
        foreach (var panel in _panelsToEnable)
        {
            if (panel != null)
            {
                panel.SetActive(true);
                // Optional: Play a sound here if you have an AudioSource
                // GetComponent<AudioSource>()?.Play(); 
            }

            // Wait before showing the next one
            yield return new WaitForSeconds(_delayBetween);
        }
    }
}