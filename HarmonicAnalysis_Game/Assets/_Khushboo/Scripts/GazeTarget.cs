using UnityEngine;

public class GazeTarget : MonoBehaviour
{
    private Material originalMaterial;
    [SerializeField] Material highlightMaterial;

    void Start()
    {
        originalMaterial = GetComponent<Renderer>().material;
    }

    public void OnGazeEnter()
    {
        if (highlightMaterial)
            GetComponent<Renderer>().material = highlightMaterial;
    }

    public void OnGazeExit()
    {
        GetComponent<Renderer>().material = originalMaterial;
    }

    public void OnGazeSelected()
    {
        Debug.Log($"{gameObject.name} was selected by gaze!");
        // Example Action: make it spin or scale
        transform.localScale *= 1.1f;
    }
}
