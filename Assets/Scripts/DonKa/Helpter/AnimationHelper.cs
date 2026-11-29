using UnityEngine;
using TMPro; // Thêm thư viện này để điều khiển được chữ TextMeshPro

public class AnimationHelper : MonoBehaviour
{
    [SerializeField] private SpriteRenderer targetSprite;
    [SerializeField] private TMP_Text targetText;

    private void OnEnable()
    {
        HideText();
    }

    public void ShowSprite()
    {
        if (targetSprite != null) targetSprite.enabled = true;
    }

    public void HideSprite()
    {
        if (targetSprite != null) targetSprite.enabled = false;
    }

    public void ShowText()
    {
        if (targetText != null)
        {
            targetText.alpha = 1f; // Hiện rõ cả chữ lẫn <sprite>
        }
    }

    public void HideText()
    {
        if (targetText != null)
        {
            targetText.alpha = 0f; 
        }
    }

    public void DisableObject()
    {
        gameObject.SetActive(false);
    }

    public void DestroyObject()
    {
        Destroy(gameObject);
    }
}
