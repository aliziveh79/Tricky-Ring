using DataStructure;
using UnityEngine;

namespace ShopManager
{
    public class ShopManager : MonoBehaviour
    {
        public static ShopManager Instance { get; private set; }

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

        public void PurchaseItem(ShopItem item)
        {
            int price = item.Price;
            if (WalletManager.WalletManager.Instance.Spend(price))
            {
                handlePurchaseSuccess(item);
            }
            else
            {
                handlePurchaseFailure(item);
            }
        }

        public void SellItem(ShopItem item)
        {
            //TODO: Logic to handle item selling
        }

        private void handlePurchaseSuccess(ShopItem item)
        {
            //TODO: Add To Inventory
        }

        private void handlePurchaseFailure(ShopItem item)
        {
            //TODO: Show popup message
        }
    }
}
