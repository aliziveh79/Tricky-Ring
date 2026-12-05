using DataStructure;
using ScriptableObjects.GameEvents;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ShopItemButton : MonoBehaviour
    {
        public enum State
        {
            NotOwned,
            Owned,
            Equipped
        }

        [SerializeField]
        private Text itemNameText;
        [SerializeField]
        private Text itemCostText;
        [SerializeField]
        private Text badgeText;

        [SerializeField]
        private StringEvent onShopItemClicked;
        [SerializeField]
        private StringEvent onShopCategoryClicked;
        [SerializeField]
        private NullEvent onInventoryUpdated;

        private ShopItem _data;
        private State _state;
        private int _count; // just for stackable items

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
            if (_data.Category == "PowerUp")
            {
                int itemCount = Inventory.InventoryManager.Instance.GetPowerUpCount(_data.ItemId);
                _count = itemCount;
            }
            else
            {
                bool ownsTheme = Inventory.InventoryManager.Instance.OwnsTheme(_data.ItemId);
                if (ownsTheme)
                {
                    _state = State.Owned;
                }
                if (Inventory.InventoryManager.Instance.IsThemeEquipped(_data.ItemId))
                {
                    _state = State.Equipped;
                }
            }
            updateUI();
        }

        public void Init(ShopItem data, State state, int count = 0)
        {
            _data = data;
            _state = state;
            _count = count;

            updateUI();

            GetComponent<Button>().onClick.AddListener(onClick);
        }

        private void updateUI()
        {
            badgeText.text = "Buy";

            itemNameText.text = _data.ItemId;
            itemCostText.text = _data.Price.ToString("N0");

            if (_data.Category == "PowerUp") // is Stackable, TODO: Revisit this architecture and think further about a better design for this functionality.
            {
                if (_count > 0)
                {
                    badgeText.text = _count.ToString();
                }
            }
            else
            {
                switch (_state)
                {
                    case State.Owned:
                        badgeText.text = "Owned";
                        break;
                    case State.Equipped:
                        badgeText.text = "Equipped";
                        break;
                }
            }
        }

        private void onClick()
        {
            onShopItemClicked.Raise(_data.ItemId);
        }
    }
}