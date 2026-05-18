using System.Collections;
using System.Collections.Generic;
using Oculus.Interaction;
using UnityEngine;

[System.Serializable]
public class SliderConfig
{
    [Header("Configuration")]
    [Tooltip("Drag the actual GameObject that the user GRABS and moves.")]
    public Transform grabbableSlider;

    [Header("Target Settings")]
    [Tooltip("The EXACT Local X position required (e.g. -0.06 or 0.06).")]
    public float targetLocalX;

    [Tooltip("Set to 'Top' for Sliders 1, 3, 5. Set to 'Bottom' for Sliders 2, 4.")]
    public TargetPosition targetPosition;

    [Header("Dynamic Swapping")]
    [Tooltip("Drag the Object you want to appear when CORRECT. The script will automatically DISABLE its siblings.")]
    public GameObject successObject;

    [Tooltip("Particle Effect to play when THIS slider is correct.")]
    public ParticleSystem stepVFX;

    [Tooltip("SFX to play when correct (One Shot).")]
    public AudioClip snapSound;

    // Internal tracking
    [HideInInspector] public bool isCorrect;
    [HideInInspector] public bool hasPlayedSound;
}

public enum TargetPosition { Top, Bottom }

public class HarmonicSliderPuzzle : MonoBehaviour
{
    [Header("The 5 Sliders Setup")]
    [SerializeField] private List<SliderConfig> _sliders;

    [Header("Stage 1 (Odd/Top) Logic")]
    [SerializeField] private List<GameObject> _tooltipsToHideOnStage1;

    [Tooltip("Tooltip to SHOW when the first 3 (odd) sliders are done.")]
    [SerializeField] private GameObject _tooltipToShowOnStage1;

    [Header("Audio Setup")]
    [Tooltip("Distorted sound playing at start (Stops on Win).")]
    [SerializeField] private AudioSource _distortedAmbienceSource;

    [Tooltip("Sound used for Clicks, Win SFX, and Final Voiceover.")]
    [SerializeField] private AudioSource _sfxSource;

    [Tooltip("Looping sound that starts after the FIRST slider is correct.")]
    [SerializeField] private AudioSource _loopingSource;
    [SerializeField] private AudioClip _loopingClip;

    [Header("Final Win Feedback")]
    [Tooltip("The Wave GameObject to show when the puzzle is solved.")]
    [SerializeField] private GameObject _finalWaveObject; // <--- NEW FIELD

    [Tooltip("The OLD Dynamic Wave to HIDE when the puzzle is solved.")]
    [SerializeField] private GameObject _waveToHideOnWin;

    [SerializeField] private List<Renderer> _targetRenderers;
    [SerializeField] private Material _goldenMaterial;
    [SerializeField] private GameObject _finalWinTooltip;
    [SerializeField] private ParticleSystem _winVFX;

    [Space(10)]
    [Tooltip("The Sound Effect for the moment of victory.")]
    [SerializeField] private AudioClip _winningSound;

    [Tooltip("The Voiceover/Clip to play AFTER the win sound.")]
    [SerializeField] private AudioClip _finalCompletionClip; 

    [Tooltip("Time to wait (in seconds) between the Win Sound and the Final Clip.")]
    [SerializeField] private float _finalClipDelay = 1.0f; 

    // Settings
    private float _tolerance = 0.015f; 
    private bool _puzzleSolved = false;
    private bool _stage1Complete = false;
    private bool _hasStartedLoop = false;

