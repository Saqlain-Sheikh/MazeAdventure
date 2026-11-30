using UnityEngine;

// Keeps rotating an object around the chosen axis.
public class RotatingObstacle : MonoBehaviour
{
    public Vector3 rotationAxis = Vector3.up;
    public float rotationSpeed = 60f;     // degrees per second
    public bool animationEnabled = true;

    void Start()
    {
        if (rotationAxis == Vector3.zero)
        {
            Debug.LogWarning("rotationAxis cannot be zero. Using the Y axis.");
            rotationAxis = Vector3.up;
        }
        if (rotationSpeed <= 0f)
        {
            Debug.LogWarning("rotationSpeed must be positive. Setting it to 60.");
            rotationSpeed = 60f;
        }
    }

    void Update()
    {
        if (animationEnabled == false)
        {
            return;
        }

        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime);
    }
}
