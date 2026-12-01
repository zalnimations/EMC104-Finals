using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class LevelSelectNavigation : MonoBehaviour
{
    // Menu Screens
    public CanvasGroup modeSelectGroup;
    public CanvasGroup godSelectGroup;
    public CanvasGroup backButton;

    // Screen Contents
    public CanvasGroup[] modeSelectContent;
    public CanvasGroup[] godSelectContent;

    // Sequence
    private Sequence currentTween;
    private float duration = 0.4f;
    private float stagger = 0.08f;
    private float godStagger = 0.25f;
    private bool choseGodSelection = false;

    private void Awake()
    {
        // Mode Select
        modeSelectGroup.interactable = false;
        ResetContent(modeSelectContent);
        // God Select
        godSelectGroup.alpha = 0f;
        godSelectGroup.interactable = false;
        godSelectGroup.blocksRaycasts = false;
        // Back Button
        backButton.alpha = 0f;
        backButton.interactable = false;

        // Begin sequence
        currentTween = DOTween.Sequence();
        currentTween.Append(CreateContentIntro(modeSelectContent, false));
        currentTween.Append(backButton.DOFade(1f, 1f));
        currentTween.OnComplete(() =>
        {
            modeSelectGroup.interactable = true;
            backButton.interactable = true;
        });
        currentTween.OnKill(() => currentTween = null);
    }

    public void StartGauntlet()
    {
        // Ends currently active tween
        currentTween?.Kill();

        // Set necessary values
        modeSelectGroup.interactable = false;
        backButton.interactable = false;
        GameManager.selectedLevel = 1;
        GameManager.guantlet = true;
        GameManager.health = 5;
        GameManager.quickThought = 0;

        // DOTween sequence
        currentTween = DOTween.Sequence();
        currentTween.Append(modeSelectGroup.DOFade(0f, 1f));
        currentTween.Join(backButton.DOFade(0f, 1f));
        currentTween.OnKill(() =>
        {
            currentTween = null;
            SceneManager.LoadScene("MockGameplay");
        });
    }

    public void StartPractice(int level)
    {
        // Ends currently active tween
        currentTween?.Kill();

        // Set necessary values
        modeSelectGroup.interactable = false;
        backButton.interactable = false;
        GameManager.selectedLevel = level;
        GameManager.guantlet = false;
        GameManager.health = 5;
        GameManager.quickThought = 0;

        // DOTween sequence
        currentTween = DOTween.Sequence();
        currentTween.Append(godSelectGroup.DOFade(0f, 1f));
        currentTween.Join(backButton.DOFade(0f, 1f));
        currentTween.OnKill(() =>
        {
            currentTween = null;
            SceneManager.LoadScene("MockGameplay");
        });
    }

    private void BackToMainMenu()
    {
        // Ends currently active tween
        currentTween?.Kill();

        // Set necessary values
        modeSelectGroup.interactable = false;
        backButton.interactable = false;

        // DOTween sequence
        currentTween = DOTween.Sequence();
        currentTween.Append(modeSelectGroup.DOFade(0f, 1f));
        currentTween.Join(backButton.DOFade(0f, 1f));
        currentTween.OnKill(() =>
        {
            currentTween = null;
            SceneManager.LoadScene("MainMenu");
        });
    }

    public void OpenGodSelection()
    {
        // Ends currently active tween
        currentTween?.Kill();

        // Set necessary values
        choseGodSelection = true;
        modeSelectGroup.interactable = false;
        godSelectGroup.interactable = false;
        godSelectGroup.blocksRaycasts = true;
        ResetContent(godSelectContent);

        // DOTween sequence
        currentTween = DOTween.Sequence();
        currentTween.Append(modeSelectGroup.DOFade(0f, 0.25f));
        currentTween.Append(godSelectGroup.DOFade(1f, duration));
        currentTween.Insert(0.65f, DisplayUnlockedGods());
        currentTween.OnComplete(() => godSelectGroup.interactable = true);
        currentTween.OnKill(() => currentTween = null);
    }

    private void CloseGodSelection()
    {
        // Ends currently active tween
        currentTween?.Kill();

        // Set necessary values
        choseGodSelection = false;
        modeSelectGroup.interactable = false;
        godSelectGroup.interactable = false;
        godSelectGroup.blocksRaycasts = false;
        ResetContent(modeSelectContent);

        // DOTween sequence
        currentTween = DOTween.Sequence();
        currentTween.Append(godSelectGroup.DOFade(0f, duration));
        currentTween.Append(modeSelectGroup.DOFade(1f, 0.25f));
        currentTween.Insert(0.65f, CreateContentIntro(modeSelectContent, false));
        currentTween.OnComplete(() => modeSelectGroup.interactable = true);
        currentTween.OnKill(() => currentTween = null);
    }

    public void BackButton()
    {
        if (choseGodSelection)
        {
            CloseGodSelection();
        }
        else
        {
            BackToMainMenu();
        }
    }

    private Sequence DisplayUnlockedGods()
    {
        Sequence unlockedGods = DOTween.Sequence();

        for (int i = 0; i < GameManager.unlockedLevels; i++)
        {
            float time = i * godStagger;

            unlockedGods.Insert(time, godSelectContent[i].DOFade(1f, 0.5f));
        }

        return unlockedGods;
    }

    private Sequence CreateContentIntro(CanvasGroup[] content, bool invert)
    {
        Sequence contentSequence = DOTween.Sequence();

        for (int i = 0; i < content.Length; i++)
        {
            float time = i * stagger;

            contentSequence.Insert(time, content[i].DOFade(invert ? 0f : 1f, 0.2f));
        }

        return contentSequence;
    }

    private void ResetContent(CanvasGroup[] content)
    {
        for (int i = 0; i < content.Length; i++)
        {
            content[i].alpha = 0f;
        }
    }
}
