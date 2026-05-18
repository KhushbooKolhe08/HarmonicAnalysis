using System.Collections;
using UnityEngine;

public class BlockScaleManager : MonoBehaviour
{
    [Tooltip("The size to grow to.")]
    [SerializeField] private Vector3 _targetScale = new Vector3(1.5f, 1.5f, 1.5f);

    [Tooltip("How fast it scales (higher is faster).")]
    [SerializeField] private float _speed = 5.0f;

    private Vector3 _originalScale;

    private void Start()
    {
        _originalScale = transform.localScale;
    }

    // Call this to animate UP
    public void ScaleUp()
    {
        StopAllCoroutines(); // Stop any running animation so they don't fight
        StartCoroutine(AnimateScale(_targetScale));
    }

    // Call this to animate DOWN (Reset)
    public void ScaleDown()
    {
        StopAllCoroutines();
        StartCoroutine(AnimateScale(_originalScale));
    }

    private IEnumerator AnimateScale(Vector3 target)
    {
        // While we are not close enough to the target size...
        while (Vector3.Distance(transform.localScale, target) > 0.01f)
        {
            // Lerp moves the value smoothly from A to B
            transform.localScale = Vector3.Lerp(transform.localScale, target, Time.deltaTime * _speed);
            yield return null; // Wait for the next frame
        }

        // Snap to exact value at the very end to be precise
        transform.localScale = target;
    }
}