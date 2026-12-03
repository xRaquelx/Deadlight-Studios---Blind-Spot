using UnityEngine;

public class TriggerBlood : MonoBehaviour
{
    public BloodEffect bloodEffect;

    public void ShowBlood()
    {
        bloodEffect.ShowBlood();
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayDeath();
        }
    }
}
