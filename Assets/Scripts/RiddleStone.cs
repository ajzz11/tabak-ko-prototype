using System.Collections;
using UnityEngine;
using TMPro;

[RequireComponent(typeof(Collider2D))]
public class RiddleStone : MonoBehaviour
{
    public enum ChoiceLetter
    {
        A = 0,
        B = 1,
        C = 2,
        D = 3
    }

    [Header("Stone & Riddle Content")]
    public string inscriptionTitle = "Ancient Inscription";
    [TextArea(2, 4)]
    public string riddleQuestion = "In Bicolano folklore and the legend of Tabak ko, what does the blade symbolize when defending one's homeland?";
    public string[] choices = new string[4]
    {
        "A symbol of foreign conquest and tribute",
        "A traditional Bicolano blade tied to courage, livelihood, and protecting the land",
        "A ceremonial tool used only during harvest festivals",
        "A mountain spirit that lives inside volcanic stone"
    };
    public ChoiceLetter correctAnswer = ChoiceLetter.B;

    [TextArea(2, 4)]
    public string discoveryExplanation = "Forged by skilled Bicolano smiths, the tabak represents both everyday livelihood and steadfast defense of heritage.";

    [Header("Optional Encyclopedia Link")]
    public string encyclopediaEntryId = "legend_of_tabak_ko";

    [Header("Camera Zoom Settings")]
    public bool useInteractionZoom = true;
    public float zoomedOrthoSize = 3f;
    public Vector2 cameraFocusOffset = new Vector2(0f, -0.5f);

    [Header("Interaction Prompt")]
    public string promptText = "[E] Read Inscription";
    public Vector3 promptOffset = new Vector3(0f, 1.4f, 0f);
    public float promptBobSpeed = 4f;
    public float promptBobHeight = 0.08f;

    [Header("Completion State")]
    public bool isCompleted;

    private bool playerInRange;
    private bool isReading;
    private bool riddleFinishedThisSession;

    private GameObject promptObj;
    private Vector3 promptBaseLocalPos;

    private MonoBehaviour[] disabledPlayerScripts;
    private Rigidbody2D playerRb;

    void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void Awake()
    {
        CreatePromptObject();
    }

    void Update()
    {
        if (isCompleted)
        {
            if (promptObj != null && promptObj.activeSelf) promptObj.SetActive(false);
            return;
        }

        if (playerInRange && !isReading && promptObj != null)
        {
            if (!promptObj.activeSelf) promptObj.SetActive(true);
            float bob = Mathf.Sin(Time.time * promptBobSpeed) * promptBobHeight;
            promptObj.transform.localPosition = promptBaseLocalPos + new Vector3(0f, bob, 0f);
        }
        else if (promptObj != null && promptObj.activeSelf)
        {
            promptObj.SetActive(false);
        }

        if (!isReading && playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(BeginInscriptionReading());
        }
    }

    private void CreatePromptObject()
    {
        promptObj = new GameObject("RiddlePrompt");
        promptObj.transform.SetParent(transform, false);
        promptObj.transform.localPosition = promptOffset;
        promptBaseLocalPos = promptOffset;

        TextMeshPro tmp = promptObj.AddComponent<TextMeshPro>();
        tmp.text = promptText;
        tmp.fontSize = 4.2f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = new Color(1f, 0.88f, 0.45f, 1f);
        tmp.outlineWidth = 0.25f;
        tmp.outlineColor = Color.black;

        MeshRenderer mr = promptObj.GetComponent<MeshRenderer>();
        if (mr != null) mr.sortingOrder = 30;

        promptObj.SetActive(false);
    }

    private IEnumerator BeginInscriptionReading()
    {
        isReading = true;
        riddleFinishedThisSession = false;

        if (promptObj != null) promptObj.SetActive(false);

        if (useInteractionZoom && CameraController2D.Instance != null)
        {
            CameraController2D.Instance.StartInteractionZoom(zoomedOrthoSize, transform, cameraFocusOffset);
        }

        // Freeze player movement without touching your player script
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerRb = player.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
                playerRb.linearVelocity = Vector2.zero;
            }

            disabledPlayerScripts = player.GetComponents<MonoBehaviour>();
            foreach (var script in disabledPlayerScripts)
            {
                if (script != null && script.enabled)
                {
                    script.enabled = false;
                }
            }
        }

        if (RiddleUIManager.Instance != null)
        {
            RiddleUIManager.Instance.OpenRiddle(
                inscriptionTitle,
                riddleQuestion,
                choices,
                EvaluateAnswer,
                OnRiddleClosed
            );
        }
        else
        {
            Debug.LogWarning("RiddleUIManager.Instance not found in scene!");
            riddleFinishedThisSession = true;
        }

        while (!riddleFinishedThisSession)
        {
            yield return null;
        }

        if (CameraController2D.Instance != null)
        {
            CameraController2D.Instance.EndInteractionZoom();
        }

        // Restore player movement unless player died during the riddle
        PlayerHealth hp = player != null ? player.GetComponent<PlayerHealth>() : null;
        bool playerDied = hp != null && hp.IsDead();

        if (!playerDied && disabledPlayerScripts != null)
        {
            foreach (var script in disabledPlayerScripts)
            {
                if (script != null) script.enabled = true;
            }
        }

        isReading = false;
    }

    private void EvaluateAnswer(int chosenIndex)
    {
        if (isCompleted) return;

        if (chosenIndex == (int)correctAnswer)
        {
            isCompleted = true;

            if (!string.IsNullOrEmpty(encyclopediaEntryId) && EncyclopediaDatabase.Instance != null)
            {
                EncyclopediaDatabase.Instance.UnlockEntry(encyclopediaEntryId);
            }

            if (RiddleUIManager.Instance != null)
            {
                RiddleUIManager.Instance.ShowCorrectFeedback(chosenIndex, discoveryExplanation);
            }
        }
        else
        {
            if (CameraController2D.Instance != null)
            {
                Debug.Log("[RiddleStone] Calling CameraController2D.ShakeWrongAnswer()");
                CameraController2D.Instance.ShakeWrongAnswer();
            }
            else
            {
                Debug.LogWarning("[RiddleStone] CameraController2D.Instance is NULL!");
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                PlayerHealth hp = player.GetComponent<PlayerHealth>();
                if (hp != null)
                {
                    hp.TakeWrongAnswerDamage();

                    // If health hit 0, close the riddle UI so PlayerDeathManager takes over cleanly
                    if (hp.IsDead() && RiddleUIManager.Instance != null)
                    {
                        RiddleUIManager.Instance.CloseRiddle();
                        return;
                    }
                }
            }

            if (RiddleUIManager.Instance != null)
            {
                RiddleUIManager.Instance.ShowWrongFeedback(chosenIndex);
            }
        }
    }

    private void OnRiddleClosed()
    {
        riddleFinishedThisSession = true;
    }

    void OnDisable()
    {
        if (isReading && CameraController2D.Instance != null)
        {
            CameraController2D.Instance.EndInteractionZoom();
        }
        isReading = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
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