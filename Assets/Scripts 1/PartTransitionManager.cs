using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class PartTransitionManager : MonoBehaviour
{
    [Header("Narration")]
    public TMP_Text narrationText;
    [TextArea(2, 4)] public string[] lines;
    public float typingSpeed = 0.05f;

    [Header("Audio (optional)")]
    public AudioSource sfxSource;
    public AudioClip typeSound;

    private int index = 0;
    private bool isTyping = false;
    private Coroutine typingRoutine;

    private void Start()
    {
        if (lines.Length > 0) ShowLine();
    }

    private void ShowLine()
    {
        if (typingRoutine != null) StopCoroutine(typingRoutine);
        typingRoutine = StartCoroutine(TypeLine(lines[index]));
    }

    private IEnumerator TypeLine(string line)
    {
        isTyping = true;
        narrationText.text = "";

        foreach (char c in line)
        {
            narrationText.text += c;
            if (c != ' ' && sfxSource != null && typeSound != null)
                sfxSource.PlayOneShot(typeSound);
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    public void Continue()
    {
        // Still typing? Show the whole line instantly.
        if (isTyping)
        {
            StopCoroutine(typingRoutine);
            narrationText.text = lines[index];
            isTyping = false;
            return;
        }

        index++;
        if (index < lines.Length)
            ShowLine();
        else
            LevelManager.instance?.LoadCurrentScene(); // last line done → start the level
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}