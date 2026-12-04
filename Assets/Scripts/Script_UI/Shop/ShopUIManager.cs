using Data;
using ScriptableObjects.GameEvents;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{

    public class ShopUIManager : MonoBehaviour
    {
        [SerializeField]
        private GameObject prefabItemButton;
        [SerializeField]
        private GameObject prefabCategoryButton;
        [SerializeField]
        private Transform categoryPanelContent;
        [SerializeField]
        private Transform shopContent;
        [SerializeField]
        private Text walletBalanceText;

        [SerializeField]
        private NullEvent onShopDataLoaded;
        [SerializeField]
        private IntEvent onWalletBalanceChanged;

        private HashSet<string> _categories = new();

        private void OnEnable()
        {
            onShopDataLoaded.OnEventRaised += onShopDataLoad;
            onWalletBalanceChanged.OnEventRaised += onWalletBalanceChange;
        }

        private void OnDisable()
        {
            onShopDataLoaded.OnEventRaised -= onShopDataLoad;
            onWalletBalanceChanged.OnEventRaised -= onWalletBalanceChange;
        }

        private void Start()
        {
            walletBalanceText.text = "Coins: " + WalletManager.WalletManager.Instance.Balance.ToString();
        }

        private void onShopDataLoad()
        {
            // TODO: This method has the potential to generate significant garbage.
            // Since it is only executed once, we can tolerate this for now.
            // However, it should be optimized in the future.

            var data = ShopDataManager.Instance.CurrentShopData;

            _categories.Clear();
            for (int i = 0; i < data.Items.Length; i++)
            {
                var itemData = data.Items[i];

                GameObject itemButtonObj = Instantiate(prefabItemButton, shopContent);
                ShopItemButton itemButton = itemButtonObj.GetComponent<ShopItemButton>();
                itemButton.Init(itemData);

                _categories.Add(itemData.Category);
            }

            bool firstCategory = true;
            foreach (string categoryName in _categories)
            {
                GameObject categoryButtonObj = Instantiate(prefabCategoryButton, categoryPanelContent);
                ShopCategoryButton categoryButton = categoryButtonObj.GetComponent<ShopCategoryButton>();
                categoryButton.Init(categoryName);
                if (firstCategory)
                {
                    // TODO: This is a temporary solution...
                    categoryButton.OnClick();
                    firstCategory = false;
                }
            }
        }

        private void onWalletBalanceChange(int newBalance)
        {
            walletBalanceText.text = "Coins: " + newBalance.ToString();
        }
    }
}