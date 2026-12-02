using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public float mouseSensitivity = 200f;
    public Vector3 offset = new Vector3(0, 2, -4);

    float yRotation = 0f;

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        yRotation += mouseX;

        // Rotate camera pivot
        transform.rotation = Quaternion.Euler(0f, yRotation, 0f);

        // 🔥 ROTATE PLAYER ALSO
        target.rotation = Quaternion.Euler(0f, yRotation, 0f);
    }

    void LateUpdate()
    {
        transform.position = target.position + transform.rotation * offset;
    }
}