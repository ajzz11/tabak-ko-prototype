using UnityEngine;

public class SceneDepthParallax : MonoBehaviour
{
    [Header("Camera Reference (Auto-Finds Main Camera if Empty)")]
    public Transform targetCamera;

    [Header("Camera Parallax (1.0 = Normal World Speed)")]
    [Range(-0.2f, 2f)]
    public float parallaxX = 0.25f;

    [Range(-0.2f, 2f)]
    public float parallaxY = 0.05f;

    public bool lockY = false;

    [Header("Auto Drift (Great for Clouds)")]
    public Vector2 autoDriftSpeed = new Vector2(0.6f, 0f);

    [Header("Smooth Camera Loop")]
    public bool wrapHorizontal = false;

    [Tooltip("If 0 or less, automatically calculates half-width from the target Camera.")]
    public float customWrapHalfWidth = 0f;

    [Tooltip("Extra buffer past the camera edge before wrapping so clouds enter/exit cleanly off-screen.")]
    public float edgePadding = 3f;

    private Camera camComponent;
    private Vector3 lastCameraPos;
    private bool initialized;

    void Start()
    {
        EnsureCamera();
        if (targetCamera != null)
        {
            lastCameraPos = targetCamera.position;
            initialized = true;
        }
    }

    void EnsureCamera()
    {
        if (targetCamera == null && Camera.main != null)
        {
            targetCamera = Camera.main.transform;
        }

        if (targetCamera != null && camComponent == null)
        {
            camComponent = targetCamera.GetComponent<Camera>();
        }
    }

    float GetHalfWidth()
    {
        if (customWrapHalfWidth > 0.1f)
        {
            return customWrapHalfWidth;
        }

        if (camComponent != null && camComponent.orthographic)
        {
            return camComponent.orthographicSize * camComponent.aspect + edgePadding;
        }

        return 14f + edgePadding;
    }

    void LateUpdate()
    {
        if (autoDriftSpeed != Vector2.zero)
        {
            transform.position += new Vector3(autoDriftSpeed.x, autoDriftSpeed.y, 0f) * Time.deltaTime;
        }

        if (!initialized)
        {
            EnsureCamera();
            if (targetCamera == null) return;
            lastCameraPos = targetCamera.position;
            initialized = true;
            return;
        }

        Vector3 currentCameraPos = targetCamera.position;
        Vector3 deltaCam = currentCameraPos - lastCameraPos;

        float moveX = deltaCam.x * (1f - parallaxX);
        float moveY = lockY ? 0f : deltaCam.y * (1f - parallaxY);

        transform.position += new Vector3(moveX, moveY, 0f);

        if (wrapHorizontal && targetCamera != null)
        {
            float halfW = GetHalfWidth();
            float span = halfW * 2f;
            float camX = targetCamera.position.x;
            float relX = transform.position.x - camX;

            // Moving right: wrap left by full span once past the right boundary
            if (autoDriftSpeed.x >= 0f && relX > halfW)
            {
                transform.position = new Vector3(transform.position.x - span, transform.position.y, transform.position.z);
            }
            // Moving left: wrap right by full span once past the left boundary
            else if (autoDriftSpeed.x < 0f && relX < -halfW)
            {
                transform.position = new Vector3(transform.position.x + span, transform.position.y, transform.position.z);
            }
        }

        lastCameraPos = currentCameraPos;
    }
}