using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;

    [Header("Ground Check Settings")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Footstep & Jump Audio")]
    public AudioSource footstepSource;
    public AudioClip[] footstepClips;
    public AudioClip jumpClip;
    public float stepInterval = 0.35f;

    private Rigidbody2D rb;
    private float moveInput;
    private bool isGrounded;
    private float stepTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (footstepSource == null)
        {
            footstepSource = GetComponent<AudioSource>();
        }
    }

    void Update()
    {
        // Read horizontal input (-1 for Left/A, +1 for Right/D, 0 for none)
        moveInput = Input.GetAxisRaw("Horizontal");

        // Check if the groundCheck point is touching anything on the groundLayer
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }

        // Jump when Space is pressed and the player is grounded
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            stepTimer = 0f;
            PlayJumpSound();
        }

        HandleFootsteps();
    }

    void PlayJumpSound()
    {
        if (footstepSource == null || jumpClip == null) return;

        footstepSource.pitch = Random.Range(0.95f, 1.05f);
        footstepSource.PlayOneShot(jumpClip);
    }

    void HandleFootsteps()
    {
        bool isMovingHorizontally = Mathf.Abs(moveInput) > 0.1f;

        if (isGrounded && isMovingHorizontally)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                PlayFootstepSound();
                stepTimer = stepInterval;
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }

    void PlayFootstepSound()
    {
        if (footstepSource == null || footstepClips == null || footstepClips.Length == 0) return;

        int index = Random.Range(0, footstepClips.Length);
        AudioClip clip = footstepClips[index];
        if (clip == null) return;

        footstepSource.pitch = Random.Range(0.95f, 1.05f);
        footstepSource.PlayOneShot(clip);
    }

    void FixedUpdate()
    {
        // Apply horizontal movement smoothly with physics
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    void OnDrawGizmosSelected()
    {
        // Draw a helper circle in the Scene view so you can see the ground check area
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}