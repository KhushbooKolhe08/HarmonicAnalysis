using UnityEngine;
using UnityEngine.UI; // Required to talk to the Button component

public class OneTimeButton : MonoBehaviour
{
    private Button _myButton;

    private void Awake()
    {
        _myButton = GetComponent<Button>();
    }

    private void Start()
    {
        if (_myButton != null)
        {
            // Automatically listen for the click. 
            // When clicked, run the 'DisableMe' function.
            _myButton.onClick.AddListener(DisableMe);
        }
    }

    private void DisableMe()
    {
        if (_myButton != null)
        {
            _myButton.interactable = false; // This makes it unclickable and visually "disabled"
        }
    }
}