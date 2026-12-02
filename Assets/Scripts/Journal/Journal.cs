using System;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Journal : MonoBehaviour
{
    public bool journalOpen;
    [SerializeField] private GameObject journal;
    [SerializeField] private InputActionReference journalReference;

    [SerializeField] private PolaroidCamera polaroidCamera;

    [Header("Journal Controls")]
    [SerializeField] private JournalController journalController;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerInteract playerInteract;

    private bool usingController;

    [SerializeField] private RawImage cubePhoto;
    [SerializeField] private RawImage spherePhoto;
    [SerializeField] private RawImage cylinderPhoto;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (journalController == null)
            journalController = journal.GetComponentInChildren<JournalController>(true);

        if (playerMovement == null)
            playerMovement = FindAnyObjectByType<PlayerMovement>();

        if (playerInteract == null)
            playerInteract = FindAnyObjectByType<PlayerInteract>();

        journal.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        CheckInputDevice();

        if (!journalOpen) return;

        Cursor.visible = !usingController;

        if (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame)
        {
            CloseJournal();
            return;
        }

        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null && UsedNavigationThisFrame())
        {
            if (journalController != null)
                journalController.SelectCurrentTab();
        }
    }

    private void OnEnable()
    {
        journalReference.action.Enable();
        journalReference.action.started += ToggleCamera;
    }

    private void OnDisable()
    {
        journalReference.action.started -= ToggleCamera;
        journalReference.action.Disable();
    }

    private void ToggleCamera(InputAction.CallbackContext context)
    {
        if (polaroidCamera.cameraOut) return;

        journalOpen = !journalOpen;
        journal.SetActive(journalOpen);

        UpdateJournalControls();
    }
    public void OpenJournal()
    {
        journal.SetActive(true);
        journalOpen = true;

        UpdateJournalControls();
    }

    public void CloseJournal()
    {
        journal.SetActive(false);
        journalOpen = false;

        UpdateJournalControls();
    }

    private void UpdateJournalControls()
    {
        if (playerMovement != null)
            playerMovement.enabled = !journalOpen;

        if (playerInteract != null)
            playerInteract.enabled = !journalOpen;

        if (journalOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = !usingController;

            if (journalController != null)
                journalController.SelectCurrentTab();
        }
        else
        {
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void CheckInputDevice()
    {
        Gamepad pad = Gamepad.current;
        if (pad != null)
        {
            bool padUsed = pad.leftStick.ReadValue().sqrMagnitude > 0.1f ||
                           pad.rightStick.ReadValue().sqrMagnitude > 0.1f ||
                           pad.dpad.ReadValue().sqrMagnitude > 0.1f ||
                           pad.buttonSouth.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame ||
                           pad.buttonNorth.wasPressedThisFrame || pad.buttonWest.wasPressedThisFrame ||
                           pad.leftShoulder.wasPressedThisFrame || pad.rightShoulder.wasPressedThisFrame ||
                           pad.startButton.wasPressedThisFrame || pad.selectButton.wasPressedThisFrame;

            if (padUsed)
            {
                usingController = true;
                return;
            }
        }

        Mouse mouse = Mouse.current;
        if (mouse != null && (mouse.delta.ReadValue().sqrMagnitude > 4f ||
                              mouse.leftButton.wasPressedThisFrame ||
                              mouse.rightButton.wasPressedThisFrame))
        {
            usingController = false;
            return;
        }

        Keyboard kb = Keyboard.current;
        if (kb != null && kb.anyKey.wasPressedThisFrame)
            usingController = false;
    }

    private bool UsedNavigationThisFrame()
    {
        Gamepad pad = Gamepad.current;
        if (pad != null && (pad.leftStick.ReadValue().sqrMagnitude > 0.25f ||
                            pad.dpad.ReadValue().sqrMagnitude > 0.25f ||
                            pad.buttonSouth.wasPressedThisFrame))
            return true;

        Keyboard kb = Keyboard.current;
        if (kb != null && (kb.wKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame ||
                           kb.sKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame ||
                           kb.upArrowKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame ||
                           kb.leftArrowKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame))
            return true;

        return false;
    }

    // checks the photos tag 
    public void AddPhoto(string photoTag, Texture2D photo)
    {
        switch (photoTag)
        {
            case "Cube":
                cubePhoto.texture = photo;
                break;
            case "Sphere":
                spherePhoto.texture = photo;
                break;
            case "Cylinder":
                cylinderPhoto.texture = photo;
                break;
            default:
                break;
        }
    }
}
