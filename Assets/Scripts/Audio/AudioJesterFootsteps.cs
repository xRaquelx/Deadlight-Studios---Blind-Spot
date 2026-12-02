using UnityEngine;

public class AudioJesterFootsteps : MonoBehaviour
{
    [SerializeField] private AudioSource footstepsSource;
    [SerializeField] private AudioClip footstep;

    public void PlayJesterFootstep()
    {
        if (footstep == null)
            return;


        footstepsSource.pitch = Random.Range(0.9f, 1.1f);
        footstepsSource.PlayOneShot(footstep, Random.Range(0.8f, 1f));
    }

    public void PlayJesterRun()
    {
        if (footstep == null)
            return;


        footstepsSource.pitch = Random.Range(0.9f, 1.1f);
        footstepsSource.PlayOneShot(footstep, Random.Range(0.8f, 1f));
    }
}
