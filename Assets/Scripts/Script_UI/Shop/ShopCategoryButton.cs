using ScriptableObjects.GameEvents;
using UnityEngine;
using UnityEngine.UI;

public class ShopCategoryButton : MonoBehaviour
{
    [SerializeField]
    private Text categoryNameText;

    [SerializeField]
    private StringEvent onShopCategoryClicked;

    private string _categoryName;

    public void Init(string categoryName)
    {
        _categoryName = categoryName;

        updateUI();

        GetComponent<Button>().onClick.AddListener(onClick);
    }

    private void updateUI()
    {
        categoryNameText.text = _categoryName;
        categoryNameText.resizeTextForBestFit = true;
    }

    private void onClick()
    {
        onShopCategoryClicked.Raise(_categoryName);
    }
}
