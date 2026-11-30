using UnityEngine;

// Makes a cube grow from minScale to maxScale and then shrink back, again and again.
public class ScalingObstacle : MonoBehaviour
{
    public float minScale = 1f;
    public float maxScale = 5f;
    public float scaleSpeed = 1f;
    public bool animationEnabled = true;

    private bool growing = true;      // true = growing, false = shrinking
    private float currentScale;

    void Start()
    {
        // make sure the values are valid
        if (minScale <= 0f)
        {
            Debug.LogWarning("minScale must be more than 0. Setting it to 1.");
            minScale = 1f;
        }
        if (maxScale <= minScale)
        {
            Debug.LogWarning("maxScale must be bigger than minScale. Fixing it.");
            maxScale = minScale + 1f;
        }
        if (scaleSpeed <= 0f)
        {
            Debug.LogWarning("scaleSpeed must be positive. Setting it to 1.");
            scaleSpeed = 1f;
        }

        currentScale = minScale;
    }

    void Update()
    {
        if (animationEnabled == false)
        {
            return;
        }

        if (growing)
        {
            currentScale = currentScale + scaleSpeed * Time.deltaTime;
            if (currentScale >= maxScale)
            {
                currentScale = maxScale;   // clamp at the top
                growing = false;
            }
        }
        else
        {
            currentScale = currentScale - scaleSpeed * Time.deltaTime;
            if (currentScale <= minScale)
            {
                currentScale = minScale;   // clamp at the bottom
                growing = true;
            }
        }

        transform.localScale = new Vector3(currentScale, currentScale, currentScale);

        // keep the cube standing on the floor
        transform.position = new Vector3(transform.position.x, currentScale / 2f, transform.position.z);
    }
}
