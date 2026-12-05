using Data;
using DG.Tweening;
using Inventory;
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
        private RectTransform popUpRect;

        [SerializeField]
        private NullEvent onShopDataLoaded;
        [SerializeField]
        private IntEvent onWalletBalanceChanged;
        [SerializeField]
        private NullEvent onNotEnoughMoney;

        private HashSet<string> _categories = new();

        private float popUpHiddenY = 200;
        private float popUpVisibleY = -50f;
        private float popUpSlideDuration = 0.4f;
        private float popUpStayDuration = 1f;
        private Tween popUpTween;

        private void Awake()
        {
            // TODO: Implement a centralized manager to handle pop-ups, toast, etc.
            popUpRect.anchoredPosition = new Vector2(popUpRect.anchoredPosition.x, popUpHiddenY);
        }

        private void OnEnable()
        {
            onShopDataLoaded.OnEventRaised += onShopDataLoad;
            onWalletBalanceChanged.OnEventRaised += onWalletBalanceChange;
            onNotEnoughMoney.OnEventRaised += showNotEnoughMoneyPopUp;
        }

        private void OnDisable()
        {
            onShopDataLoaded.OnEventRaised -= onShopDataLoad;
            onWalletBalanceChanged.OnEventRaised -= onWalletBalanceChange;
            onNotEnoughMoney.OnEventRaised -= showNotEnoughMoneyPopUp;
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
                ShopItemButton.State itemState = ShopItemButton.State.NotOwned;

                // TODO: This logic is not scalable. The better way is using a boolean property in the ShopItem class to indicate that item is stackable or not.
                if (itemData.Category == "PowerUp")
                {
                    int itemCount = InventoryManager.Instance.GetPowerUpCount(itemData.ItemId);
                    itemButton.Init(itemData, ShopItemButton.State.Owned, itemCount);
                }
                else
                {
                    bool ownsTheme = InventoryManager.Instance.OwnsTheme(itemData.ItemId);
                    if (ownsTheme)
                    {
                        itemState =  ShopItemButton.State.Owned;
                    }
                    if(InventoryManager.Instance.IsThemeEquipped(itemData.ItemId))
                    {
                        itemState = ShopItemButton.State.Equipped;
                    }
                    itemButton.Init(itemData, itemState);
                }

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

        private void showNotEnoughMoneyPopUp()
        {
            popUpTween?.Kill();

            popUpTween = DOTween.Sequence()
                .Append(popUpRect.DOAnchorPosY(popUpVisibleY, popUpSlideDuration)
                .SetEase(Ease.OutBack))
                .AppendInterval(popUpStayDuration)
                .Append(popUpRect.DOAnchorPosY(popUpHiddenY, popUpSlideDuration)
                .SetEase(Ease.InBack));
        }
    }
}