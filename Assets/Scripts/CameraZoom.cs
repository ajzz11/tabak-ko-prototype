
using UnityEngine;
using System.Collections;

public class CameraZoom : MonoBehaviour
{
    [Header("Camera Settings")]
    public Camera mainCamera;

    [Header("Characters")]
    public Transform player;
    public Transform npc;

    [Header("Zoom Settings")]
    public float zoomSize = 4f;
    public float zoomDuration = 0.6f;
    public float verticalOffset = -0.5f;

    [Header("Camera Follow")]
    public CameraFollow cameraFollowScript;

    private float originalZoom;
    private Coroutine zoomRoutine;

    void Awake()
    {
        if (cameraFollowScript == null)
            cameraFollowScript = GetComponent<CameraFollow>();
    }

    public void ZoomIn()
    {
        if (mainCamera == null || player == null || npc == null)
            return;

        if (zoomRoutine != null)
            StopCoroutine(zoomRoutine);

        // Stop normal player camera following
        if (cameraFollowScript != null)
            cameraFollowScript.StopFollowing();

        originalZoom = mainCamera.orthographicSize;

        // Calculate the center between player and NPC
        Vector3 midpoint = (player.position + npc.position) / 2f;

        Vector3 targetPosition = new Vector3(
            midpoint.x,
            midpoint.y + verticalOffset,
            mainCamera.transform.position.z
        );

        zoomRoutine = StartCoroutine(
            SmoothCamera(targetPosition, zoomSize)
        );
    }

    public void ZoomOut()
    {
        if (mainCamera == null)
            return;

        if (zoomRoutine != null)
            StopCoroutine(zoomRoutine);

        zoomRoutine = StartCoroutine(ReturnCamera());
    }

    IEnumerator SmoothCamera(Vector3 targetPosition, float targetZoom)
    {
        Vector3 startPosition = mainCamera.transform.position;
        float startZoom = mainCamera.orthographicSize;

        float elapsed = 0f;

        while (elapsed < zoomDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f, 1f, elapsed / zoomDuration
            );

            mainCamera.transform.position = Vector3.Lerp(
                startPosition, targetPosition, t
            );

            mainCamera.orthographicSize = Mathf.Lerp(
                startZoom, targetZoom, t
            );

            yield return null;
        }

        mainCamera.transform.position = targetPosition;
        mainCamera.orthographicSize = targetZoom;

        zoomRoutine = null;
    }

    IEnumerator ReturnCamera()
    {
        Vector3 startPosition = mainCamera.transform.position;
        float startZoom = mainCamera.orthographicSize;

        // Get the player's current camera-follow position
        Vector3 targetPosition = cameraFollowScript != null
            ? cameraFollowScript.GetFollowPosition()
            : new Vector3(
                player.position.x,
                player.position.y,
                mainCamera.transform.position.z
            );

        float elapsed = 0f;

        while (elapsed < zoomDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f, 1f, elapsed / zoomDuration
            );

            mainCamera.transform.position = Vector3.Lerp(
                startPosition, targetPosition, t
            );

            mainCamera.orthographicSize = Mathf.Lerp(
                startZoom, originalZoom, t
            );

            yield return null;
        }

        // Set exact final camera position
        mainCamera.transform.position = targetPosition;
        mainCamera.orthographicSize = originalZoom;

        // Resume following only after returning
        if (cameraFollowScript != null)
            cameraFollowScript.ResumeFollowing();

        zoomRoutine = null;
    }
}
