using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [Header("Default Shake Settings")]
    public float defaultDuration = 0.28f;
    public float defaultMagnitude = 0.22f;
    public float shakeFrequency = 28f;

    private Vector3 shakeOffset;
    private Coroutine activeShakeRoutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    void LateUpdate()
    {
        // Remove previous frame's offset before your camera-follow script runs,
        // then re-apply current frame's offset after camera movement finishes.
        if (shakeOffset != Vector3.zero)
        {
            transform.position -= shakeOffset;
            shakeOffset = Vector3.zero;
        }
    }

    public void Shake(float duration = -1f, float magnitude = -1f)
    {
        float dur = duration > 0f ? duration : defaultDuration;
        float mag = magnitude > 0f ? magnitude : defaultMagnitude;

        if (activeShakeRoutine != null)
        {
            StopCoroutine(activeShakeRoutine);
            if (shakeOffset != Vector3.zero)
            {
                transform.position -= shakeOffset;
                shakeOffset = Vector3.zero;
            }
        }

        activeShakeRoutine = StartCoroutine(ShakeRoutine(dur, mag));
    }

    IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;
        float seedX = Random.Range(0f, 100f);
        float seedY = Random.Range(0f, 100f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float damper = 1f - Mathf.Clamp01(elapsed / duration);

            float noiseX = (Mathf.PerlinNoise(seedX, Time.time * shakeFrequency) * 2f - 1f);
            float noiseY = (Mathf.PerlinNoise(seedY, Time.time * shakeFrequency) * 2f - 1f);

            // Apply delta smoothly relative to current camera position
            if (shakeOffset != Vector3.zero)
            {
                transform.position -= shakeOffset;
            }

            shakeOffset = new Vector3(noiseX, noiseY, 0f) * (magnitude * damper);
            transform.position += shakeOffset;

            yield return null;
        }

        if (shakeOffset != Vector3.zero)
        {
            transform.position -= shakeOffset;
            shakeOffset = Vector3.zero;
        }

        activeShakeRoutine = null;
    }
}