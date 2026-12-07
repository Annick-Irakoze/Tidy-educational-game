using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectManager : MonoBehaviour
{
    public void LoadLevel(int levelIndex)
    {
        if (LevelManager.instance != null && levelIndex >= LevelManager.instance.levels.Length)
        {
            Debug.LogWarning($"Level {levelIndex} doesn't exist yet.");
            return;
        }

        if (LevelManager.instance != null)
        {
            LevelManager.instance.isPreviewMode = false;
            LevelManager.instance.currentLevel = levelIndex;
            LevelManager.instance.LoadCurrentScene();
        }
        else
        {
            SceneManager.LoadScene(levelIndex == 0 ? "Tutorial" : "Level" + levelIndex);
        }
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}