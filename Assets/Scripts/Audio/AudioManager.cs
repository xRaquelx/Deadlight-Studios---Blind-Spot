
using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource playerFootstepsSource;
    [SerializeField] private AudioSource playerSource;
    [SerializeField] private AudioSource ferrisWheelSource;
    [SerializeField] private AudioSource gearsSource;
    [SerializeField] private AudioSource leverSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip[] footsteps;
    [SerializeField] private AudioClip machine;
    [SerializeField] private AudioClip gears;
    [SerializeField] private AudioClip lever;
    [SerializeField] private AudioClip wonderWhatsUpThere;
    [SerializeField] private AudioClip camera;
    [SerializeField] private AudioClip death;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlayLeverSFX()
    {
        if (leverSource == null) return;
        leverSource.PlayOneShot(lever);
    }

    public void PlayWonderVoiceLine()
    {
        if (playerSource == null) return;
        playerSource.PlayOneShot(wonderWhatsUpThere);
    }

    public void PlayCamera()
    {
        if (playerSource == null) return;
        playerSource.PlayOneShot(camera);
    }
    public void PlayDeath()
    {
        if (playerSource == null) return;
        playerSource.PlayOneShot(death);
    }



    public void PlayFootstep()
    {
        if (footsteps == null || footsteps.Length == 0)
        {
            Debug.LogWarning("No footstep clips assigned!");
            return;
        }

        AudioClip clip = footsteps[Random.Range(0, footsteps.Length)];

        playerFootstepsSource.pitch = Random.Range(0.9f, 1.1f);

        playerFootstepsSource.PlayOneShot(clip, Random.Range(0.8f, 1.0f));
    }


    // FERRIS WHEEL AUDIO

    public void StartFerrisWheelAudio(float fadeDuration = 0.5f)
    {
        StopAllCoroutines();
        StartCoroutine(FadeFerrisWheelAudio(1f, fadeDuration, true));
    }

    public void StopFerrisWheelAudio(float fadeDuration = 0.5f)
    {
        StopAllCoroutines();
        StartCoroutine(FadeFerrisWheelAudio(0f, fadeDuration, false));
    }

    private IEnumerator FadeFerrisWheelAudio(float targetVolume, float duration, bool playAudio)
    {
        if (playAudio)
        {
            ferrisWheelSource.clip = machine;
            ferrisWheelSource.loop = true;

            gearsSource.clip = gears;
            gearsSource.loop = true;

            ferrisWheelSource.volume = 0f;
            gearsSource.volume = 0f;

            ferrisWheelSource.Play();
            gearsSource.Play();
        }

        float startVolume = ferrisWheelSource.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float volume = Mathf.Lerp(startVolume, targetVolume, elapsed / duration);

            ferrisWheelSource.volume = volume;
            gearsSource.volume = volume;

            yield return null;
        }

        ferrisWheelSource.volume = targetVolume;
        gearsSource.volume = targetVolume;

        if (!playAudio)
        {
            ferrisWheelSource.Stop();
            gearsSource.Stop();
        }
    }

}
