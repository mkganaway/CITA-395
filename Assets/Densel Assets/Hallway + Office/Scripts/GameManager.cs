
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int roomCounter = 0;

    public bool hasAnomaly = false;

    private bool isTransitioning = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Called when player enters forward door
    public void EnterForwardDoor()
    {
        if (isTransitioning) return;

        isTransitioning = true;

        if (hasAnomaly)
        {
            // Player missed the anomaly
            roomCounter = 0;
            hasAnomaly = false;

            LoadRoom("DefaultRoom");
        }
        else
        {
            // Player correctly identified a normal room
            roomCounter++;

            if (roomCounter >= 3)
            {
                LoadRoom("Office");
            }
            else
            {
                ChooseRandomRoom();
            }
        }
    }

    // Called when player enters backward door
    public void EnterBackwardDoor()
    {
        if (isTransitioning) return;

        isTransitioning = true;

        if (hasAnomaly)
        {
            // Player correctly identified anomaly
            roomCounter++;

            if (roomCounter >= 3)
            {
                LoadRoom("Office");
            }
            else
            {
                ChooseRandomRoom();
            }
        }
        else
        {
            // Player incorrectly thinks normal room has anomaly
            roomCounter = 0;
            LoadRoom("DefaultRoom");
        }
    }

    void ChooseRandomRoom()
    {
        int randomRoom = Random.Range(0, 4);

        switch (randomRoom)
        {
            case 0:
                hasAnomaly = false;
                LoadRoom("DefaultRoom");
                break;

            case 1:
                hasAnomaly = true;
                LoadRoom("AnomalyRoom1");
                break;

            case 2:
                hasAnomaly = true;
                LoadRoom("AnomalyRoom2");
                break;

            case 3:
                hasAnomaly = true;
                LoadRoom("AnomalyRoom3");
                break;
        }
    }

    void LoadRoom(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // Call after the new scene has loaded
    public void FinishTransition()
    {
        isTransitioning = false;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isTransitioning = false;
    }
}
