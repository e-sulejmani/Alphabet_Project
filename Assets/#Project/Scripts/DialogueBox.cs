using System.Collections;
using System.Security.Cryptography.X509Certificates;
using TMPro;
using UnityEngine;

public class DialogueBox : MonoBehaviour
{
    [SerializeField] private GameObject content;

    [SerializeField] private TextMeshProUGUI dialogueText;

    [SerializeField] private float textSpeed = 10f;

    private string fullText;

    public bool IsTyping { get; private set; }

    public bool IsOpen { get => content.activeInHierarchy; }

    public static DialogueBox Instance { get; private set; } 


    private void Awake()
    {
        Instance = this;
        Close();

        DisplayDialogue("Hello, welcome to the game! This is a sample dialogue box. You can customize this text and add more functionality as needed.");
    }

    public void Open()
    {
        content.SetActive(true);
    }
    public void Close()
    {
        content.SetActive(false);
    }

    public void FastForward()
    {
        StopAllCoroutines();
        dialogueText.text = fullText;
        IsTyping = false;
    }


    public void DisplayDialogue(string fullText)
    {
        this.fullText = fullText;
        IsTyping = true;
        StartCoroutine(TypewriterEffectCoroutine());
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
