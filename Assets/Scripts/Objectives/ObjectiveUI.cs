using System.Collections;
using TMPro;
using UnityEngine;

public class ObjectiveUI : MonoBehaviour
{
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private LeverInteraction carouselLever;
    [SerializeField] private float crossedOutTime = 2f;
    [SerializeField] private MainMenuManager mainMenuManager;

    private bool done = false;
    private bool leverStartedOn;

    void Start()
    {
        if (objectiveText == null)
            objectiveText = GetComponent<TMP_Text>();

        if (mainMenuManager == null)
            mainMenuManager = FindAnyObjectByType<MainMenuManager>();

        if (carouselLever != null)
            leverStartedOn = carouselLever.isOn;

        objectiveText.text = "Objective\nPull the carousel lever";
    }

    void Update()
    {
        bool inMainMenu = mainMenuManager != null && mainMenuManager.IsInMainMenu;
        bool paused = Time.timeScale == 0f;
        objectiveText.enabled = !inMainMenu && !paused;

        if (!done && carouselLever != null && carouselLever.isOn != leverStartedOn)
        {
            done = true;
            StartCoroutine(NextObjective());
        }
    }

    private IEnumerator NextObjective()
    {
        // <s> crosses the text out
        objectiveText.text = "Objective\n<s>Pull the carousel lever</s>";

        yield return new WaitForSeconds(crossedOutTime);

        objectiveText.text = "Objective\nFind what is in the carousel cart";
    }
}
