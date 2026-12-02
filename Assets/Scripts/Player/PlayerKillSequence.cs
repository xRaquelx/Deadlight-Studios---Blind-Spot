
using UnityEngine;
using System.Collections;

public class PlayerKillSequence : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform jester;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Transform killCameraPosition;
    [SerializeField] private GameObject player;
    [SerializeField] private BloodEffect bloodEffect;

    [Header("Settings")]
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float cameraMoveSpeed = 3f;
    [SerializeField] private float bloodDelay = 4.1f;

    private bool isBeingKilled;

    public void StartKillSequence()
    {
        if (isBeingKilled) return;

        isBeingKilled = true;

        // Disable player movement
        GetComponent<PlayerMovement>().enabled = false;

        StartCoroutine(KillSequence());
    }

    IEnumerator KillSequence()
    {
        player.SetActive(false);

        // Turn player towards Jester
        Vector3 direction = jester.position - transform.position;
        direction.y = 0f;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        while (Quaternion.Angle(transform.rotation, targetRotation) > 1f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                Time.deltaTime * rotationSpeed
            );

            yield return null;
        }

        transform.rotation = targetRotation;

        // Move camera to the kill camera position
        while (Vector3.Distance(cameraTransform.position, killCameraPosition.position) > 0.05f)
        {
            cameraTransform.position = Vector3.Lerp(
                cameraTransform.position,
                killCameraPosition.position,
                Time.deltaTime * cameraMoveSpeed
            );

            cameraTransform.rotation = Quaternion.Slerp(
                cameraTransform.rotation,
                killCameraPosition.rotation,
                Time.deltaTime * cameraMoveSpeed
            );

            yield return null;
        }

        cameraTransform.position = killCameraPosition.position;
        cameraTransform.rotation = killCameraPosition.rotation;

        yield return new WaitForSeconds(bloodDelay);
    }
}
