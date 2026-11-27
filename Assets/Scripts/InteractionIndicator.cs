using UnityEngine;
using TMPro;

[RequireComponent(typeof(Collider2D))]
public class InteractionIndicator : MonoBehaviour
{
    [Header("Image Prompt (Recommended)")]
    public Sprite promptSprite;
    public Vector3 promptScale = new Vector3(0.5f, 0.5f, 1f);
    public Color promptColor = Color.yellow;

    [Header("Fallback Text (If No Sprite Assigned)")]
    public string symbol = "!";
    public float fontSize = 7f;
    public Color textColor = Color.yellow;

    [Header("Position & Animation")]
    public Vector3 worldOffset = new Vector3(0f, 1.3f, 0f);
    public int sortingOrder = 30;
    public float bobSpeed = 4f;
    public float bobHeight = 0.1f;

    private GameObject promptObj;
    private bool playerInRange;

    void Awake()
    {
        // Keep unparented so thin parent scales (like TabakPickup) don't squish the arrow
        promptObj = new GameObject(gameObject.name + "_InteractPrompt");
        promptObj.transform.position = transform.position + worldOffset;

        if (promptSprite != null)
        {
            SpriteRenderer sr = promptObj.AddComponent<SpriteRenderer>();
            sr.sprite = promptSprite;

            // Ensure alpha isn't accidentally 0 in the Inspector
            Color c = promptColor;
            if (c.a <= 0.01f) c.a = 1f;
            sr.color = c;

            sr.sortingOrder = sortingOrder;
            promptObj.transform.localScale = promptScale;
        }
        else
        {
            TextMeshPro tmp = promptObj.AddComponent<TextMeshPro>();
            tmp.text = symbol;
            tmp.fontSize = fontSize;
            tmp.color = textColor;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontStyle = FontStyles.Bold;
            tmp.outlineWidth = 0.35f;
            tmp.outlineColor = Color.black;

            MeshRenderer renderer = promptObj.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.sortingOrder = sortingOrder;
            }
        }

        promptObj.SetActive(false);
    }

    void LateUpdate()
    {
        if (!playerInRange || promptObj == null) return;

        float bob = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        promptObj.transform.position = transform.position + worldOffset + new Vector3(0f, bob, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (promptObj != null) promptObj.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (promptObj != null) promptObj.SetActive(false);
        }
    }

    void OnDisable()
    {
        playerInRange = false;
        if (promptObj != null) promptObj.SetActive(false);
    }

    void OnDestroy()
    {
        if (promptObj != null) Destroy(promptObj);
    }
}