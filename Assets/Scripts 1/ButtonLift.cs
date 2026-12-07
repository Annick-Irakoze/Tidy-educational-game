using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonLift : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float liftAmount = 6f;  // how many pixels it rises
    public float speed = 12f;      // how fast it moves

    private RectTransform rect;
    private Vector2 basePos;
    private Vector2 targetPos;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        basePos = rect.anchoredPosition;
        targetPos = basePos;
    }

    private void OnDisable()
    {
        rect.anchoredPosition = basePos;
        targetPos = basePos;
    }

    public void OnPointerEnter(PointerEventData e) { targetPos = basePos + Vector2.up * liftAmount; }
    public void OnPointerExit(PointerEventData e)  { targetPos = basePos; }

    private void Update()
    {
        rect.anchoredPosition = Vector2.Lerp(rect.anchoredPosition, targetPos, speed * Time.unscaledDeltaTime);
    }
}