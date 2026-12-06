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
        private ShopDataManager _shopDataManager;

        private float popUpHiddenY = 200;
        private float popUpVisibleY = -50f;
        private float popUpSlideDuration = 0.4f;
        private float popUpStayDuration = 1f;
        private Tween popUpTween;

        private void Awake()
        {
            // TODO: Implement a centralized manager to handle pop-ups, toast, etc.
            popUpRect.anchoredPosition = new Vector2(popUpRect.anchoredPosition.x, popUpHiddenY);
            _shopDataManager = GetComponent<ShopDataManager>();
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
            initButtons();
        }

        private void initButtons()
        {
            // TODO: This method has the potential to generate significant garbage.
            // Since it is only executed once, we can tolerate this for now.
            // However, it should be optimized in the future.

            var data = _shopDataManager.CurrentShopData;

            Debug.Log("Initializing ShopItemButtons");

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