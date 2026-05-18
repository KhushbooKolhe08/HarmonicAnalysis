using System.Collections;

using System.Collections.Generic;

using System.Linq;

using UnityEngine;

using Oculus.Interaction;

[RequireComponent(typeof(AudioSource))]

public class SnapTagValidator : MonoBehaviour

{

    [Header("1. Core Setup")]

    [Tooltip("Drag the Snap Interactable from THIS object.")]

    [SerializeField] private SnapInteractable _snapZone;



    [Tooltip("The tag this specific zone needs.")]

    [SerializeField] private string _requiredTag = "CorrectItem";



    [Header("2. Correct Snap Feedback")]

    [Tooltip("Object to TURN ON when correct (e.g., Green Light).")]

    [SerializeField] private GameObject _successObject;
    [SerializeField] private GameObject _successObject2;
    [SerializeField] private GameObject _successObject3;



    [Tooltip("Object to TURN OFF when correct (Optional).")]

    [SerializeField] private GameObject _prevObject;



    [Tooltip("Sound to play when correct.")]

    [SerializeField] private AudioClip _correctSound;



    [Tooltip("Particles to play IMMEDIATELY upon correct snap.")]

    [SerializeField] private ParticleSystem _correctParticles; // <--- NEW FEATURE



    [Header("3. Incorrect Snap Feedback")]

    [Tooltip("The 'Incorrect' Tooltip to show when the WRONG item is snapped.")]

    [SerializeField] private GameObject _incorrectTooltip;



    [Tooltip("Sound to play when incorrect.")]

    [SerializeField] private AudioClip _incorrectSound;



    [Header("4. Puzzle Group (The 3 Blocks)")]

    [Tooltip("Drag ALL 3 SnapTagValidators involved in this puzzle here.")]

    [SerializeField] private List<SnapTagValidator> _puzzleGroup;



    [Header("5. Final Win Sequence")]

    [Tooltip("The 3 Tooltips to show ONE BY ONE when the whole puzzle is done.")]

    [SerializeField] private List<GameObject> _finalWinTooltips;



    [Tooltip("How fast the final tooltips appear (in seconds). Lower number = Faster.")]

    [SerializeField] private float _sequenceDelay = 2.0f; // <--- NEW FEATURE

    private AudioSource _audioSource;

   

    public bool IsCorrectlySnapped { get; private set; } = false;



    private void Awake()

    {

        _audioSource = GetComponent<AudioSource>();

    }

    private void OnEnable()

    {

        if (_snapZone != null) _snapZone.WhenStateChanged += HandleStateChanged;

    }

    private void OnDisable()

    {

        if (_snapZone != null) _snapZone.WhenStateChanged -= HandleStateChanged;

    }

    private void HandleStateChanged(InteractableStateChangeArgs args)

