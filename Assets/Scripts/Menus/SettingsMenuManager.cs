using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class SettingsMenuManager : MonoBehaviour
{
    [Header("Menus")]
    public GameObject settingsMenu;
    public GameObject mainMenu;
    public GameObject pauseMenu;

    [Header("Tabs")]
    public GameObject generalPanel;
    public GameObject preferencesPanel;
    public Image generalTabImage;
    public Image preferencesTabImage;
    public Color activeTabColour = Color.white;
    public Color inactiveTabColour = new Color(0.55f, 0.55f, 0.55f);

    [Header("Buttons to select")]
    public GameObject generalFirstSelected;
    public GameObject preferencesFirstSelected;
    public GameObject mainMenuSettingsButton;
    public GameObject pauseMenuSettingsButton;

    [Header("Sliders")]
    public Slider volumeSlider;
    public Slider sensitivitySlider;
    public PlayerMovement playerMovement;

    [Header("Noise UI Settings")]
    public GameObject noiseMeter;
    public GameObject indicator;

    private const string NoiseUIKey = "NoiseUIType";

    // 0 = Noise Meter
    // 1 = Proximity Indicator
    private int noiseUIType = 0;

    private const string VolumeKey = "MasterVolume";
    private const string SensitivityKey = "LookSensitivity";
    private const float DefaultVolume = 1f;
    private const float DefaultSensitivity = 0.5f;

    private float baseMouseSensitivity;
    private float baseStickSensitivity;

    public bool IsOpen { get; private set; }
    public bool BlocksPauseInput => IsOpen || Time.frameCount == closedOnFrame;

    private bool openedFromPause = false;
    private int closedOnFrame = -1;

    void Start()
    {
        SetUpSliders();
        settingsMenu.SetActive(false);

        noiseUIType = PlayerPrefs.GetInt(NoiseUIKey, 0);
        UpdateNoiseUI();
    }

    private void SetUpSliders()
    {
        if (volumeSlider == null)
            volumeSlider = FindSlider("GeneralPanel/VolumeRow/VolumeSlider");

        if (sensitivitySlider == null)
            sensitivitySlider = FindSlider("GeneralPanel/SensRow/SensSlider");

        if (playerMovement == null)
            playerMovement = FindAnyObjectByType<PlayerMovement>(FindObjectsInactive.Include);

        if (playerMovement != null)
        {
            baseMouseSensitivity = playerMovement.mouseSensitivity;
            baseStickSensitivity = playerMovement.stickSensitivity;
        }

        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, DefaultVolume);
        float savedSensitivity = PlayerPrefs.GetFloat(SensitivityKey, DefaultSensitivity);

        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.SetValueWithoutNotify(savedVolume);
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
        else
        {
            Debug.LogWarning("SettingsMenuManager: couldn't find the volume slider.", this);
        }

        if (sensitivitySlider != null)
        {
            sensitivitySlider.minValue = 0f;
            sensitivitySlider.maxValue = 1f;
            sensitivitySlider.SetValueWithoutNotify(savedSensitivity);
            sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
        }
        else
        {
            Debug.LogWarning("SettingsMenuManager: couldn't find the sensitivity slider.", this);
        }

        ApplyVolume(savedVolume);
        ApplySensitivity(savedSensitivity);
    }

    private Slider FindSlider(string pathInsideSettingsMenu)
    {
        if (settingsMenu == null)
            return null;

        Transform found = settingsMenu.transform.Find(pathInsideSettingsMenu);
        return found != null ? found.GetComponent<Slider>() : null;
    }

    public void SetNoiseUI(int type)
    {
        noiseUIType = Mathf.Clamp(type, 0, 1);

        PlayerPrefs.SetInt(NoiseUIKey, noiseUIType);
        PlayerPrefs.Save();

        UpdateNoiseUI();
    }

    private void UpdateNoiseUI()
    {
        // Noise Meter
        if (noiseMeter != null)
            noiseMeter.SetActive(noiseUIType == 0);

        // Proximity Indicator
        if (indicator != null)
            indicator.SetActive(noiseUIType == 1);
    }

    public void SetVolume(float value)
    {
        ApplyVolume(value);
        PlayerPrefs.SetFloat(VolumeKey, value);
        PlayerPrefs.Save();
    }

    public void SetSensitivity(float value)
    {
        ApplySensitivity(value);
        PlayerPrefs.SetFloat(SensitivityKey, value);
        PlayerPrefs.Save();
    }

    private void ApplyVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
    }

    private void ApplySensitivity(float value)
    {
        if (playerMovement == null)
            return;

        float multiplier = Mathf.Pow(4f, Mathf.Clamp01(value) * 2f - 1f);

        playerMovement.mouseSensitivity = baseMouseSensitivity * multiplier;
        playerMovement.stickSensitivity = baseStickSensitivity * multiplier;
    }

    void Update()
    {
        if (!IsOpen)
            return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            CloseSettings();

        if (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame)
            CloseSettings();

        if (Gamepad.current != null && Gamepad.current.leftShoulder.wasPressedThisFrame)
            ShowGeneralTab();

        if (Gamepad.current != null && Gamepad.current.rightShoulder.wasPressedThisFrame)
            ShowPreferencesTab();
    }

    public void OpenFromMainMenu()
    {
        openedFromPause = false;
        mainMenu.SetActive(false);
        OpenSettings();
    }

    public void OpenFromPauseMenu()
    {
        openedFromPause = true;
        pauseMenu.SetActive(false);
        OpenSettings();
    }

    private void OpenSettings()
    {
        settingsMenu.SetActive(true);
        IsOpen = true;
        ShowGeneralTab();
    }

    public void CloseSettings()
    {
        Debug.Log("CloseSettings called");

        settingsMenu.SetActive(false);
        IsOpen = false;
        closedOnFrame = Time.frameCount;

        if (openedFromPause)
        {
            pauseMenu.SetActive(true);
            Select(pauseMenuSettingsButton);
        }
        else
        {
            mainMenu.SetActive(true);
            Select(mainMenuSettingsButton);
        }
    }

    public void ShowGeneralTab()
    {
        generalPanel.SetActive(true);
        preferencesPanel.SetActive(false);

        if (generalTabImage != null) generalTabImage.color = activeTabColour;
        if (preferencesTabImage != null) preferencesTabImage.color = inactiveTabColour;

        Select(generalFirstSelected);
    }

    public void ShowPreferencesTab()
    {
        generalPanel.SetActive(false);
        preferencesPanel.SetActive(true);

        if (generalTabImage != null) generalTabImage.color = inactiveTabColour;
        if (preferencesTabImage != null) preferencesTabImage.color = activeTabColour;

        Select(preferencesFirstSelected);
    }

    private void Select(GameObject target)
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(target);
    }
}