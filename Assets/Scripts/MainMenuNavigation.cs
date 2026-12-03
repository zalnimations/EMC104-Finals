using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class MainMenuNavigation : MonoBehaviour
{
    // Menu Screens
    public RectTransform mainMenu;
    public RectTransform settingsMenu;
    public RectTransform creditsScreen;
    public CanvasGroup mainMenuGroup;
    public CanvasGroup settingsMenuGroup;
    public CanvasGroup creditsScreenGroup;

    // Screen Contents
    public CanvasGroup[] mainMenuContent;
    public CanvasGroup[] settingsMenuContent;
    public CanvasGroup[] creditsScreenContent;

    // Target Positions
    public RectTransform startPoint;
    public RectTransform endPoint;
    public RectTransform olympusEntrance;

    // Sequence
    private Sequence currentTween;
    private float duration = 0.4f;
    private float stagger = 0.08f;

    private void Awake()
    {
        // Main Menu
        mainMenuGroup.alpha = 0f;
        mainMenuGroup.interactable = false;
        ResetContent(mainMenuContent);
        // Settings Menu
        settingsMenu.position = startPoint.position;
        settingsMenuGroup.alpha = 0f;
        settingsMenuGroup.blocksRaycasts = false;
        settingsMenuGroup.interactable = false;
        // Credits
        creditsScreen.position = startPoint.position;
        creditsScreenGroup.alpha = 0f;
        creditsScreenGroup.blocksRaycasts = false;
        creditsScreenGroup.interactable = false;

        // Begin sequence
        currentTween = DOTween.Sequence();
        currentTween.Append(mainMenuGroup.DOFade(1f, 1f));
        currentTween.Insert(1.08f, CreateContentIntro(mainMenuContent, false));
        currentTween.OnComplete(() => mainMenuGroup.interactable = true);
        currentTween.OnKill(() => currentTween = null);
    }

    public void StartGame()
    {
        // Ends currently active tween
        currentTween?.Kill();

        // Set necessary values
        mainMenuGroup.interactable = false;

        // DOTween sequence
        currentTween = DOTween.Sequence();
        currentTween.Append(CreateContentIntro(mainMenuContent, true));
        currentTween.Append(mainMenuGroup.DOFade(0f, 1f));
        currentTween.Join(mainMenu.DOMove(olympusEntrance.position, 1.2f).SetEase(Ease.OutSine));
        currentTween.Join(mainMenu.DOScale(3f, 1.2f).SetEase(Ease.OutSine));
        currentTween.OnKill(() =>
        {
            currentTween = null;
            SceneManager.LoadScene("LevelSelect");
        });
    }

    public void OpenSettingsMenu()
    {
        // Ends currently active tween
        currentTween?.Kill();

        // Set necessary values
        mainMenuGroup.interactable = false;
        settingsMenuGroup.interactable = false;
        settingsMenuGroup.blocksRaycasts = true;
        ResetContent(settingsMenuContent);

        // DOTween sequence
        currentTween = DOTween.Sequence();
        currentTween.Append(mainMenuGroup.DOFade(0f, 0.25f));
        currentTween.Append(settingsMenuGroup.DOFade(1f, duration));
        currentTween.Join(settingsMenu.DOMove(endPoint.position, duration).SetEase(Ease.OutCubic));
        currentTween.Insert(0.73f, CreateContentIntro(settingsMenuContent, false));
        currentTween.OnComplete(() => settingsMenuGroup.interactable = true);
        currentTween.OnKill(() => currentTween = null);
    }

    public void CloseSettingsMenu()
    {
        // Ends currently active tween
        currentTween?.Kill();

        // Set necessary values
        mainMenuGroup.interactable = false;
        settingsMenuGroup.interactable = false;
        settingsMenuGroup.blocksRaycasts = false;
        ResetContent(mainMenuContent);

        // DOTween sequence
        currentTween = DOTween.Sequence();
        currentTween.Append(settingsMenuGroup.DOFade(0f, duration));
        currentTween.Join(settingsMenu.DOMove(startPoint.position, duration).SetEase(Ease.InCubic));
        currentTween.Append(mainMenuGroup.DOFade(1f, 0.25f));
        currentTween.Insert(0.73f, CreateContentIntro(mainMenuContent, false));
        currentTween.OnComplete(() => mainMenuGroup.interactable = true);
        currentTween.OnKill(() => currentTween = null);
    }

    public void OpenCreditsScreen()
    {
        // Ends currently active tween
        currentTween?.Kill();

        // Set necessary values
        mainMenuGroup.interactable = false;
        creditsScreenGroup.interactable = false;
        creditsScreenGroup.blocksRaycasts = true;
        ResetContent(creditsScreenContent);

        // DOTween sequence
        currentTween = DOTween.Sequence();
        currentTween.Append(mainMenuGroup.DOFade(0f, 0.25f));
        currentTween.Append(creditsScreenGroup.DOFade(1f, duration));
        currentTween.Join(creditsScreen.DOMove(endPoint.position, duration).SetEase(Ease.OutCubic));
        currentTween.Insert(0.73f, CreateContentIntro(creditsScreenContent, false));
        currentTween.OnComplete(() => creditsScreenGroup.interactable = true);
        currentTween.OnKill(() => currentTween = null);
    }

    public void CloseCreditsScreen()
    {
        // Ends currently active tween
        currentTween?.Kill();

        // Set necessary values
        mainMenuGroup.interactable = false;
        creditsScreenGroup.interactable = false;
        creditsScreenGroup.blocksRaycasts = false;
        ResetContent(mainMenuContent);

        // DOTween sequence
        currentTween = DOTween.Sequence();
        currentTween.Append(creditsScreenGroup.DOFade(0f, duration));
        currentTween.Join(creditsScreen.DOMove(startPoint.position, duration).SetEase(Ease.InCubic));
        currentTween.Append(mainMenuGroup.DOFade(1f, 0.25f));
        currentTween.Insert(0.73f, CreateContentIntro(mainMenuContent, false));
        currentTween.OnComplete(() => mainMenuGroup.interactable = true);
        currentTween.OnKill(() => currentTween = null);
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
	
	public void QuitGame()
	{
		Application.Quit();
	}
}
