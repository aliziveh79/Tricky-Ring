using ScriptableObjects.GameEvents;
using UnityEngine;
using UnityEngine.UI;

namespace PowerUp
{
    public class PowerUpHudButton : MonoBehaviour
    {
        [SerializeField]
        private Button button;

        [SerializeField]
        private Image iconImage;

        [SerializeField]
        private Text countText;

        [SerializeField]
        private GameObject activeOverlaySprite;

        [SerializeField]
        private NullEvent onInventoryUpdated;

        private PowerUpBase _powerUp;
        private PowerUpManager _manager;

        public void Init(PowerUpBase powerUp, PowerUpManager manager)
        {
            _powerUp = powerUp;
            _manager = manager;

            if (iconImage && powerUp.Icon)
            {
                iconImage.sprite = powerUp.Icon;
            }

            button.onClick.AddListener(onClick);

            onInventoryUpdated.OnEventRaised += refresh;
            _manager.StateChanged += refresh;

            refresh();
        }

        private void OnDestroy()
        {
            onInventoryUpdated.OnEventRaised -= refresh;
            _manager.StateChanged -= refresh;
        }

        private void onClick()
        {
            _manager.TryUse(_powerUp);
        }

        private void refresh()
        {
            int count = Inventory.InventoryManager.Instance.GetPowerUpCount(_powerUp.Id);
            countText.text = count.ToString();

            bool canUse = _manager.RunActive && count > 0 && _powerUp.CanActivate(_manager);
            button.interactable = canUse;
            button.gameObject.SetActive(_manager.RunActive && ((count > 0) || _powerUp.IsActive(_manager)));

            if (activeOverlaySprite != null)
            {
                activeOverlaySprite.SetActive(_powerUp.IsActive(_manager));
            }
        }
    }
}