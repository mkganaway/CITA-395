
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    public DialogueManager dialogueManager;

    [TextArea(3, 5)]
    public string dialogueMessage;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered dialogue trigger!");

            dialogueManager.ShowDialogue(dialogueMessage);
        }
    }
}
