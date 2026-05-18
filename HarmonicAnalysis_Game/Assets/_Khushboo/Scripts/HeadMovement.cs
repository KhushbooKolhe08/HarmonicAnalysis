using UnityEngine;

public class HeadMovement : MonoBehaviour
{
    [SerializeField] Transform centerEye;
    [SerializeField] float speed = 1.5f;

    void Update()
    {
        Vector2 input = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);
        Vector3 moveDirection = centerEye.forward * input.y + centerEye.right * input.x;
        moveDirection.y = 0;
        transform.position += moveDirection * speed * Time.deltaTime;
    }
}
