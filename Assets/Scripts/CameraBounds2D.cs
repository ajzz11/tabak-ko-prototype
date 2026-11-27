using UnityEngine;

public class CameraBounds2D : MonoBehaviour
{
    public Transform target;
    public float minX = 0f;
    public float maxX = 50f;
    public float minY = 0f;
    public float maxY = 10f;
    public float smoothSpeed = 10f;
    public bool lockY = false;

    private Camera cam;
    private CameraController2D controller2D;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        controller2D = GetComponent<CameraController2D>();
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) target = playerObj.transform;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;
        if (controller2D != null && controller2D.enabled) return;

        float halfHeight = cam != null && cam.orthographic ? cam.orthographicSize : 0f;
        float halfWidth = cam != null && cam.orthographic ? halfHeight * cam.aspect : 0f;

        float clampedMinX = minX + halfWidth;
        float clampedMaxX = Mathf.Max(clampedMinX, maxX - halfWidth);

        float targetX = Mathf.Clamp(target.position.x, clampedMinX, clampedMaxX);
        float desiredY = lockY ? transform.position.y : target.position.y;

        float clampedMinY = minY + halfHeight;
        float clampedMaxY = Mathf.Max(clampedMinY, maxY - halfHeight);
        float targetY = Mathf.Clamp(desiredY, clampedMinY, clampedMaxY);

        Vector3 desiredPos = new Vector3(targetX, targetY, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);
    }
}