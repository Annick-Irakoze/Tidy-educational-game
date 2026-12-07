using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;

    public AudioClip music;
    [Range(0f, 1f)] public float volume = 0.5f;

    // Music plays only in these scenes (names must match exactly)
    public string[] musicScenes = { "MainMenu", "LevelSelect", "PartTransition1", "PartTransition2", "Level8" };

    private AudioSource source;

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();
        source.clip = music;
        source.loop = true;
        source.playOnAwake = false;
        source.volume = volume;

        SceneManager.sceneLoaded += OnSceneLoaded;
        UpdateMusic(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateMusic(scene.name);
    }

    private void UpdateMusic(string sceneName)
    {
        bool shouldPlay = System.Array.IndexOf(musicScenes, sceneName) >= 0;

        if (shouldPlay && !source.isPlaying) source.Play();
        else if (!shouldPlay && source.isPlaying) source.Stop();
    }
}