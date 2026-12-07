using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Items")]
    public int totalItems = 4;
    private int placedItems = 0;

    [Header("Audio")]
    public AudioClip correctSound, wrongSound, winSound;
    public AudioSource sfxSource;

    [Header("UI")]
    public GameObject victoryPanel, partTransitionPanel;
    public TMP_Text partTransitionText;

    [Header("Tutorial Buttons")]
    public GameObject restartButton, skipButton;
    public TMP_Text nextButtonText;

    [Header("Effects")]
    public GameObject confettiEffect;

    private string[] encouragements = new string[]
    {
        "Great job! That's one! Keep going!",
        "Wow, you're doing amazing! Halfway there!",
        "Almost done! Just one more!",
        "You did it! The room is tidy! Amazing work!"
    };

    private void Awake()
    {
        instance = this;
        if (LevelManager.instance != null)
            totalItems = LevelManager.instance.GetCurrentItemCount();
            if (victoryPanel == null)
        {
            var tags = FindObjectsByType<VictoryPanelTag>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (tags.Length > 0) victoryPanel = tags[0].gameObject;
        }
    }

    public void ItemPlacedCorrectly()
{
    placedItems++;
    if (sfxSource != null && correctSound != null) sfxSource.PlayOneShot(correctSound);
    if (UIManager.instance != null) UIManager.instance.OnItemPlaced();

    if (LevelManager.instance != null && LevelManager.instance.IsTutorial())
    {
        if (placedItems >= totalItems) ShowTutorialComplete();
        else
        {
            if (skipButton != null) skipButton.SetActive(false);
            string msg = encouragements[placedItems - 1];
            if (DialogManager.instance != null) DialogManager.instance.ShowEncouragement(msg);
        }
    }
    else
{
    if (placedItems >= totalItems)
    {
        if (UIManager.instance != null) UIManager.instance.StopTimer();

        if (LevelManager.instance != null && !LevelManager.instance.IsLastRoom())
        {
            float timeLeft = UIManager.instance != null ? UIManager.instance.TimeRemaining : 0f;
            StartCoroutine(GoToNextRoomAfterDelay(timeLeft));
        }
        else
        {
            LevelManager.instance?.CompleteCurrentLevel();
        }
    }
}
}
    private void Start()
{
    if (skipButton != null && LevelManager.instance != null && LevelManager.instance.hideSkipButton)
        skipButton.SetActive(false);
}
    public void ItemPlacedWrong()
    {
        if (sfxSource != null && wrongSound != null) sfxSource.PlayOneShot(wrongSound);
    }

    public void TimerRanOut()
    {
        if (UIManager.instance != null) UIManager.instance.StopTimer();
        if (skipButton != null) skipButton.SetActive(false);
        if (restartButton != null) restartButton.SetActive(true);
        if (nextButtonText != null) nextButtonText.text = "Go to Level 1";
        if (DialogManager.instance != null)
{
    DialogManager.instance.ShowDialog("Narrator", "Time's Up! The room is still a mess!");
    if (DialogManager.instance.nextButton != null)
        DialogManager.instance.nextButton.gameObject.SetActive(false);
}
        
    }

    public void ShowVictoryScreen()
{
    if (UIManager.instance != null) UIManager.instance.StopTimer();
    if (sfxSource != null && winSound != null) sfxSource.PlayOneShot(winSound);
    if (victoryPanel != null) victoryPanel.SetActive(true);
    if (confettiEffect != null)
    {
        confettiEffect.SetActive(true);
        StartCoroutine(StopConfettiAfterDelay(3f));
    }
}

    private IEnumerator StopConfettiAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (confettiEffect != null) confettiEffect.SetActive(false);
    }
    private IEnumerator GoToNextRoomAfterDelay(float timeLeft)
{
    yield return new WaitForSeconds(0.5f); // lets the "correct" sound play
    LevelManager.instance.AdvanceRoom(timeLeft);
}

    public void ShowPartTransition(int nextPart)
    {
        if (partTransitionPanel != null)
        {
            partTransitionPanel.SetActive(true);
            if (partTransitionText != null) partTransitionText.text = $"Part {nextPart} Unlocked!";
        }
    }

    public void OnPartTransitionContinue()
    {
        if (partTransitionPanel != null) partTransitionPanel.SetActive(false);
        LevelManager.instance?.GoToNextLevel();
    }

    private void ShowTutorialComplete()
    {
        if (UIManager.instance != null) UIManager.instance.StopTimer();
        if (skipButton != null) skipButton.SetActive(false);
        if (restartButton != null) restartButton.SetActive(true);
        if (nextButtonText != null) nextButtonText.text = "Sure!";
        if (DialogManager.instance != null)
            DialogManager.instance.ShowDialog("Narrator",
                "Amazing job! You tidied the room perfectly! Ready to do it for real?",
                () => {
                    if (LevelManager.instance != null)
                    {
                        LevelManager.instance.currentLevel = 1;
                        LevelManager.instance.LoadCurrentScene();
                    }
                    else SceneManager.LoadScene("Level1");
                });
    }

    public void OnRestartTutorial() { LevelManager.instance?.RestartCurrentLevel(); }

    public void OnSkipTutorial()
    {
        if (LevelManager.instance != null)
        {
            LevelManager.instance.currentLevel = 1;
            LevelManager.instance.LoadCurrentScene();
        }
    }
    public void OnNextLevelPressed()
{
    LevelManager.instance?.GoToNextLevelOrPart();
}

public void OnPlayAgainPressed()
{
    LevelManager.instance?.RestartCurrentLevel();
}
}