using UnityEngine;

public class ObjectMovement : MonoBehaviour
{
    [SerializeField] float speed=15f;
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
}
