
using UnityEngine;
using TMPro;
using System.Collections;

public class Speak : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI textComponent;
    public float textSpeed = 0.03f;

    [Header("Choice UI")]
    public GameObject choicePanel;
    public GameObject[] choiceButtons;
    public TextMeshProUGUI[] choiceTexts;

    [Header("Player")]
    public Movement movement;

    [Header("Dialogue Content")]
    [TextArea(2, 5)]
    public string[] lines;
    public DialogueChoice[] choices;

    private string[] currentLines;
    private int index;
    private bool waitingForChoice;
    private bool playingResponse;
    private bool speaking;

    [System.Serializable]
    public class DialogueChoice
    {
        public string option;

        [TextArea(2, 5)]
        public string[] response;
    }

    void Start()
    {
        dialoguePanel.SetActive(false);
        choicePanel.SetActive(false);
    }

    public void StartDialogue()
    {
        if (speaking || lines.Length == 0)
            return;

        speaking = true;
        waitingForChoice = false;
        playingResponse = false;

        dialoguePanel.SetActive(true);
        choicePanel.SetActive(false);

        if (movement != null)
            movement.enabled = false;

        PlayLines(lines);
    }

    void Update()
    {
        if (!speaking || waitingForChoice)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            if (textComponent.text == currentLines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = currentLines[index];
            }
        }
    }

    void PlayLines(string[] newLines)
    {
        StopAllCoroutines();

        currentLines = newLines;
        index = 0;
        textComponent.text = string.Empty;

        if (currentLines.Length == 0)
        {
            EndDialogue();
            return;
        }

        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        foreach (char c in currentLines[index])
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < currentLines.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else if (!playingResponse && choices.Length > 0)
        {
            ShowChoices();
        }
        else
        {
            EndDialogue();
        }
    }

    void ShowChoices()
    {
        waitingForChoice = true;
        choicePanel.SetActive(true);

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            bool available = i < choices.Length;

            choiceButtons[i].SetActive(available);

            if (available)
                choiceTexts[i].text = choices[i].option;
        }
    }

    public void SelectChoice(int choice)
    {
        if (!waitingForChoice)
            return;

        if (choice < 0 || choice >= choices.Length)
            return;

        choicePanel.SetActive(false);

        waitingForChoice = false;
        playingResponse = true;

        PlayLines(choices[choice].response);
    }

    public void EndDialogue()
    {
        StopAllCoroutines();

        speaking = false;
        waitingForChoice = false;
        playingResponse = false;

        choicePanel.SetActive(false);
        dialoguePanel.SetActive(false);

        if (movement != null)
            movement.enabled = true;
    }
}
