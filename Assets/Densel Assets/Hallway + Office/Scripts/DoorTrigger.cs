
using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    public bool isForwardDoor;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (hasTriggered)
            return;

        if (GameManager.instance == null)
            return;

        hasTriggered = true;

        if (isForwardDoor)
        {
            GameManager.instance.EnterForwardDoor();
        }
        else
        {
            GameManager.instance.EnterBackwardDoor();
        }
    }
}
