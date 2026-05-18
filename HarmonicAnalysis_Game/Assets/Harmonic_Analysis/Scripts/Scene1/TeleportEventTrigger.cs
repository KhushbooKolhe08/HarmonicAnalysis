using System.Collections;
using UnityEngine;
using Oculus.Interaction;
using Oculus.Interaction.Locomotion;

[RequireComponent(typeof(AudioSource))]
public class TeleportEventTrigger : MonoBehaviour
{
    [Header("Setup")]
    [Tooltip("Drag the TeleportInteractable (the floor or anchor) here.")]
    [SerializeField] private TeleportInteractable _teleportAnchor;

    [Header("On Teleport Arrival")]
    [Tooltip("The sound to play when the player arrives.")]
    [SerializeField] private AudioClip _arrivalSound;

    [Tooltip("The GameObject to ENABLE when the player arrives (e.g., Tooltip, Puzzle).")]
    [SerializeField] private GameObject _objectToEnable;

    [Tooltip("How long to wait (in seconds) before triggering the sound/object.")]
    [SerializeField] private float _delay = 0.5f;

    [Tooltip("If true, the action only happens the FIRST time they teleport here.")]
    [SerializeField] private bool _triggerOnce = true;

    private AudioSource _audioSource;
    private bool _hasTriggered = false;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        if (_teleportAnchor != null)
        {
            // This event fires when the user releases the teleport button to jump
            _teleportAnchor.WhenSelectingInteractorViewRemoved += OnTeleportComplete;
        }
    }

    private void OnDisable()
    {
        if (_teleportAnchor != null)
        {
            _teleportAnchor.WhenSelectingInteractorViewRemoved -= OnTeleportComplete;
        }
    }

    private void OnTeleportComplete(IInteractorView interactor)
    {
        if (_triggerOnce && _hasTriggered) return;

        StartCoroutine(TriggerRoutine());
    }

    private IEnumerator TriggerRoutine()
    {
        yield return new WaitForSeconds(_delay);

        // 1. Play Sound
        if (_arrivalSound != null && _audioSource != null)
        {
            _audioSource.PlayOneShot(_arrivalSound);
        }

        // 2. Enable Object
        if (_objectToEnable != null)
        {
            _objectToEnable.SetActive(true);
        }

        _hasTriggered = true;
        Debug.Log($"Teleport Event Triggered on {_teleportAnchor.gameObject.name}");
    }
}