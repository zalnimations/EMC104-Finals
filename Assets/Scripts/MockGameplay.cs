using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MockGameplay : MonoBehaviour
{
    // FTUE
    private int tutorialPage = 0;
    public GameObject objectiveTutorial;
    public GameObject movementTutorial;
    public GameObject healthTutorial;
    public GameObject quickThoughtTutorial;

    // Rect Transforms
    public RectTransform pauseMenu;
    public RectTransform settingsMenu;
    public RectTransform deathScreen;
    public RectTransform startPoint;
    public RectTransform endPoint;

    // Canvas Groups
    public CanvasGroup gameplayGroup;
    public CanvasGroup tutorialGroup;
    public CanvasGroup overlay;
    public CanvasGroup pauseGroup;
    public CanvasGroup settingsGroup;
    public CanvasGroup deathScreenGroup;

    // Restart Button
    public GameObject restartButton;
    public GameObject deathRestartButton;

    // Meters
    public Sprite[] healthSprites;
    public Sprite[] quickThoughtSprites;
    public Image healthContainer;
    public Image quickThoughtContainer;

    // Sequence
    private Sequence currentTween;
    private float duration = 0.4f;
    private bool isViewingTutorial = false;
    private bool isPaused = false;
    private bool isDead = false;

    private void Awake()
    {
        // Gameplay
        gameplayGroup.alpha = 0f;
        gameplayGroup.interactable = false;
        // Tutorial
        tutorialGroup.alpha = 0f;
        tutorialGroup.interactable = false;
        tutorialGroup.blocksRaycasts = false;
        // Overlay
        overlay.alpha = 0f;
        overlay.blocksRaycasts = false;
        // Pause menu
        pauseMenu.position = startPoint.position;
        pauseGroup.alpha = 0f;
        pauseGroup.interactable = false;
        pauseGroup.blocksRaycasts = false;
        restartButton.SetActive(!GameManager.guantlet);
        // Settings Menu
        settingsMenu.position = startPoint.position;
        settingsGroup.alpha = 0f;
        settingsGroup.interactable = false;
        settingsGroup.blocksRaycasts = false;
        // Death Screen
        deathScreen.position = startPoint.position;
        deathScreenGroup.alpha = 0f;
        deathScreenGroup.interactable = false;
        deathScreenGroup.blocksRaycasts = false;
        deathRestartButton.SetActive(!GameManager.guantlet);

        Time.timeScale = 1f;

        // Begin sequence
        currentTween = DOTween.Sequence();
        currentTween.Append(gameplayGroup.DOFade(1f, 1f));
        if (!GameManager.seenTutorial)
        {
            isViewingTutorial = true;
            tutorialGroup.blocksRaycasts = true; 

            currentTween.Append(tutorialGroup.DOFade(1f, 1f));
            currentTween.OnComplete(() => tutorialGroup.interactable = true);
            currentTween.OnKill(() => currentTween = null);

            return;
        }
        currentTween.OnComplete(() => gameplayGroup.interactable = true);
        currentTween.OnKill(() => currentTween = null);
    }
	
	private void Start()
	{
		healthContainer.sprite = healthSprites[GameManager.health];
		quickThoughtContainer.sprite = quickThoughtSprites[GameManager.quickThought];
	}

    private void Update()
    {
        if (!isViewingTutorial)
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (isPaused)
                {
                    ClosePauseMenu();
                }
                else
                {
                    OpenPauseMenu();
                }
            }
        }
    }

    public void OpenPauseMenu()
    {
        isPaused = true;

        // Ends currently active tween
        currentTween?.Kill();

        // Set necessary values
        gameplayGroup.interactable = false;
        overlay.blocksRaycasts = true;
        pauseGroup.interactable = false;
        pauseGroup.blocksRaycasts = true;
        Time.timeScale = 0f;

        // DOTween Sequence
        currentTween = DOTween.Sequence().SetUpdate(true);
        currentTween.Append(overlay.DOFade(1f, 0.25f));
        currentTween.Append(pauseMenu.DOMove(endPoint.position, duration));
        currentTween.Join(pauseGroup.DOFade(1f, duration));
        currentTween.OnComplete(() => pauseGroup.interactable = true);
        currentTween.OnKill(() => currentTween = null);
    }

    public void ClosePauseMenu()
    {
        isPaused = false;

        // Ends currently active tween
        currentTween?.Kill();

        // Set necessary values
        gameplayGroup.interactable = false;
        overlay.blocksRaycasts = false;
        pauseGroup.interactable = false;
        pauseGroup.blocksRaycasts = false;
        Time.timeScale = 1f;

        // DOTween Sequence
        currentTween = DOTween.Sequence().SetUpdate(true);
        currentTween.Append(pauseMenu.DOMove(startPoint.position, duration));
        currentTween.Join(pauseGroup.DOFade(0f, duration));
        currentTween.Append(overlay.DOFade(0f, 0.25f));
        currentTween.OnComplete(() => gameplayGroup.interactable = true);
        currentTween.OnKill(() => currentTween = null);
    }

    public void RestartLevel()
    {
        // Ends currently active tween
        currentTween?.Kill();

        // DOTween Sequence
        currentTween = DOTween.Sequence().SetUpdate(true);
        if (isPaused) currentTween.Append(pauseGroup.DOFade(0f, 1f));
        if (isDead) currentTween.Append(deathScreenGroup.DOFade(0f, 1f));
        currentTween.Append(gameplayGroup.DOFade(0f, 1f));
        currentTween.OnKill(() =>
        {
            currentTween = null;
            GameManager.health = 5;
            GameManager.quickThought = 0;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        });
    }

    public void OpenSettings()
    {
        // Ends currently active tween
        currentTween?.Kill();

        // Set necessary values
        pauseGroup.interactable = false;
        settingsGroup.interactable = false;
        settingsGroup.blocksRaycasts = true;

        // DOTween Sequence
        currentTween = DOTween.Sequence().SetUpdate(true);
        currentTween.Append(settingsMenu.DOMove(endPoint.position, duration));
        currentTween.Join(settingsGroup.DOFade(1f, duration));
        currentTween.OnComplete(() => settingsGroup.interactable = true);
        currentTween.OnKill(() => currentTween = null);
    }

    public void CloseSettings()
    {
        // Ends currently active tween
        currentTween?.Kill();

        // Set necessary values
        pauseGroup.interactable = false;
        settingsGroup.interactable = false;
        settingsGroup.blocksRaycasts = false;

        // DOTween Sequence
        currentTween = DOTween.Sequence().SetUpdate(true);
        currentTween.Append(settingsMenu.DOMove(startPoint.position, duration));
        currentTween.Join(settingsGroup.DOFade(0f, duration));
        currentTween.OnComplete(() => pauseGroup.interactable = true);
        currentTween.OnKill(() => currentTween = null);
    }

    public void BackToMain()
    {
        // Ends currently active tween
        currentTween?.Kill();

        // DOTween Sequence
        currentTween = DOTween.Sequence().SetUpdate(true);
        if (isPaused) currentTween.Append(pauseGroup.DOFade(0f, 1f));
        if (isDead) currentTween.Append(deathScreenGroup.DOFade(0f, 1f));
        currentTween.Append(gameplayGroup.DOFade(0f, 1f));
        currentTween.OnKill(() =>
        {
            currentTween = null;
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        });
    }

    public void TakeDamage()
    {
        if (GameManager.health > 0)
        {
            GameManager.health--;

            healthContainer.sprite = healthSprites[GameManager.health];

            if (GameManager.health == 0)
            {
                // Ends currently active tween
                currentTween?.Kill();

                // Set necessary values
                isDead = true;
                gameplayGroup.interactable = false;
                overlay.blocksRaycasts = true;
                deathScreenGroup.blocksRaycasts = true;

                // DOTween Sequence
                currentTween = DOTween.Sequence();
                currentTween.Append(overlay.DOFade(1f, 0.25f));
                currentTween.Append(deathScreen.DOMove(endPoint.position, duration));
                currentTween.Join(deathScreenGroup.DOFade(1f, duration));
                currentTween.OnComplete(() => deathScreenGroup.interactable = true);
                currentTween.OnKill(() => currentTween = null);
            }
        }
    }

    public void GainQuickThought()
    {
        if (GameManager.quickThought < 4)
        {
            GameManager.quickThought++;

            quickThoughtContainer.sprite = quickThoughtSprites[GameManager.quickThought];
        }
    }

    public void UseQuickThought()
    {
        if (GameManager.quickThought == 4)
        {
            GameManager.quickThought = 0;

            quickThoughtContainer.sprite = quickThoughtSprites[0];
        }
    }

    public void NextTutorialPage()
    {
        switch (tutorialPage)
        {
            case 0:
                tutorialPage++;
                objectiveTutorial.SetActive(false);
                movementTutorial.SetActive(true);
                break;
            case 1:
                tutorialPage++;
                movementTutorial.SetActive(false);
                healthTutorial.SetActive(true);
                break;
            case 2:
                tutorialPage++;
                healthTutorial.SetActive(false);
                quickThoughtTutorial.SetActive(true);
                break;
            default:
                // Ends currently active tween
                currentTween?.Kill();

                // Sets necessary values
                tutorialGroup.interactable = false;
                tutorialGroup.blocksRaycasts = false;
                isViewingTutorial = false;
                GameManager.seenTutorial = true;

                // DOTween Sequence
                currentTween = DOTween.Sequence();
                currentTween.Append(tutorialGroup.DOFade(0f, 1f));
                currentTween.OnComplete(() => gameplayGroup.interactable = true);
                currentTween.OnKill(() => currentTween = null);
                break;
        }
    }

    public void KillGod()
    {
        // Ends currently active tween
        currentTween?.Kill();

        // Sets necessary values
        gameplayGroup.interactable = false;
        gameplayGroup.blocksRaycasts = false;

        // DOTween Sequence
        currentTween = DOTween.Sequence();
        currentTween.Append(gameplayGroup.DOFade(0f, 1f));
        currentTween.OnKill(() =>
        {
            currentTween = null;
            if (GameManager.guantlet && GameManager.unlockedLevels < 5)
            {
                GameManager.unlockedLevels++;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            else
            {
                SceneManager.LoadScene("MainMenu");
            }
        });
    }
}
