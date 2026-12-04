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
        private StringEvent onShopItemClicked;

        [SerializeField]
        private StringEvent onShopCategoryClicked;

        private ShopItem _data;

        private void Awake()
        {
            onShopCategoryClicked.OnEventRaised += onCategoryClicked;
        }

        private void OnDestroy()
        {
            onShopCategoryClicked.OnEventRaised -= onCategoryClicked;
        }


        // TODO: Revisit this architecture and think further about a better design for this functionality.
        private void onCategoryClicked(string categoryName)
        {
            gameObject.SetActive(categoryName == _data.Category);
        }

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
}