using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    [Header("Tutorial UI")]
    [SerializeField] private GameObject tutorialRoot;
    [SerializeField] private GameObject[] tutorialPages;

    [Header("Buttons")]
    [SerializeField] private Button nextButton;
    [SerializeField] private Button tutorialButton;

    private TMP_Text nextButtonText;

    private int currentPage = 0;

    private void Start()
    {
        if (tutorialRoot == null)
        {
            Debug.LogError("TutorialManager: не назначен Tutorial Root!");
            return;
        }

        if (tutorialPages == null || tutorialPages.Length == 0)
        {
            Debug.LogError("TutorialManager: страницы туториала не назначены!");
            return;
        }

        if (nextButton == null || tutorialButton == null)
        {
            Debug.LogError("TutorialManager: не назначены кнопки!");
            return;
        }

        nextButtonText = nextButton.GetComponentInChildren<TMP_Text>(true);

        if (nextButtonText == null)
        {
            Debug.LogWarning("TutorialManager: не найден TextMeshPro внутри кнопки Далее.");
        }

        tutorialRoot.SetActive(false);

        tutorialButton.onClick.AddListener(OpenTutorial);
        nextButton.onClick.AddListener(NextPage);
    }

    public void OpenTutorial()
    {
        if (tutorialRoot == null || tutorialPages.Length == 0)
            return;

        currentPage = 0;

        tutorialRoot.SetActive(true);

        ShowCurrentPage();
    }

    private void NextPage()
    {
        currentPage++;

        if (currentPage >= tutorialPages.Length)
        {
            CloseTutorial();
            return;
        }

        ShowCurrentPage();
    }

    private void ShowCurrentPage()
    {
        for (int i = 0; i < tutorialPages.Length; i++)
        {
            if (tutorialPages[i] != null)
            {
                tutorialPages[i].SetActive(i == currentPage);
            }
        }

        if (nextButtonText != null)
        {
            if (currentPage == tutorialPages.Length - 1)
                nextButtonText.text = "Закрыть";
            else
                nextButtonText.text = "Далее";
        }
    }

    private void CloseTutorial()
    {
        if (tutorialRoot != null)
            tutorialRoot.SetActive(false);
    }

    private void OnDestroy()
    {
        if (tutorialButton != null)
            tutorialButton.onClick.RemoveListener(OpenTutorial);

        if (nextButton != null)
            nextButton.onClick.RemoveListener(NextPage);
    }
}