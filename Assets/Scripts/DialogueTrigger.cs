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

            if (dialogueManager != null)
            {
                dialogueManager.ShowDialogue(dialogueMessage);
            }

            // Deletes this trigger object so the dialogue only plays once
            Destroy(gameObject);
        }
    }
}