using UnityEngine;

public class DanceText : MonoBehaviour
{
    public float tiltAngle = 8f;    // how far it tilts left/right (degrees)
    public float swayAmount = 10f;  // how far it slides left/right (pixels)
    public float speed = 3f;        // how fast it dances

    private RectTransform rect;
    private Vector2 basePos;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        basePos = rect.anchoredPosition;
    }

    private void Update()
    {
        float wave = Mathf.Sin(Time.unscaledTime * speed);

        rect.localRotation = Quaternion.Euler(0f, 0f, wave * tiltAngle);
        rect.anchoredPosition = basePos + Vector2.right * wave * swayAmount;
    }
}