using UnityEngine;

public class BounceText : MonoBehaviour
{
    public float amount = 0.1f;  // how much it grows (0.1 = 10% bigger)
    public float speed = 3f;     // how fast it pulses

    private Vector3 baseScale;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void Update()
    {
        float pulse = 1f + Mathf.Sin(Time.unscaledTime * speed) * amount;
        transform.localScale = baseScale * pulse;
    }
}