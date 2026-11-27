using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerDeathManager : MonoBehaviour
{
    public static PlayerDeathManager Instance { get; private set; }

    [Header("References (Auto-Found if Left Empty)")]
    public PlayerHealth playerHealth;
    public Transform playerTransform;
    public Canvas targetCanvas;

    [Header("Optional Custom Spawn Point (Defaults to Player's Starting Position)")]
    public Transform customSpawnPoint;

    [Header("Death Screen Text & Timing")]
    public string deathTitle = "YOU DIED";
    public string deathSubtitle = "Your journey has come to an end.";
    public string restartButtonLabel = "RESTART";
    public float fadeInDuration = 0.85f;
    public float fadeOutDuration = 0.45f;

    [Header("Optional Audio")]
    public AudioClip deathClip;

    private Vector3 initialSpawnPosition;
    private Quaternion initialSpawnRotation;
    private GameObject deathOverlay;
    private CanvasGroup overlayCanvasGroup;
    private Button restartButton;
    private bool handlingDeath;
    private MonoBehaviour[] disabledPlayerScripts;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (targetCanvas == null)
        {
            targetCanvas = FindFirstObjectByType<Canvas>();
        }

        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        if (playerTransform != null)
        {
            initialSpawnPosition = customSpawnPoint != null ? customSpawnPoint.position : playerTransform.position;
            initialSpawnRotation = playerTransform.rotation;

            if (playerHealth == null)
            {
                playerHealth = playerTransform.GetComponent<PlayerHealth>();
            }
        }

        BuildDeathScreenUI();
    }

    void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnPlayerDied += TriggerPlayerDeath;
        }
    }

    void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnPlayerDied -= TriggerPlayerDeath;
        }
    }

    public void TriggerPlayerDeath()
    {
        if (handlingDeath) return;
        handlingDeath = true;

        if (deathClip != null)
        {
            AudioSource.PlayClipAtPoint(deathClip, Camera.main != null ? Camera.main.transform.position : transform.position);
        }

        // Make sure riddle UI closes if it was still open
        if (RiddleUIManager.Instance != null)
        {
            RiddleUIManager.Instance.CloseRiddle();
        }

        LockPlayerControls(true);
        StartCoroutine(FadeInDeathScreenRoutine());
    }

    private IEnumerator FadeInDeathScreenRoutine()
    {
        if (deathOverlay == null || overlayCanvasGroup == null) yield break;

        overlayCanvasGroup.alpha = 0f;
        overlayCanvasGroup.interactable = false;
        overlayCanvasGroup.blocksRaycasts = true;
        deathOverlay.SetActive(true);

        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            overlayCanvasGroup.alpha = Mathf.SmoothStep(0f, 1f, elapsed / fadeInDuration);
            yield return null;
        }

        overlayCanvasGroup.alpha = 1f;
        overlayCanvasGroup.interactable = true;
    }

    public void RestartFromBeginning()
    {
        if (!handlingDeath) return;
        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        if (overlayCanvasGroup != null)
        {
            overlayCanvasGroup.interactable = false;
        }

        // Restore full 3 hearts
        if (playerHealth != null)
        {
            playerHealth.RestoreFullHealth();
        }

        // Reset player back to starting spawn point
        if (playerTransform != null)
        {
            Rigidbody2D rb = playerTransform.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }

            Vector3 spawnPos = customSpawnPoint != null ? customSpawnPoint.position : initialSpawnPosition;
            playerTransform.SetPositionAndRotation(spawnPos, initialSpawnRotation);
        }

        // Snap camera back near player smoothly/cleanly if needed
        Camera cam = Camera.main;
        if (cam != null && playerTransform != null)
        {
            cam.transform.position = new Vector3(
                playerTransform.position.x,
                playerTransform.position.y,
                cam.transform.position.z
            );
        }

        // Fade out death overlay
        if (deathOverlay != null && overlayCanvasGroup != null)
        {
            float elapsed = 0f;
            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                overlayCanvasGroup.alpha = 1f - Mathf.SmoothStep(0f, 1f, elapsed / fadeOutDuration);
                yield return null;
            }

            overlayCanvasGroup.alpha = 0f;
            overlayCanvasGroup.blocksRaycasts = false;
            deathOverlay.SetActive(false);
        }

        LockPlayerControls(false);
        handlingDeath = false;
    }

    private void LockPlayerControls(bool locked)
    {
        if (playerTransform == null) return;

        if (locked)
        {
            Rigidbody2D rb = playerTransform.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }

            MonoBehaviour[] allScripts = playerTransform.GetComponents<MonoBehaviour>();
            disabledPlayerScripts = allScripts;
            foreach (var script in allScripts)
            {
                // Keep PlayerHealth active so RestoreFullHealth() works cleanly
                if (script != null && script != playerHealth && script.enabled)
                {
                    script.enabled = false;
                }
            }
        }
        else
        {
            if (disabledPlayerScripts != null)
            {
                foreach (var script in disabledPlayerScripts)
                {
                    if (script != null)
                    {
                        script.enabled = true;
                    }
                }
            }
        }
    }

    private void BuildDeathScreenUI()
    {
        if (targetCanvas == null) return;

        deathOverlay = new GameObject("PlayerDeathOverlay");
        deathOverlay.transform.SetParent(targetCanvas.transform, false);
        deathOverlay.transform.SetAsLastSibling();

        RectTransform oRect = deathOverlay.AddComponent<RectTransform>();
        oRect.anchorMin = Vector2.zero;
        oRect.anchorMax = Vector2.one;
        oRect.offsetMin = Vector2.zero;
        oRect.offsetMax = Vector2.zero;

        Image darkBg = deathOverlay.AddComponent<Image>();
        darkBg.color = new Color(0.04f, 0.02f, 0.02f, 0.94f);

        overlayCanvasGroup = deathOverlay.AddComponent<CanvasGroup>();
        overlayCanvasGroup.alpha = 0f;
        overlayCanvasGroup.interactable = false;
        overlayCanvasGroup.blocksRaycasts = false;

        // Title: "YOU DIED"
        GameObject titleObj = new GameObject("DeathTitle");
        titleObj.transform.SetParent(deathOverlay.transform, false);
        RectTransform tRect = titleObj.AddComponent<RectTransform>();
        tRect.anchorMin = new Vector2(0.5f, 0.5f);
        tRect.anchorMax = new Vector2(0.5f, 0.5f);
        tRect.anchoredPosition = new Vector2(0f, 65f);
        tRect.sizeDelta = new Vector2(700f, 80f);

        TextMeshProUGUI titleTmp = titleObj.AddComponent<TextMeshProUGUI>();
        titleTmp.text = deathTitle;
        titleTmp.fontSize = 62f;
        titleTmp.fontStyle = FontStyles.Bold;
        titleTmp.alignment = TextAlignmentOptions.Center;
        titleTmp.color = new Color(0.84f, 0.16f, 0.16f, 1f);

        // Subtitle: "Your journey has come to an end."
        GameObject subObj = new GameObject("DeathSubtitle");
        subObj.transform.SetParent(deathOverlay.transform, false);
        RectTransform sRect = subObj.AddComponent<RectTransform>();
        sRect.anchorMin = new Vector2(0.5f, 0.5f);
        sRect.anchorMax = new Vector2(0.5f, 0.5f);
        sRect.anchoredPosition = new Vector2(0f, 4f);
        sRect.sizeDelta = new Vector2(680f, 44f);

        TextMeshProUGUI subTmp = subObj.AddComponent<TextMeshProUGUI>();
        subTmp.text = deathSubtitle;
        subTmp.fontSize = 23f;
        subTmp.fontStyle = FontStyles.Italic;
        subTmp.alignment = TextAlignmentOptions.Center;
        subTmp.color = new Color(0.92f, 0.86f, 0.75f, 0.95f);

        // Button: "RESTART"
        GameObject btnObj = new GameObject("RestartButton");
        btnObj.transform.SetParent(deathOverlay.transform, false);
        RectTransform bRect = btnObj.AddComponent<RectTransform>();
        bRect.anchorMin = new Vector2(0.5f, 0.5f);
        bRect.anchorMax = new Vector2(0.5f, 0.5f);
        bRect.anchoredPosition = new Vector2(0f, -72f);
        bRect.sizeDelta = new Vector2(230f, 52f);

        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.26f, 0.18f, 0.12f, 1f);

        restartButton = btnObj.AddComponent<Button>();
        restartButton.onClick.AddListener(RestartFromBeginning);

        GameObject lblObj = new GameObject("Label");
        lblObj.transform.SetParent(btnObj.transform, false);
        RectTransform lRect = lblObj.AddComponent<RectTransform>();
        lRect.anchorMin = Vector2.zero;
        lRect.anchorMax = Vector2.one;
        lRect.offsetMin = Vector2.zero;
        lRect.offsetMax = Vector2.zero;

        TextMeshProUGUI lblTmp = lblObj.AddComponent<TextMeshProUGUI>();
        lblTmp.text = restartButtonLabel;
        lblTmp.fontSize = 22f;
        lblTmp.fontStyle = FontStyles.Bold;
        lblTmp.alignment = TextAlignmentOptions.Center;
        lblTmp.color = new Color(0.96f, 0.76f, 0.30f, 1f);

        deathOverlay.SetActive(false);
    }
}