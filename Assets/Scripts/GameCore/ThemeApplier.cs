using UnityEngine;

public class ThemeApplier : MonoBehaviour
{
    [SerializeField]
    private string categoryName;

    [SerializeField]
    private SpriteRenderer targetSpriteRenderer;

    private void Start()
    {
        string equippedTheme = Inventory.InventoryManager.Instance.GetEquippedThemeId(categoryName);

        string spriteToLoad = equippedTheme == null ? "default" : equippedTheme;
        Sprite theme = Resources.Load<Sprite>($"Themes/{categoryName}_{spriteToLoad}");

        targetSpriteRenderer.sprite = theme;
        targetSpriteRenderer.color = Color.white;
    }
}
