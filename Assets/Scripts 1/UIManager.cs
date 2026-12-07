using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Header("UI References")]
    public Image timerBarFill;
    public Image progressBarFill;
    public TMP_Text timerText;

    [HideInInspector] public float timerDuration = 60f;

    private float timeRemaining;
    private bool timerRunning = false;
    private int placedItems = 0, totalItems = 0;

    private void Awake() { instance = this; }

    private void Start()
{
    placedItems = 0;
    timeRemaining = timerDuration;

    if (LevelManager.instance != null)
    {
        float levelTime = LevelManager.instance.GetCurrentLevel().timeLimit;
        if (levelTime > 0) timerDuration = levelTime;

        totalItems = LevelManager.instance.GetCurrentItemCount();

        // Room 2+ continues with the leftover time; Room 1 gets full time
        timeRemaining = LevelManager.instance.carriedTime > 0 ? LevelManager.instance.carriedTime : timerDuration;
    }
    else if (GameManager.instance != null)
    {
        totalItems = GameManager.instance.totalItems;
    }

    if (progressBarFill != null)
    {
        progressBarFill.fillAmount = 0f;
        progressBarFill.color = Color.yellow;
    }

    UpdateTimerBar(); // shows the correct time and bar length right away

    bool isTutorial = LevelManager.instance != null && LevelManager.instance.IsTutorial()
        && UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Tutorial";

    if (!isTutorial)
        StartTimer();
}

    private void Update()
    {
    if (!timerRunning) return;

    if (Time.frameCount % 60 == 0)
        Debug.Log($"Ticking on {gameObject.name} (id {GetInstanceID()}) in scene {gameObject.scene.name}", this);

    timeRemaining -= Time.deltaTime;
    if (timeRemaining <= 0)
    {
        timeRemaining = 0;
        timerRunning = false;
        UpdateTimerBar();
        GameManager.instance?.TimerRanOut();
        return;
    }
    UpdateTimerBar();
}

    public void StartTimer()
    {
    Debug.Log("StartTimer called", this);
    timerRunning = true;
    }

        public void StopTimer()
    {
        Debug.Log($"StopTimer called on {gameObject.name} (id {GetInstanceID()})", this);
        timerRunning = false;
    }

    public float TimeRemaining => timeRemaining;

    public void OnItemPlaced()
    {
        placedItems++;

        if (progressBarFill != null && totalItems > 0)
        {
            float fill = (float)placedItems / totalItems;
            progressBarFill.fillAmount = fill;

            if (fill < 0.4f) progressBarFill.color = Color.yellow;
            else if (fill < 0.8f) progressBarFill.color = new Color(0.5f, 1f, 0f);
            else progressBarFill.color = Color.green;
        }
    }

    private void UpdateTimerBar()
    {
        if (timerBarFill != null && timerDuration > 0)
        {
            float fill = timeRemaining / timerDuration;
            timerBarFill.fillAmount = fill;

            if (fill > 0.33f) timerBarFill.color = Color.yellow;
            else timerBarFill.color = Color.red;
        }

        UpdateTimerText();
    }

    private void UpdateTimerText()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.CeilToInt(timeRemaining % 60f);
            if (seconds == 60) { minutes++; seconds = 0; }
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }
}