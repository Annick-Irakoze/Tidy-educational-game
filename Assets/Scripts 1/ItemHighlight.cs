using UnityEngine;

public class ItemHighlight : MonoBehaviour
{
    public float shakeSpeed = 8f;
    public float shakeAmount = 0.05f;

    private bool isHighlighting = false;
    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        if (!isHighlighting) return;

        float offsetX = Mathf.Sin(Time.time * shakeSpeed) * shakeAmount;
        transform.position = startPosition + new Vector3(offsetX, 0f, 0f);
    }

    public void StartHighlighting()
    {
        isHighlighting = true;
    }

    public void StopHighlighting()
    {
        isHighlighting = false;
        transform.position = startPosition;
    }
}