using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RiddleUIManager : MonoBehaviour
{
    public static RiddleUIManager Instance { get; private set; }

    [Header("Optional Custom UI Slots (Leave Empty for Auto-Built Ancient UI)")]
    public Canvas targetCanvas;
    public GameObject customRiddlePanel;

    [Header("Audio Clips (Optional)")]
    public AudioClip correctClip;
    public AudioClip wrongClip;

    [Header("Feedback Timing")]
    public float wrongRetryCooldown = 0.65f;

    private GameObject panelObj;
    private TextMeshProUGUI titleText;
    private TextMeshProUGUI questionText;
    private TextMeshProUGUI feedbackText;
    private TextMeshProUGUI badgeText;
    private Image badgeBg;
    private Button[] choiceButtons = new Button[4];
    private TextMeshProUGUI[] choiceLabels = new TextMeshProUGUI[4];
    private Button closeOrContinueButton;
    private TextMeshProUGUI closeButtonLabel;

    private Action<int> onAnswerSelectedCallback;
    private Action onCloseCallback;
    private bool isSolvedState;
    private bool inputLocked;

    private readonly Color stonePanelColor = new Color(0.15f, 0.12f, 0.09f, 0.96f);
    private readonly Color choiceNormalColor = new Color(0.26f, 0.21f, 0.16f, 1f);
    private readonly Color choiceTextColor = new Color(0.95f, 0.89f, 0.76f, 1f);
    private readonly Color goldAccent = new Color(0.96f, 0.76f, 0.30f, 1f);
    private readonly Color greenFeedback = new Color(0.18f, 0.68f, 0.32f, 1f);
    private readonly Color redFeedback = new Color(0.78f, 0.18f, 0.18f, 1f);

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

        if (customRiddlePanel != null)
        {
            panelObj = customRiddlePanel;
            panelObj.SetActive(false);
        }
        else
        {
            BuildRiddleInterface();
        }
    }

    void Update()
    {
        if (panelObj == null || !panelObj.activeSelf) return;

        // Allow closing if solved or via Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseRiddle();
        }
        else if (isSolvedState && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)))
        {
            CloseRiddle();
        }
    }

    public void OpenRiddle(
        string title,
        string question,
        string[] choices,
        Action<int> onChoicePicked,
        Action onClosed)
    {
        if (panelObj == null) return;

        onAnswerSelectedCallback = onChoicePicked;
        onCloseCallback = onClosed;
        isSolvedState = false;
        inputLocked = false;

        if (titleText != null) titleText.text = string.IsNullOrEmpty(title) ? "Ancient Inscription" : title;
        if (questionText != null) questionText.text = question;

        if (feedbackText != null)
        {
            feedbackText.text = "Select an answer (A, B, C, or D) to decipher the carving.";
            feedbackText.color = choiceTextColor;
        }

        if (badgeObjActive(false))
        {
            // Hidden until an answer is chosen
        }

        if (closeButtonLabel != null)
        {
            closeButtonLabel.text = "Step Back [Esc]";
        }

        for (int i = 0; i < 4; i++)
        {
            int choiceIndex = i;
            if (choiceLabels[i] != null)
            {
                char letter = (char)('A' + i);
                string optionText = (choices != null && i < choices.Length) ? choices[i] : "";
                choiceLabels[i].text = letter + ". " + optionText;
            }

            if (choiceButtons[i] != null)
            {
                choiceButtons[i].interactable = true;
                Image img = choiceButtons[i].GetComponent<Image>();
                if (img != null) img.color = choiceNormalColor;

                choiceButtons[i].onClick.RemoveAllListeners();
                choiceButtons[i].onClick.AddListener(() => HandleChoiceClick(choiceIndex));
            }
        }

        panelObj.SetActive(true);
    }

    private void HandleChoiceClick(int index)
    {
        if (inputLocked || isSolvedState) return;
        onAnswerSelectedCallback?.Invoke(index);
    }

    public void ShowWrongFeedback(int chosenIndex, string customMessage = null)
    {
        if (wrongClip != null)
        {
            AudioSource.PlayClipAtPoint(wrongClip, Camera.main != null ? Camera.main.transform.position : transform.position);
        }

        if (chosenIndex >= 0 && chosenIndex < choiceButtons.Length && choiceButtons[chosenIndex] != null)
        {
            Image btnImg = choiceButtons[chosenIndex].GetComponent<Image>();
            if (btnImg != null) btnImg.color = redFeedback;
        }

        if (badgeBg != null && badgeText != null)
        {
            badgeBg.gameObject.SetActive(true);
            badgeBg.color = redFeedback;
            badgeText.text = "✕";
        }

        if (feedbackText != null)
        {
            feedbackText.text = string.IsNullOrEmpty(customMessage)
                ? "✕ Incorrect carving reading! (-0.25 Heart)"
                : "✕ " + customMessage;
            feedbackText.color = new Color(1f, 0.45f, 0.45f, 1f);
        }

        StartCoroutine(BriefRetryLockRoutine());
    }

    private IEnumerator BriefRetryLockRoutine()
    {
        inputLocked = true;
        SetAllChoicesInteractable(false);

        yield return new WaitForSeconds(wrongRetryCooldown);

        if (!isSolvedState && panelObj != null && panelObj.activeSelf)
        {
            for (int i = 0; i < choiceButtons.Length; i++)
            {
                if (choiceButtons[i] != null)
                {
                    Image img = choiceButtons[i].GetComponent<Image>();
                    if (img != null) img.color = choiceNormalColor;
                }
            }
            SetAllChoicesInteractable(true);
            inputLocked = false;
        }
    }

    public void ShowCorrectFeedback(int chosenIndex, string explanation = null)
    {
        isSolvedState = true;
        inputLocked = true;
        SetAllChoicesInteractable(false);

        if (correctClip != null)
        {
            AudioSource.PlayClipAtPoint(correctClip, Camera.main != null ? Camera.main.transform.position : transform.position);
        }

        if (chosenIndex >= 0 && chosenIndex < choiceButtons.Length && choiceButtons[chosenIndex] != null)
        {
            Image btnImg = choiceButtons[chosenIndex].GetComponent<Image>();
            if (btnImg != null) btnImg.color = greenFeedback;
        }

        if (badgeBg != null && badgeText != null)
        {
            badgeBg.gameObject.SetActive(true);
            badgeBg.color = greenFeedback;
            badgeText.text = "✓";
        }

        string msg = "✓ Knowledge Discovered!";
        if (!string.IsNullOrEmpty(explanation))
        {
            msg += "\n" + explanation;
        }

        if (feedbackText != null)
        {
            feedbackText.text = msg;
            feedbackText.color = new Color(0.55f, 1f, 0.65f, 1f);
        }

        if (closeButtonLabel != null)
        {
            closeButtonLabel.text = "Continue [E]";
        }
    }

    public void CloseRiddle()
    {
        if (panelObj != null) panelObj.SetActive(false);
        isSolvedState = false;
        inputLocked = false;
        onCloseCallback?.Invoke();
    }

    private bool badgeObjActive(bool active)
    {
        if (badgeBg != null) badgeBg.gameObject.SetActive(active);
        return active;
    }

    private void SetAllChoicesInteractable(bool interactable)
    {
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            if (choiceButtons[i] != null)
            {
                choiceButtons[i].interactable = interactable;
            }
        }
    }

    private void BuildRiddleInterface()
    {
        if (targetCanvas == null) return;

        panelObj = new GameObject("AncientInscriptionRiddlePanel");
        panelObj.transform.SetParent(targetCanvas.transform, false);

        RectTransform pRect = panelObj.AddComponent<RectTransform>();
        pRect.anchorMin = new Vector2(0.5f, 0.5f);
        pRect.anchorMax = new Vector2(0.5f, 0.5f);
        pRect.pivot = new Vector2(0.5f, 0.5f);
        pRect.sizeDelta = new Vector2(760f, 470f);

        Image bg = panelObj.AddComponent<Image>();
        bg.color = stonePanelColor;

        // Title: "Ancient Inscription"
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(panelObj.transform, false);
        RectTransform tRect = titleObj.AddComponent<RectTransform>();
        tRect.anchorMin = new Vector2(0f, 1f);
        tRect.anchorMax = new Vector2(1f, 1f);
        tRect.pivot = new Vector2(0.5f, 1f);
        tRect.anchoredPosition = new Vector2(0f, -18f);
        tRect.sizeDelta = new Vector2(-60f, 42f);

        titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "Ancient Inscription";
        titleText.fontSize = 28f;
        titleText.fontStyle = FontStyles.Bold;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.color = goldAccent;

        // Checkmark / Red-X Badge on Top-Right
        GameObject badgeObj = new GameObject("ResultBadge");
        badgeObj.transform.SetParent(panelObj.transform, false);
        RectTransform bRect = badgeObj.AddComponent<RectTransform>();
        bRect.anchorMin = new Vector2(1f, 1f);
        bRect.anchorMax = new Vector2(1f, 1f);
        bRect.pivot = new Vector2(1f, 1f);
        bRect.anchoredPosition = new Vector2(-18f, -18f);
        bRect.sizeDelta = new Vector2(44f, 44f);

        badgeBg = badgeObj.AddComponent<Image>();
        badgeBg.color = greenFeedback;

        GameObject bTextObj = new GameObject("Symbol");
        bTextObj.transform.SetParent(badgeObj.transform, false);
        RectTransform btRect = bTextObj.AddComponent<RectTransform>();
        btRect.anchorMin = Vector2.zero;
        btRect.anchorMax = Vector2.one;
        btRect.offsetMin = Vector2.zero;
        btRect.offsetMax = Vector2.zero;

        badgeText = bTextObj.AddComponent<TextMeshProUGUI>();
        badgeText.text = "✓";
        badgeText.fontSize = 26f;
        badgeText.fontStyle = FontStyles.Bold;
        badgeText.alignment = TextAlignmentOptions.Center;
        badgeText.color = Color.white;
        badgeObj.SetActive(false);

        // Center Question Box
        GameObject qObj = new GameObject("QuestionText");
        qObj.transform.SetParent(panelObj.transform, false);
        RectTransform qRect = qObj.AddComponent<RectTransform>();
        qRect.anchorMin = new Vector2(0.06f, 0.62f);
        qRect.anchorMax = new Vector2(0.94f, 0.87f);
        qRect.offsetMin = Vector2.zero;
        qRect.offsetMax = Vector2.zero;

        questionText = qObj.AddComponent<TextMeshProUGUI>();
        questionText.text = "";
        questionText.fontSize = 21f;
        questionText.alignment = TextAlignmentOptions.Center;
        questionText.color = choiceTextColor;
        questionText.textWrappingMode = TextWrappingModes.Normal;

        // 4 Choice Buttons (A, B, C, D) in a 2x2 grid
        Vector2[] offsets = new Vector2[]
        {
            new Vector2(-180f, 18f),  // A (Top-Left)
            new Vector2(180f, 18f),   // B (Top-Right)
            new Vector2(-180f, -44f), // C (Bottom-Left)
            new Vector2(180f, -44f)   // D (Bottom-Right)
        };

        for (int i = 0; i < 4; i++)
        {
            GameObject btnObj = new GameObject("Choice_" + (char)('A' + i));
            btnObj.transform.SetParent(panelObj.transform, false);

            RectTransform cRect = btnObj.AddComponent<RectTransform>();
            cRect.anchorMin = new Vector2(0.5f, 0.5f);
            cRect.anchorMax = new Vector2(0.5f, 0.5f);
            cRect.anchoredPosition = offsets[i];
            cRect.sizeDelta = new Vector2(335f, 50f);

            Image cImg = btnObj.AddComponent<Image>();
            cImg.color = choiceNormalColor;

            Button btn = btnObj.AddComponent<Button>();
            choiceButtons[i] = btn;

            GameObject lblObj = new GameObject("Label");
            lblObj.transform.SetParent(btnObj.transform, false);
            RectTransform lRect = lblObj.AddComponent<RectTransform>();
            lRect.anchorMin = Vector2.zero;
            lRect.anchorMax = Vector2.one;
            lRect.offsetMin = new Vector2(14f, 4f);
            lRect.offsetMax = new Vector2(-14f, -4f);

            TextMeshProUGUI lbl = lblObj.AddComponent<TextMeshProUGUI>();
            lbl.fontSize = 16f;
            lbl.color = choiceTextColor;
            lbl.alignment = TextAlignmentOptions.Left;
            lbl.textWrappingMode = TextWrappingModes.Normal;
            choiceLabels[i] = lbl;
        }

        // Feedback / Explanation Area
        GameObject fbObj = new GameObject("FeedbackText");
        fbObj.transform.SetParent(panelObj.transform, false);
        RectTransform fbRect = fbObj.AddComponent<RectTransform>();
        fbRect.anchorMin = new Vector2(0.06f, 0.08f);
        fbRect.anchorMax = new Vector2(0.74f, 0.27f);
        fbRect.offsetMin = Vector2.zero;
        fbRect.offsetMax = Vector2.zero;

        feedbackText = fbObj.AddComponent<TextMeshProUGUI>();
        feedbackText.text = "";
        feedbackText.fontSize = 16f;
        feedbackText.alignment = TextAlignmentOptions.TopLeft;
        feedbackText.color = choiceTextColor;
        feedbackText.textWrappingMode = TextWrappingModes.Normal;

        // Close / Continue Button at Bottom-Right
        GameObject closeObj = new GameObject("CloseButton");
        closeObj.transform.SetParent(panelObj.transform, false);
        RectTransform clRect = closeObj.AddComponent<RectTransform>();
        clRect.anchorMin = new Vector2(1f, 0f);
        clRect.anchorMax = new Vector2(1f, 0f);
        clRect.pivot = new Vector2(1f, 0f);
        clRect.anchoredPosition = new Vector2(-24f, 18f);
        clRect.sizeDelta = new Vector2(165f, 40f);

        Image clImg = closeObj.AddComponent<Image>();
        clImg.color = choiceNormalColor;

        closeOrContinueButton = closeObj.AddComponent<Button>();
        closeOrContinueButton.onClick.AddListener(CloseRiddle);

        GameObject clLblObj = new GameObject("Label");
        clLblObj.transform.SetParent(closeObj.transform, false);
        RectTransform cllRect = clLblObj.AddComponent<RectTransform>();
        cllRect.anchorMin = Vector2.zero;
        cllRect.anchorMax = Vector2.one;
        cllRect.offsetMin = Vector2.zero;
        cllRect.offsetMax = Vector2.zero;

        closeButtonLabel = clLblObj.AddComponent<TextMeshProUGUI>();
        closeButtonLabel.text = "Step Back [Esc]";
        closeButtonLabel.fontSize = 16f;
        closeButtonLabel.fontStyle = FontStyles.Bold;
        closeButtonLabel.alignment = TextAlignmentOptions.Center;
        closeButtonLabel.color = goldAccent;

        panelObj.SetActive(false);
    }
}