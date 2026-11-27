using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class RandomBirdAudio : MonoBehaviour
{
    [Header("Bird Clips")]
    public AudioClip[] birdClips;

    [Header("Random Interval (Seconds)")]
    public float minDelay = 4f;
    public float maxDelay = 12f;

    [Header("Optional Pitch Variation")]
    public float minPitch = 0.95f;
    public float maxPitch = 1.05f;

    private AudioSource audioSource;
    private float timer;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        ResetTimer();
    }

    void Update()
    {
        if (birdClips == null || birdClips.Length == 0) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            PlayRandomBird();
            ResetTimer();
        }
    }

    void PlayRandomBird()
    {
        int index = Random.Range(0, birdClips.Length);
        AudioClip clip = birdClips[index];
        if (clip == null) return;

        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(clip);
    }

    void ResetTimer()
    {
        float low = Mathf.Min(minDelay, maxDelay);
        float high = Mathf.Max(minDelay, maxDelay);
        timer = Random.Range(low, high);
    }
}