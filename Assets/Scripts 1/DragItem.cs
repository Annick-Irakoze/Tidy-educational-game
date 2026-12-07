using UnityEngine;
using UnityEngine.EventSystems;

public class DragItem : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public Transform correctSpot;
    public float snapDistance = 1f;
    public bool placedCorrectly = false;

    private Vector3 offset;
    private Camera mainCamera;
    private Vector3 startPosition;

    private void Start()
    {
        mainCamera = Camera.main;
        startPosition = transform.position;
        placedCorrectly = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (placedCorrectly) return;
        Debug.Log($"{name}: spot={(correctSpot ? correctSpot.name : "NULL")} " +
          $"dist={Vector2.Distance(transform.position, correctSpot ? correctSpot.position : Vector3.zero):F2} " +
          $"snap={snapDistance} highlight={(GetComponent<ItemHighlight>() != null)}");

        // Stop shaking when player picks up item
        ItemHighlight highlight = GetComponent<ItemHighlight>();
        if (highlight != null) highlight.StopHighlighting();

        Debug.Log("Pointer down on " + gameObject.name);
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(eventData.position);
        worldPos.z = 0f;
        offset = transform.position - worldPos;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (placedCorrectly) return;
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(eventData.position);
        worldPos.z = 0f;
        transform.position = worldPos + offset;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (placedCorrectly) return;

        Debug.Log($"{name}: spot={(correctSpot ? correctSpot.name : "NULL")} " +
              $"dist={Vector2.Distance(transform.position, correctSpot ? correctSpot.position : Vector3.zero):F2} " +
              $"snap={snapDistance} highlight={(GetComponent<ItemHighlight>() != null)}");

        if (correctSpot == null)
        {
            Debug.LogWarning("No correctSpot assigned on: " + gameObject.name);
            transform.position = startPosition;
            return;
        }

        float distance = Vector2.Distance(transform.position, correctSpot.position);

        if (distance <= snapDistance)
        {
            transform.position = correctSpot.position;
            placedCorrectly = true;

            // Stop glow on target spot
            TargetSpotGlow glow = correctSpot.GetComponent<TargetSpotGlow>();
            if (glow != null) glow.StopGlowing();

            GameManager.instance.ItemPlacedCorrectly();
        }
        else
        {
            transform.position = startPosition;

            // Resume shaking if placed incorrectly
            ItemHighlight highlight = GetComponent<ItemHighlight>();
            if (highlight != null) highlight.StartHighlighting();

            GameManager.instance.ItemPlacedWrong();
        }
    }
}