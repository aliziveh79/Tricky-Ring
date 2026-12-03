using ScriptableObjects.GameEvents;
using System;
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

    private string _itemName;
    private string _itemCost;

    public void Init(string itemName, string itemCost)
    {
        _itemName = itemName;
        _itemCost = itemCost;

        updateUI();

        GetComponent<Button>().onClick.AddListener(onClick);
    }

    private void updateUI()
    {
        itemNameText.text = _itemName;
        itemNameText.resizeTextForBestFit = true;

        itemCostText.text = _itemCost;
    }

    private void onClick()
    {
        onShopItemClicked.Raise(_itemName);
    }
}
