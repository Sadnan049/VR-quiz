using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 6f, -9f); // up and behind the box
    public float positionSmoothness = 8f;
    public float rotationSmoothness = 6f;
    public float lookHeight = 1f; // aim slightly above the box's center

    void LateUpdate()
    {
        if (target == null) return;

        // Only use the box's turning (yaw), so the camera never tilts with it
        Quaternion yaw = Quaternion.Euler(0f, target.eulerAngles.y, 0f);

        Vector3 desiredPos = target.position + yaw * offset;
        transform.position = Vector3.Lerp(
            transform.position, desiredPos, positionSmoothness * Time.deltaTime);

        Vector3 lookPoint = target.position + Vector3.up * lookHeight;
        Quaternion desiredRot = Quaternion.LookRotation(lookPoint - transform.position);
        transform.rotation = Quaternion.Slerp(
            transform.rotation, desiredRot, rotationSmoothness * Time.deltaTime);
    }
}