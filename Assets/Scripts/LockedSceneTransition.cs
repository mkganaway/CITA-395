using UnityEngine;
using UnityEngine.SceneManagement;

public class LockedSceneTransition : MonoBehaviour
{
    [Tooltip("Exact name of the scene to load")]
    public string targetSceneName;

    [Tooltip("Number of pickups needed before the exit unlocks")]
    public int requiredPickups = 1;

    private int currentPickups = 0;

    // Called by the pickup script when the player collects an item
    public void AddPickup()
    {
        currentPickups++;
        Debug.Log("Pickups collected: " + currentPickups + " / " + requiredPickups);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (currentPickups >= requiredPickups)
            {
                SceneManager.LoadScene(targetSceneName);
            }
            else
            {
                Debug.Log("Locked! Find the pickup first (" + currentPickups + "/" + requiredPickups + ")");
            }
        }
    }
}