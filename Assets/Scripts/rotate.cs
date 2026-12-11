
using UnityEngine;

public class ObjectRotator : MonoBehaviour
{
    public Vector3 rotationAxis = Vector3.up;
    public float rotationSpeed = -5000f;

    void Update()
    {
        // Spins extremely fast in the opposite direction
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
    }
}
