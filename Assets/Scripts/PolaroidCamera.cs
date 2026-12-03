using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PolaroidCamera : MonoBehaviour
{
    // in movement script, we can call this to decide when players should move slower 
    public bool cameraOut = false;

    [Header("Action References")]
    [SerializeField] private InputActionReference cameraReference;
    [SerializeField] private InputActionReference pictureReference;

    [Header("Other References")]
    [SerializeField] private Transform playerCameraPos;
    [SerializeField] private Journal journalScript;
    [SerializeField] private GameObject camera;
    [SerializeField] private NoiseMeter noiseMeter;

    [Header("Polaroid Camera")]
    [SerializeField] private GameObject cameraOverlay;
    [SerializeField] private Camera polaroidCamera;
    [SerializeField] private RenderTexture photoRenderTexture;

    [Header("Animation References")]
    [SerializeField] private Animator cameraAnimator;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cameraOverlay.SetActive(false);
    }

    private void OnEnable()
    {
        // enabling the input action reference
        cameraReference.action.Enable();
        // subscribes to an event, which is called when the button is pressed
        cameraReference.action.started += ToggleCamera;

        pictureReference.action.Enable();
        pictureReference.action.started += TakePicture;
    }

    private void OnDisable()
    {
        cameraReference.action.started -= ToggleCamera;
        cameraReference.action.Disable();

        pictureReference.action.started -= TakePicture;
        pictureReference.action.Disable();
    }

    private void ToggleCamera(InputAction.CallbackContext context)
    {
        if (journalScript.journalOpen) return;

        // if the camera is out, make it not out
        cameraOut = !cameraOut;

        // animation of pulling it out/putting away
        cameraAnimator.SetBool("CameraOut", cameraOut);

    }

    private void TakePicture(InputAction.CallbackContext context)
    {
        if (!cameraOut) return;
        if (journalScript.journalOpen) return;

        SoundSystem.MakeSound(transform.position, 150f, SoundPriority.Distraction);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCamera();
        }

        if (noiseMeter != null)
            noiseMeter.AddNoise(60f);

        Ray ray = new Ray(playerCameraPos.position, playerCameraPos.forward);

        if (Physics.Raycast(ray, out RaycastHit hitInfo))
        {
            GameObject photographedObject = hitInfo.collider.gameObject;

            Debug.Log("Took picture");

            Texture2D photo = CapturePhoto();

            journalScript.AddPhoto(photographedObject.tag, photo);

            // Only put camera away and open journal if Auto Journal is enabled
            if (CameraSettings.Instance.isAuto)
            {
                journalScript.OpenJournal();

                cameraOut = false;
                cameraAnimator.SetBool("CameraOut", false);
                cameraOverlay.SetActive(false);
            }
        }
    }

    private Texture2D CapturePhoto()
    {
        // render the cams current view
        polaroidCamera.Render();

        // save currently active render text
        RenderTexture previousActive = RenderTexture.active;
        // select photo text to read pixel frm
        RenderTexture.active = photoRenderTexture;

        //create img with same res as render text
        Texture2D photo = new Texture2D(photoRenderTexture.width, photoRenderTexture.height, TextureFormat.RGB24, false);
        // copy render text pixels to img
        photo.ReadPixels(new Rect(0, 0, photoRenderTexture.width, photoRenderTexture.height), 0, 0);

        // apply copied pixels
        photo.Apply();

        // restore prev settings
        RenderTexture.active = previousActive;

        return photo;
    }

    public void StorePhoto(GameObject photographedObject)
    {
        Texture2D photo = CapturePhoto();

        journalScript.OpenJournal(); 
        cameraOut = false;
        cameraOverlay.SetActive(false);

        journalScript.AddPhoto(photographedObject.tag, photo);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

