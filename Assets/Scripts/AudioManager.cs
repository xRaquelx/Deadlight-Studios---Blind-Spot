
using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource uiSource;
    [SerializeField] private AudioSource playerFootstepsSource;
    [SerializeField] private AudioSource ferrisWheelSource;
    [SerializeField] private AudioSource gearsSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip[] footsteps;
    [SerializeField] private AudioClip machine;
    [SerializeField] private AudioClip gears;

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

    //------- MUSIC----------------------------------------------

    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (clip == null) return;

        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    //----- UI AUDIO---------------------------------------------

    public void PlayUI(AudioClip clip)
    {
        if (clip == null) return;

        uiSource.PlayOneShot(clip);
    }

    // 3D AUDIO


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

        Debug.Log("Footstep played: " + clip.name);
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
