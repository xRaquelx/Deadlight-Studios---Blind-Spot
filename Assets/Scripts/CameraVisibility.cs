using UnityEditor.Rendering;
using UnityEngine;

public class CameraVisibility : MonoBehaviour
{
    [SerializeField] private GameObject camera;
    [SerializeField] private GameObject cameraOverlay;
    [SerializeField] private GameObject cameraArm;

    public void CameraActive()
    {
        camera.SetActive(true);
    }
    public void CameraDeActive()
    {
        camera.SetActive(false);
    }

    public void CameraOverlayActive()
    {
        cameraOverlay.SetActive(true);
    }
    public void CameraOverlayDeActive()
    {
        cameraOverlay.SetActive(false);
    }

    public void HideCameraArm()
    {
        cameraArm.SetActive(false);
    }

    public void ShowCameraArm()
    {
        cameraArm.SetActive(true);
    }

}
