using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    private void Start()
    {
        if (LevelManager.instance == null)
        {
            GameObject lm = new GameObject("LevelManager");
            lm.AddComponent<LevelManager>();
        }
    }

    public void OnPlayGamePressed()
{
    LevelManager.instance.hideSkipButton = false; // Skip button shown
    LevelManager.instance.StartFromBeginning();
}

public void OnTutorialPressed()
{
    LevelManager.instance.hideSkipButton = true;  // no Skip button
    LevelManager.instance.StartFromBeginning();
}
}