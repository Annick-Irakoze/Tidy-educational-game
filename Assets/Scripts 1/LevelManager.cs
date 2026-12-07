using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    [Header("Current State")]
    public int currentLevel = 0;
    public int currentRoom = 0;
    public bool isPreviewMode = false;
    public int previewPart = 1;
    [HideInInspector] public bool hideSkipButton = false;

    [HideInInspector] public float carriedTime = -1f; // time left when moving between rooms

    [System.Serializable]
    public class LevelData
    {
        public string[] scenes;
        public int[] itemCounts;
        public float timeLimit;
        public int part;
        public string levelName;
    }

    [Header("Levels")]
    public LevelData[] levels;

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
        DetectCurrentLevel();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        DetectCurrentLevel();
    }

    private void DetectCurrentLevel()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i].scenes != null && levels[i].scenes.Length > 0 && levels[i].scenes[0] == sceneName)
            {
                currentLevel = i;
                currentRoom = 0;
                carriedTime = -1f;
                return;
            }
        }
    }

    public LevelData GetCurrentLevel() { return levels[currentLevel]; }
    public bool IsTutorial() { return currentLevel == 0; }

    public int GetCurrentItemCount()
    {
        LevelData level = GetCurrentLevel();
        return currentRoom < level.itemCounts.Length ? level.itemCounts[currentRoom] : level.itemCounts[0];
    }

    public bool IsLastRoom()
    {
        return currentRoom >= GetCurrentLevel().scenes.Length - 1;
    }

    public void StartFromBeginning()
    {
        isPreviewMode = false;
        currentLevel = 0;
        SceneManager.LoadScene("Tutorial");
    }

    // Always starts a level from its first room with full time
    public void LoadCurrentScene()
    {
        currentRoom = 0;
        carriedTime = -1f;
        SceneManager.LoadScene(GetCurrentLevel().scenes[0]);
    }

    // Moves to the next room of the same level, keeping the time left
    public void AdvanceRoom(float timeLeft)
    {
        currentRoom++;
        carriedTime = timeLeft;
        SceneManager.LoadScene(GetCurrentLevel().scenes[currentRoom]);
    }

    public void RestartCurrentLevel() { LoadCurrentScene(); }

    public void GoToNextLevel()
    {
        currentLevel++;
        LoadCurrentScene();
    }

    public void CompleteCurrentLevel()
    {
        PlayerPrefs.SetInt("LevelUnlocked", Mathf.Max(PlayerPrefs.GetInt("LevelUnlocked", 1), currentLevel + 1));
        PlayerPrefs.Save();

        GameManager.instance?.ShowVictoryScreen();
    }

    public void GoToNextLevelOrPart()
    {
        int next = currentLevel + 1;

        if (next >= levels.Length)
        {
            SceneManager.LoadScene("MainMenu"); 
            return;
        }

        bool newPart = levels[next].part > levels[currentLevel].part;
        currentLevel = next;
        currentRoom = 0;
        carriedTime = -1f;

        if (newPart)
            SceneManager.LoadScene($"PartTransition{levels[next].part - 1}");
        else
            LoadCurrentScene();
    }
}