    {

        // === CASE 1: Object Snapped In ===

        if (args.NewState == InteractableState.Select)

        {

            var interactor = _snapZone.SelectingInteractors.FirstOrDefault();



            if (interactor != null)

            {

                // Check Tag on Object OR Parent

                bool isMatch = interactor.gameObject.CompareTag(_requiredTag) ||

                              (interactor.gameObject.transform.parent != null && interactor.gameObject.transform.parent.CompareTag(_requiredTag));



                if (isMatch)

                {

                    HandleCorrectSnap();

                }

                else

                {

                    HandleIncorrectSnap();
                    // 1. Get the Tag of the object we are moving (the Parent)
                    string blockTag = interactor.transform.parent.tag; 
                    string targetResetTag = "";

                    // 2. Switch based on the Tag to pick the correct Home
                    switch (blockTag)
                    {
                        case "ConstantTerm": targetResetTag = "ResetPos1"; break;
                        case "Block2": targetResetTag = "ResetPos2"; break;
                        case "Block3": targetResetTag = "ResetPos3"; break;
                        case "CosineTerm": targetResetTag = "ResetPos4"; break;
                        case "Block5": targetResetTag = "ResetPos5"; break;
                        case "Block6": targetResetTag = "ResetPos6"; break;
                        case "Block7": targetResetTag = "ResetPos7"; break;
                        case "SineTerm": targetResetTag = "ResetPos8"; break;
                        case "Tanx": targetResetTag = "TanPos"; break;
                        case "Sinex": targetResetTag = "sinPos"; break;
                        default: Debug.LogWarning("No reset position defined for tag: " + blockTag); break;
                    }

                    // 3. Find the Target and Move
                    if (!string.IsNullOrEmpty(targetResetTag))
                    {
                        GameObject resetTarget = GameObject.FindGameObjectWithTag(targetResetTag);
                        if (resetTarget != null)
                        {
                            interactor.transform.parent.position = resetTarget.transform.position;
                            interactor.transform.parent.rotation = resetTarget.transform.rotation;
                            Debug.Log("Moving " + blockTag + " to " + targetResetTag);
                        }
                    }
                    
                }

            }

        }

        // === CASE 2: Object Removed ===

        else if (args.PreviousState == InteractableState.Select)

        {

            IsCorrectlySnapped = false;

        }

    }

     private void HandleCorrectSnap()

    {

        Debug.Log($"Correct item in {_snapZone.gameObject.name}");

        IsCorrectlySnapped = true;



        // 1. Set Active Success Object

        if (_successObject != null) _successObject.SetActive(true);
        if (_successObject2 != null) _successObject2.SetActive(true);
        if (_successObject3 != null) _successObject3.SetActive(true);



        // 2. Set Inactive Previous Object

        if (_prevObject != null) _prevObject.SetActive(false);



        // 3. Play Audio

        if (_audioSource != null && _correctSound != null)

        {

            _audioSource.PlayOneShot(_correctSound);

        }



        // 4. Play Particles (NEW)

        if (_correctParticles != null)

        {

            _correctParticles.gameObject.SetActive(true); // Ensure object is active

            _correctParticles.Play();

        }



        // 5. Check if the WHOLE puzzle is done

        CheckIfPuzzleComplete();

    }



    private void HandleIncorrectSnap()

    {

        Debug.Log($"Wrong item in {_snapZone.gameObject.name}");

        IsCorrectlySnapped = false;



        // 1. Show Incorrect Tooltip

        if (_incorrectTooltip != null)

        {

            _incorrectTooltip.SetActive(true);

            StopCoroutine(nameof(HideTooltipAfterDelay));

            StartCoroutine(HideTooltipAfterDelay(2.0f));

        }



        // 2. Eject the object

        StartCoroutine(EjectRoutine());



        // 3. Play Audio

        if (_audioSource != null && _incorrectSound != null)

        {

            _audioSource.PlayOneShot(_incorrectSound);

        }

    }



    private void CheckIfPuzzleComplete()

    {

        if (_puzzleGroup == null || _puzzleGroup.Count == 0) return;



        foreach (var zone in _puzzleGroup)

        {

            if (zone == null || !zone.IsCorrectlySnapped) return;

        }



        Debug.Log("ALL BLOCKS CORRECT! Starting Sequence...");

        StartCoroutine(PlayFinalSequence());

    }

    private IEnumerator PlayFinalSequence()
    {
        yield return new WaitForSeconds(0.5f);

        foreach (GameObject tooltip in _finalWinTooltips)
        {
            if (tooltip != null)
            {
                tooltip.SetActive(true);
                yield return new WaitForSeconds(_sequenceDelay); 
            }
        }
    }

private IEnumerator EjectRoutine()
    {
        yield return new WaitForEndOfFrame();
        _snapZone.enabled = false; 
        yield return new WaitForSeconds(0.5f);
        _snapZone.enabled = true; 
    }

    private IEnumerator HideTooltipAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (_incorrectTooltip != null) _incorrectTooltip.SetActive(false);
    }
}

