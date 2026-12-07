using DataStructure;
using ScriptableObjects.GameEvents;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ShopItemButton : MonoBehaviour
    {
        [SerializeField]
        private Text itemNameText;
        [SerializeField]
        private Text itemCostText;
        [SerializeField]
        private Text badgeText;

        [SerializeField]
        private ShopItemEvent onShopItemClicked;
        [SerializeField]
        private StringEvent onShopCategoryClicked;
        [SerializeField]
        private NullEvent onInventoryUpdated;

        private ShopItem _data;

        private void Awake()
        {
            onShopCategoryClicked.OnEventRaised += onCategoryClicked;

            // TODO: I know this is bad approach - every button subscribes to the global inventory-updated event,
            // so ALL buttons run their update logic on EVERY inventory change.
            // Intentionally leaving this for now - refactor later.
            onInventoryUpdated.OnEventRaised += onInventoryUpdate;
        }

        private void OnDestroy()
        {
            onShopCategoryClicked.OnEventRaised -= onCategoryClicked;
            onInventoryUpdated.OnEventRaised -= onInventoryUpdate;
        }

        // TODO: Revisit this architecture and think further about a better design for this functionality.
        private void onCategoryClicked(string categoryName)
        {
            gameObject.SetActive(categoryName == _data.Category);
        }

        private void onInventoryUpdate()
        {
            updateUI();
        }

        public void Init(ShopItem data)
        {
            _data = data;

            updateUI();

            GetComponent<Button>().onClick.AddListener(onClick);
        }

        private void updateUI()
        {
            badgeText.text = "Buy";

            itemNameText.text = _data.ItemId;
            itemCostText.text = _data.Price == 0 ? "FREE" : _data.Price.ToString("N0");

            if (_data.Category == "PowerUp") // is Stackable, TODO: Revisit this architecture and think further about a better design for this functionality.
            {
                int itemCount = Inventory.InventoryManager.Instance.GetPowerUpCount(_data.ItemId);
                if (itemCount > 0)
                {
                    badgeText.text = itemCount.ToString();
                }
            }
            else
            {
                bool ownsTheme = Inventory.InventoryManager.Instance.OwnsTheme(_data.ItemId);
                if (ownsTheme)
                {
                    bool isThemeEquipped = Inventory.InventoryManager.Instance.IsThemeEquipped(_data.Category, _data.ItemId);
                    badgeText.text = isThemeEquipped ? "Equipped" : "Owned";
                }
            }
        }

        private void onClick()
        {
            onShopItemClicked.Raise(_data);
        }
    }
}