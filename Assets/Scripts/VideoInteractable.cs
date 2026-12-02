using UnityEngine;
using UnityEngine.Video;

public class VideoInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private GameObject canvas;
    public void Interact()
    {
        // just to test
        Debug.Log("Interacting");
        videoPlayer.Play();
        canvas.SetActive(true);
    }
}
