using UnityEngine;
using UnityEngine.U2D;

public class WaterSpring : MonoBehaviour
{
    public float velocity = 0f;
    public float force = 0f;
    public float height = 0f;
    public float targetHeight = 0f;
    public float resistance = 40f;
    public float maxImpactVelocity = 12f;
    public float splashCooldown = 0.12f;

    private int waveIndex;
    private SpriteShapeController spriteShapeController;
    private float lastSplashTime = -999f;

    public void Init(SpriteShapeController controller, int index)
    {
        spriteShapeController = controller;
        waveIndex = index;

        velocity = 0f;
        force = 0f;
        targetHeight = transform.localPosition.y;
        height = targetHeight;
        lastSplashTime = -999f;
    }

    public void SpringUpdate(float stiffness, float dampening)
    {
        height = transform.localPosition.y;
        float displacement = targetHeight - height;
        force = -stiffness * displacement;

        float loss = -dampening * velocity;
        force += loss;

        velocity += force * Time.fixedDeltaTime;
        transform.localPosition = new Vector3(
            transform.localPosition.x,
            transform.localPosition.y + velocity * Time.fixedDeltaTime,
            transform.localPosition.z
        );
    }

    public void WavePointUpdate()
    {
        if (spriteShapeController == null) return;

        Spline spline = spriteShapeController.spline;
        int splineIndex = waveIndex + 2; // After bottom-left (0) and top-left (1)
        if (splineIndex >= 0 && splineIndex < spline.GetPointCount())
        {
            Vector3 pos = spline.GetPosition(splineIndex);
            spline.SetPosition(splineIndex, new Vector3(pos.x, transform.localPosition.y, pos.z));
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && !other.CompareTag("falling object")) return;
        if (Time.time - lastSplashTime < splashCooldown) return;

        lastSplashTime = Time.time;

        Rigidbody2D rb = other.attachedRigidbody;
        float impactVelocity = rb != null ? rb.linearVelocity.y : -4f;

        // Kung naglalakad lang nang pahalang ang player (linearVelocity.y malapit sa 0), bigyan ng banayad na ripple
        if (Mathf.Abs(impactVelocity) < 0.5f)
        {
            impactVelocity = -2.5f;
        }

        float clampedImpact = Mathf.Clamp(impactVelocity, -maxImpactVelocity, maxImpactVelocity);
        velocity += clampedImpact / Mathf.Max(1f, resistance);
    }
}