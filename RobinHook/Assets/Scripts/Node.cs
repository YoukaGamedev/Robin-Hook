using UnityEngine;

public class Node : MonoBehaviour
{
    public Sprite activeSprite;
    public Sprite unactiveSprite;
    public GameObject readyIndicator;

    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Activated()
    {
        spriteRenderer.sprite = activeSprite;
        readyIndicator.SetActive(false);
    }

    public void Deactivatd()
    {
        spriteRenderer.sprite = unactiveSprite;
        readyIndicator.SetActive(false);
    }

    public void Ready()
    {
        readyIndicator.SetActive(true);
        spriteRenderer.sprite = unactiveSprite;
    }
}
