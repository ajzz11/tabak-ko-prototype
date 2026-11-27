using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    [Header("Choice Buttons")]
    public Button choiceButton1;
    public Button choiceButton2;
    public Button continueButton;

    private string response1;
    private string response2;

    public bool IsOpen { get; private set; }

    void Start()
    {
        dialoguePanel.SetActive(false);
        IsOpen = false;

        choiceButton1.onClick.AddListener(
            () => ShowResponse(response1)
        );

        choiceButton2.onClick.AddListener(
            () => ShowResponse(response2)
        );

        continueButton.onClick.AddListener(CloseDialogue);
    }

    public void StartDialogue(
        string question,
        string choice1,
        string answer1,
        string choice2,
        string answer2)
    {
        IsOpen = true;
        dialoguePanel.SetActive(true);

        dialogueText.text = question;

        response1 = answer1;
        response2 = answer2;

        choiceButton1.GetComponentInChildren<TMP_Text>().text = choice1;
        choiceButton2.GetComponentInChildren<TMP_Text>().text = choice2;

        choiceButton1.gameObject.SetActive(true);
        choiceButton2.gameObject.SetActive(true);
        continueButton.gameObject.SetActive(false);
    }

    void ShowResponse(string response)
    {
        dialogueText.text = response;

        choiceButton1.gameObject.SetActive(false);
        choiceButton2.gameObject.SetActive(false);

        continueButton.gameObject.SetActive(true);
    }

    public void CloseDialogue()
    {
        dialoguePanel.SetActive(false);
        IsOpen = false;
    }
}