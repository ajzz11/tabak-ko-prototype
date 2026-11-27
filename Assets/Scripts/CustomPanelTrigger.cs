using UnityEngine;
using TMPro;

public class CustomPanelTrigger : MonoBehaviour
{
    [Header("UI References")]
    public GameObject customPanel;
    public TMP_Text titleText;
    public TMP_Text descriptionText;

    [Header("Content")]
    public string panelTitle = "Tabak (Bolo)";
    [TextArea]
    public string panelDescription = "Ilagay dito ang description ng item o interaction.";

    private bool playerInRange = false;
    private bool isOpen = false;

    private void Start()
    {
        if (customPanel != null)
        {
            customPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            TogglePanel(!isOpen);
        }
    }

    public void TogglePanel(bool show)
    {
        isOpen = show;
        if (customPanel == null) return;

        if (show)
        {
            if (titleText != null) titleText.text = panelTitle;
            if (descriptionText != null) descriptionText.text = panelDescription;
            customPanel.SetActive(true);
        }
        else
        {
            customPanel.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            TogglePanel(false);
        }
    }
}