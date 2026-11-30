using UnityEngine;

// Moves a cube back and forth between pointA and pointB.
public class MovingObstacle : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float moveSpeed = 2f;
    public bool animationEnabled = true;

    private bool movingToB = true;    // which way are we going?

    void Start()
    {
        if (pointA == null || pointB == null)
        {
            Debug.LogError("Please assign pointA and pointB in the Inspector.");
            animationEnabled = false;
            return;
        }
        if (moveSpeed <= 0f)
        {
            Debug.LogWarning("moveSpeed must be positive. Setting it to 1.");
            moveSpeed = 1f;
        }

        transform.position = pointA.position;
    }

    void Update()
    {
        if (animationEnabled == false)
        {
            return;
        }

        Vector3 target;
        if (movingToB)
        {
            target = pointB.position;
        }
        else
        {
            target = pointA.position;
        }

        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        // when we reach the end point, turn around
        if (transform.position == target)
        {
            movingToB = !movingToB;
        }
    }
}
