using DataStructure;
using ScriptableObjects.Services;
using UnityEngine;

namespace Inventory
{
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }

        private InventoryData _inventory = new();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
            }
            else
            {
                Instance = this;
            }
        }

        private void Start()
        {
            loadInventory();
        }

        private void loadInventory()
        {
            string inventoryJson = PlayerPrefsSaveService.Main.LoadString("Inventory", "{}");
            _inventory = JsonUtility.FromJson<InventoryData>(inventoryJson);
            // TODO: publish an event to notify that the inventory has been loaded
        }

        private void saveInventory()
        {
            string inventoryJson = JsonUtility.ToJson(_inventory);
            PlayerPrefsSaveService.Main.SaveString("Inventory", inventoryJson);
            // TODO: publish an event to notify that the inventory has been updated
        }

        public bool OwnsTheme(string themeId)
        {
            return _inventory.OwnedThemeIds.Contains(themeId);
        }

        public bool TryAddTheme(string themeId)
        {
            if (OwnsTheme(themeId))
            {
                // TODO: publish an event to notify that the theme is already owned
                return false;
            }

            _inventory.OwnedThemeIds.Add(themeId);
            saveInventory();
            // TODO: publish an event to notify that a new theme has been added
            return true;
        }

        public bool IsThemeEquipped(string themeId)
        {
            return (_inventory.EquippedGameThemeId == themeId
                || _inventory.EquippedPlayerThemeId == themeId);
        }

        public void AddPowerUp(string powerUpId)
        {
            Debug.Log($"Adding power-up: {powerUpId}");
            for (int i = 0; i < _inventory.PowerUps.Count; i++)
            {
                if (_inventory.PowerUps[i].PowerUpId == powerUpId)
                {
                    _inventory.PowerUps[i].Count++;
                    // TODO: publish an event to notify that a power-up has been added
                    saveInventory();
                    return;
                }
            }

            _inventory.PowerUps.Add(new PowerUpStack
            {
                PowerUpId = powerUpId,
                Count = 1
            });
            saveInventory();
            // TODO: publish an event to notify that a power-up has been added
        }

        public bool TryConsumePowerUp(string powerUpId)
        {
            for (int i = 0; i < _inventory.PowerUps.Count; i++)
            {
                if (_inventory.PowerUps[i].PowerUpId == powerUpId)
                {
                    _inventory.PowerUps[i].Count--;
                    if (_inventory.PowerUps[i].Count <= 0)
                    {
                        // swap the ith element with the last element and remove the last element to avoid shifting elements
                        var lastIndex = _inventory.PowerUps.Count - 1;
                        _inventory.PowerUps[i] = _inventory.PowerUps[lastIndex];
                        _inventory.PowerUps.RemoveAt(lastIndex);
                    }
                    // TODO: publish an event to notify that a power-up has been consumed
                    saveInventory();
                    return true;
                }
            }
            // TODO: publish an event to notify that a power-up consumption failed
            return false;
        }

        public int GetPowerUpCount(string powerUpId)
        {
            for (int i = 0; i < _inventory.PowerUps.Count; i++)
            {
                if (_inventory.PowerUps[i].PowerUpId == powerUpId)
                {
                    return _inventory.PowerUps[i].Count;
                }
            }
            return 0;
        }
    }
}
