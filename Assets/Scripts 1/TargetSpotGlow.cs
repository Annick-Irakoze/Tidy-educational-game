using UnityEngine;

public class TargetSpotGlow : MonoBehaviour
{
    public SpriteRenderer glowSprite;
    public float steadyAlpha = 0.35f;

    private bool isGlowing = false;

    private void Awake()
{
    if (glowSprite != null)
    {
        Color c = glowSprite.color;
        c.a = 0f; // hidden during dialog
        glowSprite.color = c;
    }
}

    public void StartGlowing()
    {
        isGlowing = true;
        if (glowSprite != null)
        {
            Color c = glowSprite.color;
            c.a = steadyAlpha;
            glowSprite.color = c;
        }
    }

    public void StopGlowing()
    {
        isGlowing = false;
        if (glowSprite != null)
            glowSprite.gameObject.SetActive(false);
    }
}