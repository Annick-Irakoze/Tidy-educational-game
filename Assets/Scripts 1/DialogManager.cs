using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class DialogManager : MonoBehaviour
{
    public static DialogManager instance;

    public GameObject dialogPanel;
    public TMP_Text dialogText;
    public TMP_Text nameText;
    public Button nextButton;

    public float typingSpeed = 0.07f;

    [Header("Audio")]
    public AudioSource dialogMusic;
    public AudioClip keyboardClickSound;
    public AudioSource sfxSource;

    private System.Action onDialogComplete;
    private string fullMessage;
    private bool isTyping = false;

    [System.Serializable]
    public class DialogMessage
    {
        public string name;
        public string msg;
    }

    private DialogMessage[] currentMessages;
    private int currentMessageIndex = 0;

    private void Awake() { instance = this; }

    private void Start()
    {
        if (dialogPanel != null)
            dialogPanel.SetActive(false);

        bool isTutorial = LevelManager.instance != null && LevelManager.instance.IsTutorial() && UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Tutorial";
        bool isPreview = LevelManager.instance != null && LevelManager.instance.isPreviewMode;

        if (isTutorial)
        {
            if (dialogMusic != null) dialogMusic.Play();

            DialogMessage[] tutorialDialog = new DialogMessage[]
            {
                new DialogMessage { name = "Narrator", msg = "It's Saturday morning... and Teta's parents have just left the house." },
                new DialogMessage { name = "Narrator", msg = "But they left in a hurry... and the house is a complete mess!" },
                new DialogMessage { name = "Narrator", msg = "Teta wakes up alone in his bedroom, confused and worried." },
                new DialogMessage { name = "Teta", msg = "Oh no... Mum and Dad are going to be back soon and the house looks like this?!" },
                new DialogMessage { name = "Teta", msg = "I need to tidy up the WHOLE house before they get home!" },
                new DialogMessage { name = "How to Play", msg = "Pick up any item and place it in one of the glowing spots. Keep an eye on the time!" }
            };

            ShowDialogSequence(tutorialDialog, () => {
                if (dialogMusic != null) dialogMusic.Stop();

                ItemHighlight[] highlights = FindObjectsByType<ItemHighlight>(FindObjectsSortMode.None);
                foreach (ItemHighlight h in highlights) h.StartHighlighting();

                TargetSpotGlow[] glows = FindObjectsByType<TargetSpotGlow>(FindObjectsSortMode.None);
                foreach (TargetSpotGlow g in glows) g.StartGlowing();

                UIManager.instance?.StartTimer();
            });
        }
        else if (!isPreview)
        {
            ItemHighlight[] highlights = FindObjectsByType<ItemHighlight>(FindObjectsSortMode.None);
            foreach (ItemHighlight h in highlights) h.StartHighlighting();

            TargetSpotGlow[] glows = FindObjectsByType<TargetSpotGlow>(FindObjectsSortMode.None);
            foreach (TargetSpotGlow g in glows) g.StartGlowing();

            //UIManager.instance?.StartTimer();
        }
    }

    public void ShowEncouragement(string message)
    {
        StopAllCoroutines();
        StartCoroutine(EncouragementRoutine(message));
    }

    private IEnumerator EncouragementRoutine(string message)
    {
        if (nameText != null) nameText.text = "Narrator";
        if (dialogText != null) dialogText.text = message;
        if (dialogPanel != null) dialogPanel.SetActive(true);
        if (nextButton != null) nextButton.gameObject.SetActive(false);

        yield return new WaitForSeconds(2.5f);

        if (dialogPanel != null) dialogPanel.SetActive(false);
        if (nextButton != null) nextButton.gameObject.SetActive(true);
    }

    public void ShowDialogSequence(DialogMessage[] messages, System.Action onComplete)
    {
        currentMessages = messages;
        currentMessageIndex = 0;
        onDialogComplete = onComplete;
        if (dialogPanel != null) dialogPanel.SetActive(true);
        ShowCurrentMessage();
    }

    public void ShowDialog(string speaker, string message, System.Action onComplete = null)
    {
        currentMessages = new DialogMessage[]
        {
            new DialogMessage { name = speaker, msg = message }
        };
        currentMessageIndex = 0;
        onDialogComplete = onComplete;
        if (dialogPanel != null) dialogPanel.SetActive(true);
        ShowCurrentMessage();
    }

    void ShowCurrentMessage()
    {
        if (currentMessages == null || currentMessageIndex >= currentMessages.Length)
            return;

        var message = currentMessages[currentMessageIndex];
        fullMessage = message.msg;

        if (nameText != null) nameText.text = message.name;
        if (dialogText != null) dialogText.text = "";

        StopAllCoroutines();
        StartCoroutine(TypeText(message.msg));
    }

    IEnumerator TypeText(string message)
    {
        isTyping = true;
        dialogText.text = "";

        foreach (char letter in message)
        {
            dialogText.text += letter;

            if (letter != ' ' && sfxSource != null && keyboardClickSound != null)
                sfxSource.PlayOneShot(keyboardClickSound);

            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    public void OnNextButtonPressed()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogText.text = fullMessage;
            isTyping = false;
            return;
        }

        currentMessageIndex++;

        if (currentMessageIndex < currentMessages.Length)
            ShowCurrentMessage();
        else
        {
            if (dialogPanel != null) dialogPanel.SetActive(false);
            onDialogComplete?.Invoke();
        }
    }
}