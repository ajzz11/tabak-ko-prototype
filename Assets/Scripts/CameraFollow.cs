
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;

    [Header("Camera Settings")]
    public float followSpeed = 5f;
    public float yOffset = 4f;
    public float zPosition = -10f;

    private bool isFollowing = true;

    void LateUpdate()
    {
        if (!isFollowing || target == null)
            return;

        transform.position = Vector3.Lerp(
            transform.position,
            GetFollowPosition(),
            1f - Mathf.Exp(-followSpeed * Time.deltaTime)
        );
    }

    // Returns the exact position the camera should follow
    public Vector3 GetFollowPosition()
    {
        return new Vector3(
            target.position.x,
            target.position.y + yOffset,
            zPosition
        );
    }

    public void StopFollowing()
    {
        isFollowing = false;
    }

    public void ResumeFollowing()
    {
        isFollowing = true;
    }
}
