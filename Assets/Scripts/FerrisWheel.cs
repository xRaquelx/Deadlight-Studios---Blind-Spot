using UnityEngine;


public class FerrisWheel : MonoBehaviour
{
    [SerializeField] private LeverInteraction lever;
    [SerializeField] private float spinSpeed = 30f;
    [SerializeField] private Transform[] carts;

    // Stores the original world rotation of each cart
    private Quaternion cartRotation;

    // for stopping
    private bool stopping;
    private float targetAngle;
    private float currentAngle;

    private bool wasOn;

    private void Start()
    {
        cartRotation = carts[0].rotation;

        wasOn = lever.isOn;
    }

    private void Update()
    {
        if (lever.isOn)
        {
            stopping = false;
            currentAngle += spinSpeed * Time.deltaTime;
        }
        else if (wasOn && !lever.isOn)
        {
            // Find the next stopping position
            targetAngle = Mathf.Ceil(currentAngle / 45f) * 45f;
            stopping = true;
        }

        if (stopping)
        {
            currentAngle = Mathf.MoveTowards(
                currentAngle,
                targetAngle,
                spinSpeed * Time.deltaTime
            );

            if (Mathf.Approximately(currentAngle, targetAngle))
            {
                stopping = false;
            }
        }

        transform.localRotation = Quaternion.Euler(0f, 0f, currentAngle);

        wasOn = lever.isOn;
    }

    private void LateUpdate()
    {
        foreach (Transform cart in carts)
        {
            cart.rotation = cartRotation;
        }
    }
}

