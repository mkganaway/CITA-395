using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(AudioSource))]
public class QuadrantMusicZone : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float activeVolume = 1.0f;
    [SerializeField] private float fadeDuration = 1.0f;
    [SerializeField] private bool playOnStartIfFirst = false;

    private static AudioSource currentPlayingSource;
    private static Coroutine activeCrossfade;

    private AudioSource zoneAudio;

    private void Awake()
    {
        zoneAudio = GetComponent<AudioSource>();
        zoneAudio.loop = true;
        zoneAudio.playOnAwake = false;
        zoneAudio.volume = 0f;

        BoxCollider box = GetComponent<BoxCollider>();
        box.isTrigger = true;
    }

    private void Start()
    {
        if (playOnStartIfFirst && currentPlayingSource == null)
        {
            StartCrossfadeToThisZone();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag))
            return;

        if (currentPlayingSource == zoneAudio)
            return;

        StartCrossfadeToThisZone();
    }

    private void StartCrossfadeToThisZone()
    {
        AudioSource previousSource = currentPlayingSource;
        currentPlayingSource = zoneAudio;

        if (activeCrossfade != null)
        {
            StopCoroutine(activeCrossfade);
        }

        // Running the coroutine on a long-lived runner or this object keeps fading
        // even if another quadrant overrides it shortly after.
        activeCrossfade = StartCoroutine(CrossfadeRoutine(previousSource, zoneAudio));
    }

    private IEnumerator CrossfadeRoutine(AudioSource fadeOutSource, AudioSource fadeInSource)
    {
        float elapsed = 0f;
        float startOutVolume = fadeOutSource != null ? fadeOutSource.volume : 0f;
        float startInVolume = fadeInSource != null ? fadeInSource.volume : 0f;

        if (fadeInSource != null && fadeInSource.clip != null && !fadeInSource.isPlaying)
        {
            fadeInSource.Play();
        }

        float duration = Mathf.Max(0.01f, fadeDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            if (fadeOutSource != null && fadeOutSource != fadeInSource)
            {
                fadeOutSource.volume = Mathf.Lerp(startOutVolume, 0f, t);
            }

            if (fadeInSource != null)
            {
                fadeInSource.volume = Mathf.Lerp(startInVolume, activeVolume, t);
            }

            yield return null;
        }

        if (fadeOutSource != null && fadeOutSource != fadeInSource)
        {
            fadeOutSource.volume = 0f;
            fadeOutSource.Pause();
        }

        if (fadeInSource != null)
        {
            fadeInSource.volume = activeVolume;
        }

        activeCrossfade = null;
    }
}