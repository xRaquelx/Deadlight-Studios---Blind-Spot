using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 10f;
    public float gravity = -50f;

    [Header("Looking")]
    public Transform cameraTransform;
    public Transform polaroidCameraTransform;
    public float mouseSensitivity = 0.1f;
    public float stickSensitivity = 150f;
    public float minPitch = -80f;
    public float maxPitch = 80f;

    [Header("Animation")]
    public Animator animator;
    public float animationDampTime = 0.1f;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    [Header("Footsteps")]
    public float footstepInterval = 0.4f;
    private float footstepTimer;

    private CharacterController controller;
    private float pitch;
    private float verticalVelocity;
    private bool animatorHasSpeed;

    [Header("Noise Meter")]
    public NoiseMeter noiseMeter;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator != null)
        {
            foreach (AnimatorControllerParameter p in animator.parameters)
            {
                if (p.nameHash == SpeedHash && p.type == AnimatorControllerParameterType.Float)
                    animatorHasSpeed = true;
            }

            if (!animatorHasSpeed)
                Debug.LogWarning("PlayerMovement: Morgan's Animator has no float parameter called \"Speed\", so the walk animation won't be driven.", this);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleLook();
        HandleMovement();
    }

    void HandleLook()
    {
        Vector2 look = Vector2.zero;

        // Mouse: delta is already per-frame, so no deltaTime
        if (Mouse.current != null)
            look += Mouse.current.delta.ReadValue() * mouseSensitivity;

        // Right stick: it's a rate, so it needs deltaTime
        if (Gamepad.current != null)
        {
            Vector2 stick = Gamepad.current.rightStick.ReadValue();
            look += stick * stickSensitivity * Time.deltaTime;
        }

        // Left/right turns the whole body
        transform.Rotate(Vector3.up * look.x);

        // Up/down tilts only the camera
        pitch = Mathf.Clamp(pitch - look.y, minPitch, maxPitch);
        if (cameraTransform != null)
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        if (polaroidCameraTransform != null)
            polaroidCameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void HandleMovement()
    {
        Vector2 input = Vector2.zero;

        // Keyboard controls
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed)
                input.y += 1f;

            if (Keyboard.current.aKey.isPressed)
                input.x -= 1f;

            if (Keyboard.current.sKey.isPressed)
                input.y -= 1f;

            if (Keyboard.current.dKey.isPressed)
                input.x += 1f;
        }

        // Controller controls
        if (Gamepad.current != null)
        {
            Vector2 controllerInput = Gamepad.current.leftStick.ReadValue();

            // D-pad support
            if (Gamepad.current.dpad.left.isPressed)
                controllerInput.x -= 1f;

            if (Gamepad.current.dpad.right.isPressed)
                controllerInput.x += 1f;

            if (Gamepad.current.dpad.down.isPressed)
                controllerInput.y -= 1f;

            if (Gamepad.current.dpad.up.isPressed)
                controllerInput.y += 1f;

            // Prefer controller input when it is being used
            if (controllerInput.sqrMagnitude > 0.01f)
                input = controllerInput;
        }

        input = Vector2.ClampMagnitude(input, 1f);

        Vector3 movement = transform.right * input.x + transform.forward * input.y;

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;
        movement.y = verticalVelocity;

        controller.Move(movement * moveSpeed * Time.deltaTime);

        if (animator != null && animatorHasSpeed)
            animator.SetFloat(SpeedHash, input.magnitude, animationDampTime, Time.deltaTime);
        HandleFootsteps(input);
    }

    void HandleFootsteps(Vector2 input)
    {
        // Don't make sounds if we're not grounded or moving
        if (!controller.isGrounded || input.magnitude < 0.1f)
        {
            footstepTimer = 0f;
            return;
        }

        footstepTimer -= Time.deltaTime;

        if (footstepTimer <= 0f)
        {
            // Play the actual footstep audio
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayFootstep();
            }

            // Send a sound event for enemies to hear
            SoundSystem.MakeSound(transform.position, 20f, SoundPriority.Low);

            if (noiseMeter != null)
                noiseMeter.AddNoise(5f);

            footstepTimer = footstepInterval;
        }
    }
}