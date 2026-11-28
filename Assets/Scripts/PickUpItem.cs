using UnityEngine;

public class PickUpItem : MonoBehaviour
{
    [Tooltip("Drag your exit/door object here")]
    public LockedSceneTransition exitDoor;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (exitDoor != null)
            {
                exitDoor.AddPickup();
            }

            // Remove the pickup from the scene after collecting it
            Destroy(gameObject);
        }
    }
}