using System.Collections;
using System.Security.Cryptography.X509Certificates;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class DialogueBox : MonoBehaviour
{
    [SerializeField] private GameObject content;

    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI nameText;

    [SerializeField] private float textSpeed = 10f;

    public UnityEvent onOpen;
    public UnityEvent onClose;

    private Dialogue activeDialogue;
    private string fullText;
    private int dialogueIndex;

    public bool IsTyping { get; private set; }

    public bool IsOpen { get => content.activeInHierarchy; }

    public static DialogueBox Instance { get; private set; } 


    private void Awake()
    {
        Instance = this;
        Close();

        //DisplayDialogue("Hello, welcome to the game! This is a sample dialogue box. You can customize this text and add more functionality as needed.");
    }

    public void Open()
    {
        content.SetActive(true);
        onOpen?.Invoke();
    }
    public void Close()
    {
        content.SetActive(false);
        onClose?.Invoke();
    }

    public void Next()
    {
        if (!activeDialogue)
        {
            return;
        }

        if (IsTyping)
        {
            Fastforward();
            return;
        }

        if (dialogueIndex >= activeDialogue.lines.Count)
        {
            Close();
            return;
        }

        var line = activeDialogue.lines[dialogueIndex];
        nameText.text = line.GetCharacterName();
        fullText = line.text;
        IsTyping = true;
        StartCoroutine(TypewriterEffectCoroutine());

        dialogueIndex++;
    }

    public void Fastforward()
    {
        StopAllCoroutines();
        dialogueText.text = fullText;
        IsTyping = false;
    }


    public void StartDialogue(Dialogue dialogue)
    {
        activeDialogue = dialogue;
        dialogueIndex = 0;
        Open();
        Next();
    }

    private IEnumerator TypewriterEffectCoroutine()
    {
        dialogueText.text = string.Empty;
        float delay = 1f / textSpeed;

        foreach (char c in fullText)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(delay); // add a short pause between each character
        }

        IsTyping = false;
    }
}
