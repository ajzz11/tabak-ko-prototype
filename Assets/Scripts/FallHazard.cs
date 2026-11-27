using UnityEngine;

public class FallHazard : MonoBehaviour
{
    [Header("Respawn & Damage")]
    [SerializeField] private Transform safeRespawnPoint;
    [SerializeField] private int halfHeartDamage = 2; // 4 units = 1 full heart, 2 units = 1/2 heart
    [SerializeField] private float retriggerCooldown = 0.5f;

    private float nextTriggerTime;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (Time.time < nextTriggerTime) return;
        if (!other.CompareTag("Player")) return;

        nextTriggerTime = Time.time + retriggerCooldown;

        // 1. Apply half-heart damage to PlayerHealth
        var health = other.GetComponentInParent<PlayerHealth>();
        if (health != null)
        {
            // Adjust this method name if your PlayerHealth uses TakeDamage(float) or Damage(int)
            health.TakeDamage(halfHeartDamage);
        }

        // 2. Reset velocity and move Player to SafeRespawnPoint
        Rigidbody2D rb = other.attachedRigidbody != null
            ? other.attachedRigidbody
            : other.GetComponentInParent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        Transform playerRoot = rb != null ? rb.transform : other.transform;
        if (safeRespawnPoint != null)
        {
            playerRoot.position = safeRespawnPoint.position;
        }
    }
}