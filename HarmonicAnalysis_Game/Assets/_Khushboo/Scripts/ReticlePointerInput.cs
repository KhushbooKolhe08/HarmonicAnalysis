using UnityEngine;
using UnityEngine.UI;

public class ReticlePointerInput : MonoBehaviour
{
    [SerializeField] Image reticleImage;
    [SerializeField] float maxDistance = 10f;
    [SerializeField] float growthSpeed = 4f;
    [SerializeField] float gazeSelectDuration = 2f;

    private Vector3 originalScale;
    private GameObject currentTarget;
    private float gazeTimer = 0f;

    void Start()
    {
        originalScale = reticleImage.transform.localScale;
    }

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxDistance))
        {
            GameObject hitObject = hit.collider.gameObject;

            if (hitObject.CompareTag("GazeTarget"))
            {
                if (currentTarget != hitObject)
                {
                    // New target
                    ResetGaze();
                    currentTarget = hitObject;
                    currentTarget.GetComponent<GazeTarget>().OnGazeEnter();
                }

                gazeTimer += Time.deltaTime;

                if (gazeTimer >= gazeSelectDuration)
                {
                    currentTarget.GetComponent<GazeTarget>().OnGazeSelected();
                    gazeTimer = 0f; // Optional: reset to allow repeated selection
                }

                reticleImage.transform.localScale = Vector3.Lerp(reticleImage.transform.localScale, originalScale * 1.5f, Time.deltaTime * growthSpeed);
                return;
            }
        }

        // Nothing hit or not gaze-interactable
        ResetGaze();
        reticleImage.transform.localScale = Vector3.Lerp(reticleImage.transform.localScale, originalScale, Time.deltaTime * growthSpeed);
    }

    void ResetGaze()
    {
        if (currentTarget)
        {
            currentTarget.GetComponent<GazeTarget>().OnGazeExit();
            currentTarget = null;
        }
        gazeTimer = 0f;
    }
}
