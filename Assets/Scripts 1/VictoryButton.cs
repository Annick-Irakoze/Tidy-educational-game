using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class VictoryButton : MonoBehaviour
{
    public enum Action { Next, PlayAgain }
    public Action action;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            if (GameManager.instance == null) return;
            if (action == Action.Next) GameManager.instance.OnNextLevelPressed();
            else GameManager.instance.OnPlayAgainPressed();
        });
    }
}