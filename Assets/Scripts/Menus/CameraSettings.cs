using UnityEngine;

public class CameraSettings : MonoBehaviour
{
    public static CameraSettings Instance;
    public bool isAuto = false;

    // instance to reference in journal script
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); 
    }

    public void SetAutoSetting()
    {
        isAuto = true;
    }
    public void SetThreeSecondSetting()
    {
        isAuto = false;
    }
}
