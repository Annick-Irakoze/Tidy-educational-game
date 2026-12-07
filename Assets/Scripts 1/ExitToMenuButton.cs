using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Button))]
public class ExitToMenuButton : MonoBehaviour
{
    public string sceneToLoad = "MainMenu";

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => SceneManager.LoadScene(sceneToLoad));
    }
}