using UnityEngine;

public class PageFlipEvent : MonoBehaviour
{
    public JournalController journalController;

    public void ChangeSectionDuringFlip()
    {
        journalController.ChangeSectionDuringFlip();
    }
}
