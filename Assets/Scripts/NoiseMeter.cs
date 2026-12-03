using UnityEngine;
using UnityEngine.UI;

public class NoiseMeter : MonoBehaviour
{
    [Header("Noise Settings")]
    [SerializeField] private  float currentNoise;
    [SerializeField] private  float maxNoise = 100f;

    [SerializeField] private  float noiseDecay = 10f;

    [Header("UI")]
    [SerializeField] private  Slider noiseSlider;
    [SerializeField] private  Image fillImage;

    [Header("Colors")]
    [SerializeField] private  Color quietColor = Color.green;
    [SerializeField] private  Color mediumColor = Color.yellow;
    [SerializeField] private  Color loudColor = Color.red;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        currentNoise = 0f;

        if (noiseSlider != null)
        {
            noiseSlider.minValue = 0;
            noiseSlider.maxValue = maxNoise;
            noiseSlider.value = currentNoise;
        }
    }

    // Update is called once per frame
    private void Update()
    {
        // Gradually decrease noise
        currentNoise -= noiseDecay * Time.deltaTime;

        currentNoise = Mathf.Clamp(currentNoise, 0, maxNoise);

        UpdateUI();
    }

    public void AddNoise(float amount)
    {
        currentNoise += amount;

        currentNoise = Mathf.Clamp(currentNoise, 0, maxNoise);

        UpdateUI();
    }

    void UpdateUI()
    {
        if (noiseSlider != null)
            noiseSlider.value = currentNoise;

        if (fillImage != null)
        {
            float percentage = currentNoise / maxNoise;

            if (percentage < 0.3f)
                fillImage.color = quietColor;
            else if (percentage < 0.7f)
                fillImage.color = mediumColor;
            else
                fillImage.color = loudColor;
        }
    }
}
