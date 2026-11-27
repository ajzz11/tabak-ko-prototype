using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraController2D : MonoBehaviour
{
    public static CameraController2D Instance { get; private set; }

    [Header("Follow Target")]
    public Transform playerTarget;
    [Min(0.1f)]
    public float followSmoothSpeed = 7f;
    public Vector2 normalOffset = new Vector2(0f, 0f);

    [Header("Normal Camera Zoom")]
    [Min(0.1f)]
    public float normalOrthoSize = 10f;
    [Min(0.1f)]
    public float zoomSmoothSpeed = 7f;
    public bool useUnscaledTime = true;

    [Header("Interactable Zoom Settings")]
    [Tooltip("Keep unchecked so NPCs, Tabak, and Riddles can zoom in.")]
    public bool disableInteractionZoom = false;
    [Tooltip("Default zoom size used when interacting (smaller = closer zoom).")]
    [Min(0.1f)]
    public float defaultInteractionOrthoSize = 0.5f;
    [Tooltip("Default focus offset when zooming into an interactable (adjust Y to frame above UI panels).")]
    public Vector2 defaultInteractionOffset = new Vector2(0f, -0.25f);
    [Tooltip("If checked, every interactable uses Default Interaction Ortho Size & Offset above instead of its own script values.")]
    public bool overrideAllInteractableZooms = true;
    [Min(0.1f)]
    public float minAllowedOrthoSize = 0.25f;
    [Min(1f)]
    public float maxAllowedOrthoSize = 20f;

    [Header("Level Bounds (Playable Area)")]
    public bool useBounds = true;
    public Vector2 minBounds = new Vector2(-10f, -5f);
    public Vector2 maxBounds = new Vector2(30f, 5f);

    [Header("Wrong-Answer Shake")]
    public float shakeDuration = 0.3f;
    public float shakeMagnitude = 0.45f;

    [Header("Debug")]
    public bool debugLogZoom = false;

    private Camera cam;
    private float targetOrthoSize;
    private bool isZoomingInteraction;
    private Transform focusTarget;
    private Vector2 focusOffset;
    private Vector3 baseCamPos;
    private float shakeTimer;
    private Vector3 shakeOffset;

    public Vector3 ShakeOffset => shakeOffset;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        cam = GetComponent<Camera>();
        cam.orthographic = true;

        if (normalOrthoSize <= 0f)
            normalOrthoSize = cam.orthographicSize > 0f ? cam.orthographicSize : 10f;

        cam.orthographicSize = normalOrthoSize;
        targetOrthoSize = normalOrthoSize;
    }

    void Start()
    {
        if (playerTarget == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTarget = playerObj.transform;
        }

        Vector3 startPos = transform.position;
        if (playerTarget != null)
        {
            startPos = new Vector3(
                playerTarget.position.x + normalOffset.x,
                playerTarget.position.y + normalOffset.y,
                transform.position.z
            );
        }

        baseCamPos = ClampPosition(startPos, cam.orthographicSize);
        transform.position = baseCamPos;
    }

    void LateUpdate()
    {
        if (cam == null) return;
        cam.orthographic = true;

        float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        if (dt <= 0f) dt = 0.016f;
        dt = Mathf.Min(dt, 0.05f);

        float rawDesiredZoom = (!disableInteractionZoom && isZoomingInteraction)
            ? targetOrthoSize
            : normalOrthoSize;

        float clampedDesiredZoom = Mathf.Clamp(rawDesiredZoom, minAllowedOrthoSize, maxAllowedOrthoSize);
        float zoomAlpha = 1f - Mathf.Exp(-zoomSmoothSpeed * dt);

        cam.orthographicSize = Mathf.Lerp(
            cam.orthographicSize,
            clampedDesiredZoom,
            zoomAlpha
        );

        Transform activeTarget = (!disableInteractionZoom && isZoomingInteraction && focusTarget != null)
            ? focusTarget
            : playerTarget;

        Vector2 activeOffset = (!disableInteractionZoom && isZoomingInteraction && focusTarget != null)
            ? focusOffset
            : normalOffset;

        float moveAlpha = 1f - Mathf.Exp(-followSmoothSpeed * dt);

        if (activeTarget != null)
        {
            Vector3 desiredPos = new Vector3(
                activeTarget.position.x + activeOffset.x,
                activeTarget.position.y + activeOffset.y,
                baseCamPos.z
            );

            Vector3 smoothedPos = Vector3.Lerp(
                baseCamPos,
                desiredPos,
                moveAlpha
            );

            smoothedPos.z = baseCamPos.z;
            baseCamPos = ClampPosition(smoothedPos, cam.orthographicSize);
        }
        else
        {
            baseCamPos = ClampPosition(baseCamPos, cam.orthographicSize);
        }

        UpdateShakeOffset(dt);
        transform.position = baseCamPos + shakeOffset;
    }

    private void UpdateShakeOffset(float dt)
    {
        if (shakeTimer > 0f)
        {
            shakeTimer -= dt;
            float progress = shakeDuration > 0f ? Mathf.Clamp01(shakeTimer / shakeDuration) : 0f;
            float currentMag = shakeMagnitude * Mathf.Lerp(0.35f, 1f, progress);

            shakeOffset = new Vector3(
                Random.Range(-1f, 1f) * currentMag,
                Random.Range(-1f, 1f) * currentMag,
                0f
            );

            if (shakeTimer <= 0f)
            {
                shakeTimer = 0f;
                shakeOffset = Vector3.zero;
            }
        }
        else
        {
            shakeOffset = Vector3.zero;
        }
    }

    private Vector3 ClampPosition(Vector3 pos, float currentOrthoSize)
    {
        if (!useBounds) return pos;

        float halfHeight = currentOrthoSize;
        float halfWidth = halfHeight * cam.aspect;

        float minX = minBounds.x + halfWidth;
        float maxX = maxBounds.x - halfWidth;
        float minY = minBounds.y + halfHeight;
        float maxY = maxBounds.y - halfHeight;

        if (minX > maxX)
            pos.x = (minBounds.x + maxBounds.x) * 0.5f;
        else
            pos.x = Mathf.Clamp(pos.x, minX, maxX);

        if (minY > maxY)
            pos.y = (minBounds.y + maxBounds.y) * 0.5f;
        else
            pos.y = Mathf.Clamp(pos.y, minY, maxY);

        return pos;
    }

    public void StartInteractionZoom(Transform target = null)
    {
        if (disableInteractionZoom) return;

        isZoomingInteraction = true;
        targetOrthoSize = Mathf.Clamp(defaultInteractionOrthoSize, minAllowedOrthoSize, maxAllowedOrthoSize);
        focusTarget = target;
        focusOffset = defaultInteractionOffset;

        if (debugLogZoom)
            Debug.Log($"[CameraController2D] StartInteractionZoom -> targetOrthoSize: {targetOrthoSize}, target: {(target != null ? target.name : "Player")}");
    }

    public void StartInteractionZoom(float zoomSize, Transform target = null, Vector2 offset = default)
    {
        if (disableInteractionZoom) return;

        isZoomingInteraction = true;

        if (overrideAllInteractableZooms)
        {
            targetOrthoSize = Mathf.Clamp(defaultInteractionOrthoSize, minAllowedOrthoSize, maxAllowedOrthoSize);
            focusTarget = target;
            focusOffset = defaultInteractionOffset;
        }
        else
        {
            float chosenSize = zoomSize > 0.05f ? zoomSize : defaultInteractionOrthoSize;
            targetOrthoSize = Mathf.Clamp(chosenSize, minAllowedOrthoSize, maxAllowedOrthoSize);
            focusTarget = target;
            focusOffset = offset;
        }

        if (debugLogZoom)
            Debug.Log($"[CameraController2D] StartInteractionZoom (custom) -> targetOrthoSize: {targetOrthoSize}, overrideAll: {overrideAllInteractableZooms}");
    }

    public void EndInteractionZoom()
    {
        isZoomingInteraction = false;
        targetOrthoSize = normalOrthoSize;
        focusTarget = null;
        focusOffset = Vector2.zero;

        if (debugLogZoom)
            Debug.Log($"[CameraController2D] EndInteractionZoom -> returning to normalOrthoSize: {normalOrthoSize}");
    }

    public void ShakeWrongAnswer()
    {
        shakeTimer = shakeDuration;
        Debug.Log($"[CameraController2D] ShakeWrongAnswer -> timer: {shakeTimer}, mag: {shakeMagnitude}");
    }

    void OnDrawGizmosSelected()
    {
        if (!useBounds) return;
        Gizmos.color = Color.yellow;
        Vector3 center = new Vector3(
            (minBounds.x + maxBounds.x) * 0.5f,
            (minBounds.y + maxBounds.y) * 0.5f,
            0f
        );
        Vector3 size = new Vector3(
            Mathf.Abs(maxBounds.x - minBounds.x),
            Mathf.Abs(maxBounds.y - minBounds.y),
            0.1f
        );
        Gizmos.DrawWireCube(center, size);
    }
}