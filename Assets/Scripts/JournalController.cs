using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class JournalController : MonoBehaviour
{
    [System.Serializable]
    public class JournalEntry
    {
        public Button entryButton;

        public string title;

        [TextArea(3, 8)]
        public string description;

        public Sprite image;
    }

    [System.Serializable]
    public class JournalSection
    {
        [Header("Section Navigation")]
        public Button tabButton;
        public GameObject leftContent;
        public GameObject rightContent;
        public Animator tabAnimator;

        [Header("Entries")]
        public JournalEntry[] entries;

        [Header("Right Page Details")]
        public TMP_Text detailTitle;
        public TMP_Text detailDescription;
        public Image detailImage;

        [Header("Page Animations")]
        public Animator leftPageAnimator;
        public Animator rightPageAnimator;

    }

    [Header("Journal Sections")]
    public JournalSection[] sections;

    private int currentSection = 0;
    private int pendingSection = 0;

    void Start()
    {
        // Connect the category tabs
        for (int i = 0; i < sections.Length; i++)
        {
            int index = i;

            if (sections[i].tabButton != null)
            {
                sections[i].tabButton.onClick.AddListener(
                    () => OpenSection(index)
                );
            }

            // Connect each entry button
            foreach (JournalEntry entry in sections[i].entries)
            {
                if (entry.entryButton != null)
                {
                    JournalEntry selectedEntry = entry;

                    // Make the left button text match the entry title
                    TMP_Text buttonText =
                        entry.entryButton.GetComponentInChildren<TMP_Text>();

                    if (buttonText != null)
                    {
                        buttonText.text = entry.title;
                    }

                    entry.entryButton.onClick.AddListener(
                        () => ShowEntry(selectedEntry)
                    );
                }
            }
        }

        OpenSection(0);
    }

    public void OpenSection(int sectionIndex)
    {
        if (sectionIndex < 0 || sectionIndex >= sections.Length)
            return;

        if (sectionIndex == currentSection)
            return;

        pendingSection = sectionIndex;

        // Moving forward: flip the left page
        if (sectionIndex > currentSection)
        {
            sections[currentSection].leftPageAnimator.SetTrigger("Flip");
        }
        // Moving backward: flip the right page
        else
        {
            sections[currentSection].rightPageAnimator.SetTrigger("Flip");
        }

        // Bring the selected tab to the front
        sections[sectionIndex].tabButton.transform.SetAsLastSibling();
    }

    public void ChangeSectionDuringFlip()
    {
        // Update the current section
        currentSection = pendingSection;

        // Switch the visible category
        for (int i = 0; i < sections.Length; i++)
        {
            bool isSelected = i == currentSection;

            sections[i].leftContent.SetActive(isSelected);
            sections[i].rightContent.SetActive(isSelected);
        }

        // Clear the previous entry details
        ClearDetails();
    
}

    public void ShowEntry(JournalEntry entry)
    {
        JournalSection section = sections[currentSection];

        // Update title and description
        if (section.detailTitle != null)
            section.detailTitle.text = entry.title;

        if (section.detailDescription != null)
            section.detailDescription.text = entry.description;

        // Update image if this section uses one
        if (section.detailImage != null)
        {
            section.detailImage.sprite = entry.image;
            section.detailImage.enabled = entry.image != null;
        }
    }

    void ClearDetails()
    {
        JournalSection section = sections[currentSection];

        if (section.detailTitle != null)
            section.detailTitle.text = "";

        if (section.detailDescription != null)
            section.detailDescription.text = "";

        if (section.detailImage != null)
        {
            section.detailImage.sprite = null;
            section.detailImage.enabled = false;
        }
    }
}

