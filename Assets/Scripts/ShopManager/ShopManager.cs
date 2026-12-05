using Data;
using DataStructure;
using Inventory;
using ScriptableObjects.GameEvents;
using UnityEngine;

namespace ShopManager
{
    public class ShopManager : MonoBehaviour
    {
        public static ShopManager Instance { get; private set; }

        [SerializeField]
        private StringEvent onShopItemClicked;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
            }
            else
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
        }

        private void OnEnable()
        {
            onShopItemClicked.OnEventRaised += onShopItemButtonClicked;
        }

        private void onShopItemButtonClicked(string itemId)
        {
            ShopItem item = ShopDataManager.Instance.GetShopItemById(itemId);
            if (item != null)
            {
                tryPurchaseItem(item);
            }
            else
            {
                Debug.LogError($"Shop item with ID {itemId} not found.");
            }
        }

        private void tryPurchaseItem(ShopItem item)
        {
            int price = item.Price;

            // TODO: DO NOT USE STRING
            if ((item.Category == "PlayerTheme" || item.Category == "GameTheme")
                && InventoryManager.Instance.OwnsTheme(item.ItemId))
            {
                InventoryManager.Instance.EquipTheme(item.Category, item.ItemId);
                return;
            }

            if (WalletManager.WalletManager.Instance.Spend(price))
            {
                handlePurchaseSuccess(item);
            }
            else
            {
                handlePurchaseFailure(item);
            }
        }

        private void handlePurchaseSuccess(ShopItem item)
        {
            switch (item.Category)
            {
                case "PlayerTheme":
                case "GameTheme":
                    InventoryManager.Instance.TryAddTheme(item.ItemId);
                    break;
                case "PowerUp":
                    InventoryManager.Instance.AddPowerUp(item.ItemId);
                    break;
            }
            //TODO: publish an event to notify that a new item has been purchased
        }

        private void handlePurchaseFailure(ShopItem item)
        {
            //TODO: Show popup message or publish an event to notify that the purchase failed due to insufficient funds
        }

        public void SellItem(ShopItem item)
        {
            //TODO: Logic to handle item selling
        }

    }
}
