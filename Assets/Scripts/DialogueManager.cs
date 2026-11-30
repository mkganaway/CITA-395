
using UnityEngine;
using TMPro;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    public GameObject guider;
    public TextMeshProUGUI dialogueText;

    [Header("Dialogue Settings")]
    public float typingSpeed = 0.05f;
    public float displayDuration = 3f;

    private Coroutine typingCoroutine;
    private Coroutine hideCoroutine;

    void Start()
    {
        guider.SetActive(false);
    }

    public void ShowDialogue(string message)
    {
        // Stop previous dialogue timers
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }

        // Show the dialogue background
        guider.SetActive(true);

        // Start the new dialogue
        typingCoroutine = StartCoroutine(TypeDialogue(message));
    }

    IEnumerator TypeDialogue(string message)
    {
        dialogueText.text = "";

        foreach (char letter in message)
        {
            dialogueText.text += letter;

            yield return new WaitForSeconds(typingSpeed);
        }

        typingCoroutine = null;

        // Wait until the dialogue finishes displaying
        yield return new WaitForSeconds(displayDuration);

        // Hide the dialogue
        guider.SetActive(false);
        hideCoroutine = null;
    }
}
