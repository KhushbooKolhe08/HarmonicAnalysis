using UnityEngine;

public class CubeRayActions : MonoBehaviour
{
    private Quaternion _originalRotation;

    void Start()
    {
        _originalRotation = transform.rotation;
    }

    // Called by Ray Interactable's "When Hovered" event
    public void OnHover()
    {
        // Rotate 45 degrees around Y axis
        transform.rotation = _originalRotation * Quaternion.Euler(0f, 45f, 0f);
    }

    // Called by Ray Interactable's "When Unhovered" event
    public void OnHoverOut()
    {
        // Rotate 45 degrees around Z axis
        transform.rotation = _originalRotation * Quaternion.Euler(0f, 0f, 45f);
    }

    // Called by Ray Interactable's "When Selected" event
    public void OnSelect()
    {
        ApplyRandomColor();
    }

    private void ApplyRandomColor()
    {
        var renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = Random.ColorHSV(0f, 1f, 0.6f, 1f, 0.6f, 1f);
        }
    }
}
