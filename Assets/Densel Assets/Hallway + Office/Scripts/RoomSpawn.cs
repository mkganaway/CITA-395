
using UnityEngine;

public class RoomSpawn : MonoBehaviour
{
    public Vector3 spawnPosition;
    public Vector3 spawnRotation;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
            return;

        CharacterController controller =
            player.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        player.transform.position = spawnPosition;
        player.transform.eulerAngles = spawnRotation;

        if (controller != null)
            controller.enabled = true;

        Debug.Log("Player repositioned to: " + spawnPosition);
    }
}
