using UnityEngine;

public class CameraSettings : MonoBehaviour
{
    public static CameraSettings Instance;
    public bool isAuto = false;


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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
