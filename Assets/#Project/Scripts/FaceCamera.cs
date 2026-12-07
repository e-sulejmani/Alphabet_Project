using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    public Camera playerCamera;
    private void LateUpdate()
    {
        Vector3 cameraPosition = playerCamera.transform.position;
        cameraPosition.y = transform.position.y;
        transform.LookAt(cameraPosition);
        transform.Rotate(0f, 180f, 0f);
    }
}
