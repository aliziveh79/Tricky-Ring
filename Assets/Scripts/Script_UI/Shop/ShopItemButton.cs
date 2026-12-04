using DataStructure;
using ScriptableObjects.GameEvents;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemButton : MonoBehaviour
{
    [SerializeField]
    private Text itemNameText;

    [SerializeField]
    private Text itemCostText;

    [SerializeField]
    private StringEvent onShopItemClicked;

    private ShopItem _data;

    public void Init(ShopItem data)
    {
        _data = data;

        updateUI();

        GetComponent<Button>().onClick.AddListener(onClick);
    }

    private void updateUI()
    {
        itemNameText.text = _data.ItemId;
        itemCostText.text = _data.Price.ToString("N0");
    }

    private void onClick()
    {
        onShopItemClicked.Raise(_data.ItemId);
    }
}
