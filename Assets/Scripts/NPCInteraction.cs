using System.Collections;
using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    [Header("Dialogue")]
    public DialogueManager dialogueManager;

    [Header("Camera Zoom Settings")]
    public bool useInteractionZoom = true;
    public float zoomedOrthoSize = 2f;
    public Vector2 cameraFocusOffset = new Vector2(0f, -0.5f);

    private bool playerInRange;
    private bool isTalking;
    private Coroutine talkRoutine;

    void Update()
    {
        if (dialogueManager == null) return;

        if (!isTalking &&
            playerInRange &&
            Input.GetKeyDown(KeyCode.E) &&
            !dialogueManager.IsOpen)
        {
            talkRoutine = StartCoroutine(TalkRoutine());
        }
    }

    IEnumerator TalkRoutine()
    {
        isTalking = true;

        if (useInteractionZoom && CameraController2D.Instance != null)
        {
            CameraController2D.Instance.StartInteractionZoom(zoomedOrthoSize, transform, cameraFocusOffset);
        }

        dialogueManager.StartDialogue(
            "Welcome, traveler! What brings you here?",

            "I want to learn about Pagkamoot.",
            "Pagkamoot is a story worth remembering. " +
            "Its legend carries the memories and traditions " +
            "of our ancestors.",

            "Can you tell me about this place?",
            "This land holds stories from the past. " +
            "Every mountain and river has a story to tell."
        );

        // Wait one frame so DialogueManager.IsOpen is guaranteed to reflect the opened panel
        yield return null;

        while (dialogueManager != null && dialogueManager.IsOpen)
        {
            yield return null;
        }

        EndTalkState();
    }

    private void EndTalkState()
    {
        if (!isTalking) return;

        isTalking = false;
        talkRoutine = null;

        if (CameraController2D.Instance != null)
        {
            CameraController2D.Instance.EndInteractionZoom();
        }
    }

    void OnDisable()
    {
        if (talkRoutine != null)
        {
            StopCoroutine(talkRoutine);
            talkRoutine = null;
        }

        if (isTalking)
        {
            isTalking = false;
            if (CameraController2D.Instance != null)
            {
                CameraController2D.Instance.EndInteractionZoom();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Press E to talk");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}