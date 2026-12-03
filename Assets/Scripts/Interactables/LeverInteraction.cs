using UnityEngine;

public class LeverInteraction : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform lever;
    [SerializeField] private float speed;
    [SerializeField] private float onAngle = -30f;
    [SerializeField] private float offAngle = 30f;
    [SerializeField] private NoiseMeter noiseMeter;

    public bool isOn = false;
    private Quaternion targetRotation;

    private void Start()
    {
        float startAngle = isOn ? onAngle : offAngle;
        targetRotation = Quaternion.Euler(0f, 0f, startAngle);
        lever.localRotation = targetRotation;
    }

    private void Update()
    {
        lever.localRotation = Quaternion.Lerp(lever.localRotation, targetRotation, Time.deltaTime * speed);
    }

    public void Interact()
    {
        // just to test
        Debug.Log("Interacting with lever");
        isOn = !isOn;
        AudioManager.Instance.playLeverSFX();
        if (isOn)
        {
            SoundSystem.MakeSound(transform.position, 100f, SoundPriority.High);
            if (noiseMeter != null)
                noiseMeter.AddNoise(75f);
        }

        float targetAngle = isOn ? onAngle : offAngle;
        targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
    }

}