    private void Start()
    {
        // 1. Reset Slider Visuals
        foreach(var slider in _sliders)
        {
            if (slider.successObject != null)
            {
                SetOnlyOneChildActive(slider.successObject, false); 
            }
        }

        // 2. Ensure Final Wave is hidden at start
        if (_finalWaveObject != null) 
        {
            _finalWaveObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (_puzzleSolved) return; 
        CheckSliders();
    }

    private void CheckSliders()
    {
        bool allCorrect = true;
        bool allTopsCorrect = true; 

        for (int i = 0; i < _sliders.Count; i++)
        {
            var slider = _sliders[i];
            if (slider.grabbableSlider == null) continue;

            // 1. Check Position
            float currentX = slider.grabbableSlider.localPosition.x;
            bool inZone = Mathf.Abs(currentX - slider.targetLocalX) <= _tolerance;

            // 2. Handle Logic
            if (inZone && !slider.isCorrect)
            {
                // === CORRECT ===
                slider.isCorrect = true;

                // ---------------------------------------------------------
                // --- LOCKING LOGIC (MOVED HERE) ---
                // ---------------------------------------------------------

                // A. Disable the Grabbable script (Stops the Hand from grabbing it)
                // Note: Make sure you have 'using Oculus.Interaction;' at the top
                var grabbable = slider.grabbableSlider.GetComponent<Grabbable>();
                if (grabbable != null) grabbable.enabled = false;

                // B. Disable Physics (Freeze it in place)
                var rb = slider.grabbableSlider.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.linearVelocity = Vector3.zero;
                    rb.isKinematic = true; 
                }

                // C. Disable ALL Colliders (Handle, Parent, everything)
                // This is safer than looking for specific names like "Handle"
                var colliders = slider.grabbableSlider.GetComponentsInChildren<Collider>();
                foreach (var col in colliders) col.enabled = false;
                
                // ---------------------------------------------------------

                // Visuals
                if (slider.successObject != null) SetOnlyOneChildActive(slider.successObject, true);
                
                // VFX & Sound
                if (slider.stepVFX != null) { slider.stepVFX.gameObject.SetActive(true); slider.stepVFX.Play(); }

                if (!slider.hasPlayedSound && slider.snapSound != null && _sfxSource != null)
                {
                    _sfxSource.PlayOneShot(slider.snapSound);
                    slider.hasPlayedSound = true;
                }
            }
            
            // NOTE: I removed the 'else if' block. 
            // Once the slider is locked, it cannot move out of the zone, 
            // so we don't need to check for it becoming "wrong" again.

            // 3. Update Trackers
            if (!slider.isCorrect) allCorrect = false;
            if (slider.targetPosition == TargetPosition.Top && !slider.isCorrect) allTopsCorrect = false;
        }

        // Loop Sound Logic
        if (_sliders.Count > 0 && _sliders[0].isCorrect && !_hasStartedLoop)
        {
            StartLoopingSound();
        }

        HandleStage1Logic(allTopsCorrect);

        if (allCorrect)
        {
            TriggerWin();
        }
    }

    private void SetOnlyOneChildActive(GameObject targetChild, bool activateTarget)
    {
        if (targetChild == null) return;

        Transform parent = targetChild.transform.parent;
        
        if (parent == null) 
        {
            targetChild.SetActive(activateTarget);
            return;
        }

        foreach (Transform child in parent)
        {
            if (child.gameObject == targetChild)
            {
                child.gameObject.SetActive(activateTarget);
            }
            else
            {
                child.gameObject.SetActive(!activateTarget);
            }
        }
    }

    private void StartLoopingSound()
    {
        _hasStartedLoop = true;
        if (_loopingSource != null && _loopingClip != null)
        {
            _loopingSource.clip = _loopingClip;
            _loopingSource.loop = true;
            _loopingSource.Play();
        }
    }

    private void HandleStage1Logic(bool allTopsCorrect)
    {
        if (allTopsCorrect && !_stage1Complete)
        {
            _stage1Complete = true;
            foreach (var tooltip in _tooltipsToHideOnStage1)
            {
                if (tooltip != null) tooltip.SetActive(false);
            }

            if (_tooltipToShowOnStage1 != null)
            {
                _tooltipToShowOnStage1.SetActive(true);
            }
        }
    }

    private void TriggerWin()
    {
        Debug.Log("HARMONIC PUZZLE SOLVED!");
        _puzzleSolved = true;

        // 1. Audio Changes
        if (_distortedAmbienceSource != null) _distortedAmbienceSource.Stop();
        if (_loopingSource != null) _loopingSource.Stop();

        if (_sfxSource != null && _winningSound != null)
        {
            _sfxSource.PlayOneShot(_winningSound);
        }

        // 2. Material Change
        if (_goldenMaterial != null)
        {
            foreach (Renderer r in _targetRenderers)
            {
                if (r != null) r.material = _goldenMaterial;
            }
        }

        // 3. Final VFX
        if (_winVFX != null)
        {
            _winVFX.gameObject.SetActive(true);
            _winVFX.Play();
        }

        // 4. Final Tooltip
        if (_finalWinTooltip != null)
        {
            _finalWinTooltip.SetActive(true);
        }

        // 5. SHOW FINAL WAVE (NEW)
        if (_finalWaveObject != null)
        {
            _finalWaveObject.SetActive(true);
        }
        if (_waveToHideOnWin != null)
        {
            _waveToHideOnWin.SetActive(false);
        }

        StartCoroutine(PlayFinalClipWithDelay());
    }

    private IEnumerator PlayFinalClipWithDelay()
    {
        yield return new WaitForSeconds(_finalClipDelay);

        if (_sfxSource != null && _finalCompletionClip != null)
        {
            _sfxSource.PlayOneShot(_finalCompletionClip);
        }
    }
}