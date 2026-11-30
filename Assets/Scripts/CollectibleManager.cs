using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class CollectibleManager : MonoBehaviour
{
    [Header("Counter UI")]
    public TextMeshProUGUI counterText;
    public int totalItems = 4;

    [Header("Artifact Popup UI")]
    [Tooltip("The UI Panel holding the newspaper/artifact image and text")]
    public GameObject artifactPopupPanel;
    [Tooltip("The UI Image component that displays the collected artifact/newspaper")]
    public Image artifactDisplayImage;
    [Tooltip("The TextMeshPro text inside the popup")]
    public TextMeshProUGUI artifactPopupText;
    [Tooltip("How many seconds the popup stays on screen")]
    public float displayDuration = 3f;

    [Header("End Screen UI")]
    [Tooltip("The UI Panel or Image that says 'Thanks for Playing'")]
    public GameObject thanksForPlayingPanel;

    private static int currentCount = 0;
    private Coroutine popupCoroutine;

    void Start()
    {
        UpdateCounterUI();

        // Hide both popups when the scene starts
        if (artifactPopupPanel != null)
        {
            artifactPopupPanel.SetActive(false);
        }

        if (thanksForPlayingPanel != null)
        {
            thanksForPlayingPanel.SetActive(false);
        }
    }

    public void AddItem(Sprite itemSprite = null, string message = "Artifact Collected!")
    {
        currentCount++;
        UpdateCounterUI();

        if (artifactPopupPanel != null)
        {
            if (popupCoroutine != null)
            {
                StopCoroutine(popupCoroutine);
            }
            popupCoroutine = StartCoroutine(ShowArtifactPopup(itemSprite, message));
        }
        else if (currentCount >= totalItems && thanksForPlayingPanel != null)
        {
            thanksForPlayingPanel.SetActive(true);
        }
    }

    private IEnumerator ShowArtifactPopup(Sprite itemSprite, string message)
    {
        if (artifactDisplayImage != null && itemSprite != null)
        {
            artifactDisplayImage.sprite = itemSprite;
        }

        if (artifactPopupText != null)
        {
            artifactPopupText.text = message;
        }

        // Show the 4th artifact popup
        artifactPopupPanel.SetActive(true);

        // Wait for the popup duration to finish
        yield return new WaitForSeconds(displayDuration);

        // Hide the artifact popup
        artifactPopupPanel.SetActive(false);
        popupCoroutine = null;

        // If all items are collected, show the "Thanks for Playing" screen
        if (currentCount >= totalItems && thanksForPlayingPanel != null)
        {
            thanksForPlayingPanel.SetActive(true);
        }
    }

    private void UpdateCounterUI()
    {
        if (counterText != null)
        {
            counterText.text = currentCount + "/" + totalItems;
        }
    }

    public static void ResetCounter()
    {
        currentCount = 0;
    }
}