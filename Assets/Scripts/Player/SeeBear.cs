using UnityEngine;

public class SeeBear : MonoBehaviour
{
    [SerializeField] private Transform playerCamera;
    [SerializeField] private GameObject trigger;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        RaycastHit hit;

        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit))
        {
            if (hit.collider.CompareTag("Bear"))
            {
                AudioManager.Instance.PlayWonderVoiceLine();
                enabled = false;
                trigger.SetActive(false);
            }
        }
    }
}
