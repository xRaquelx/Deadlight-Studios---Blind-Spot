
using UnityEngine;
using UnityEngine.UI;

public class LeverNoiseIndicator : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform lever;
    public GameObject indicator;
    public Image indicatorImage;

    [Header("Distance Settings")]
    public float detectionDistance = 8f;
    public float closeDistance = 3f;

    [Header("Colors")]
    public Color warningColor = Color.yellow;
    public Color dangerColor = Color.red;

    [Header("Settings")]
    public bool isEnabled = true;

    private void Start()
    {
        UpdateIndicatorVisibility();
    }

    private void Update()
    {
        UpdateIndicatorVisibility();

        if (!isEnabled)
            return;

        if (player == null || lever == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            lever.position
        );

        if (distance > detectionDistance)
            return;

        if (indicatorImage != null)
        {
            if (distance <= closeDistance)
                indicatorImage.color = dangerColor;
            else
                indicatorImage.color = warningColor;
        }
    }

    public void UpdateIndicatorVisibility()
    {
        if (indicator == null)
            return;

        if (!isEnabled || player == null || lever == null)
        {
            indicator.SetActive(false);
            return;
        }

        float distance = Vector3.Distance(
            player.position,
            lever.position
        );

        indicator.SetActive(distance <= detectionDistance);
    }
}
