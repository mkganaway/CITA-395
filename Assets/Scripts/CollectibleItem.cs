using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    [Tooltip("Drag the object with CollectibleManager here")]
    public CollectibleManager collectibleManager;

    [Header("Popup Content")]
    [Tooltip("Drag the newspaper/artifact Sprite (2D & UI texture) here")]
    public Sprite artifactSprite;

    [TextArea(2, 4)]
    public string collectedMessage = "Artifact Collected!";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (collectibleManager != null)
            {
                collectibleManager.AddItem(artifactSprite, collectedMessage);
            }

            // Destroy the 3D pickup in the world; the UI timer stays alive on CollectibleManager
            Destroy(gameObject);
        }
    }
}