using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(BoxCollider2D))]
public class PickupTabak : MonoBehaviour
{
    [Header("Item Info")]
    public string itemTitle = "Tabak (Bolo)";
    [TextArea(2, 4)]
    public string itemDescription = "A traditional forged blade from Tabaco. Sharp, sturdy, and essential for clearing paths ahead.";
    public string encyclopediaEntryId = "tabak_bolo";

    [Header("Camera Zoom Settings")]
    public bool useInteractionZoom = true;
    public float zoomedOrthoSize = 5.5f;
    public Vector2 cameraFocusOffset = new Vector2(0f, 0.25f);

    [Header("Optional References")]
    public GameObject customDescriptionPanel;
    public AudioClip pickupClip;

    private bool playerInRange;
    private bool inspecting;
    private bool collected;

    private MonoBehaviour[] disabledPlayerScripts;
    private Rigidbody2D playerRb;
    private GameObject generatedPanel;

    void Reset()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
    }

    void Update()
    {
        if (collected) return;

        if (!inspecting && playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(InspectAndPickupRoutine());
        }
        else if (inspecting && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
        {
            inspecting = false;
        }
    }

    IEnumerator InspectAndPickupRoutine()
    {
        inspecting = true;

        if (pickupClip != null)
        {
            AudioSource.PlayClipAtPoint(pickupClip, transform.position);
        }

        // Hide the interaction arrow while inspecting
        InteractionIndicator indicator = GetComponent<InteractionIndicator>();
        if (indicator != null) indicator.enabled = false;

        // Pause player movement during inspection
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
                    script.enabled = false;
            }
        }

        // Trigger smooth interaction zoom via centralized CameraController2D
        if (useInteractionZoom && CameraController2D.Instance != null)
        {
            CameraController2D.Instance.StartInteractionZoom(zoomedOrthoSize, transform, cameraFocusOffset);
        }

        // Show description UI
        GameObject activePanel = customDescriptionPanel != null ? customDescriptionPanel : GetOrCreateDescriptionPanel();
        if (activePanel != null) activePanel.SetActive(true);

        // Wait one frame so the same E press doesn't immediately close it
        yield return null;

        while (inspecting)
        {
            yield return null;
        }

        if (activePanel != null) activePanel.SetActive(false);

        // Restore normal camera zoom and follow target
        if (CameraController2D.Instance != null)
        {
            CameraController2D.Instance.EndInteractionZoom();
        }

        // Re-enable player movement
        if (disabledPlayerScripts != null)
        {
            foreach (var script in disabledPlayerScripts)
            {
                if (script != null) script.enabled = true;
            }
        }

        collected = true;

        if (EncyclopediaDatabase.Instance != null)
        {
            EncyclopediaDatabase.Instance.UnlockEntry(encyclopediaEntryId);
        }

        Debug.Log("Collected " + itemTitle + "!");
        gameObject.SetActive(false);
    }

    GameObject GetOrCreateDescriptionPanel()
    {
        if (generatedPanel != null) return generatedPanel;

        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return null;

        generatedPanel = new GameObject("TabakDescriptionPanel");
        generatedPanel.transform.SetParent(canvas.transform, false);

        RectTransform panelRect = generatedPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.12f);
        panelRect.anchorMax = new Vector2(0.5f, 0.12f);
        panelRect.pivot = new Vector2(0.5f, 0f);
        panelRect.sizeDelta = new Vector2(680f, 175f);

        Image bg = generatedPanel.AddComponent<Image>();
        bg.color = new Color(0.08f, 0.09f, 0.12f, 0.9f);

        // Title Text
        GameObject titleObj = new GameObject("TitleText");
        titleObj.transform.SetParent(generatedPanel.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.offsetMin = new Vector2(24f, -46f);
        titleRect.offsetMax = new Vector2(-24f, -12f);

        TextMeshProUGUI titleTmp = titleObj.AddComponent<TextMeshProUGUI>();
        titleTmp.text = itemTitle;
        titleTmp.fontSize = 26f;
        titleTmp.fontStyle = FontStyles.Bold;
        titleTmp.color = new Color(1f, 0.85f, 0.3f, 1f);

        // Description Text
        GameObject descObj = new GameObject("DescriptionText");
        descObj.transform.SetParent(generatedPanel.transform, false);
        RectTransform descRect = descObj.AddComponent<RectTransform>();
        descRect.anchorMin = new Vector2(0f, 0f);
        descRect.anchorMax = new Vector2(1f, 1f);
        descRect.offsetMin = new Vector2(24f, 36f);
        descRect.offsetMax = new Vector2(-24f, -50f);

        TextMeshProUGUI descTmp = descObj.AddComponent<TextMeshProUGUI>();
        descTmp.text = itemDescription;
        descTmp.fontSize = 20f;
        descTmp.color = Color.white;
        descTmp.textWrappingMode = TextWrappingModes.Normal;

        // Prompt Footer
        GameObject hintObj = new GameObject("ContinueHint");
        hintObj.transform.SetParent(generatedPanel.transform, false);
        RectTransform hintRect = hintObj.AddComponent<RectTransform>();
        hintRect.anchorMin = new Vector2(1f, 0f);
        hintRect.anchorMax = new Vector2(1f, 0f);
        hintRect.pivot = new Vector2(1f, 0f);
        hintRect.sizeDelta = new Vector2(260f, 30f);
        hintRect.anchoredPosition = new Vector2(-20f, 8f);

        TextMeshProUGUI hintTmp = hintObj.AddComponent<TextMeshProUGUI>();
        hintTmp.text = "Press [E] to take";
        hintTmp.fontSize = 16f;
        hintTmp.fontStyle = FontStyles.Italic;
        hintTmp.alignment = TextAlignmentOptions.Right;
        hintTmp.color = new Color(0.8f, 0.8f, 0.8f, 1f);

        generatedPanel.SetActive(false);
        return generatedPanel;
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