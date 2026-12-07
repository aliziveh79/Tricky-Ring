using DataStructure;
using ScriptableObjects.GameEvents;
using ScriptableObjects.Services;
using UnityEngine;

namespace Inventory
{
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }

        [SerializeField]
        private NullEvent onEnventoryUpdated;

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

            loadInventory();
        }

        private void loadInventory()
        {
            string inventoryJson = PlayerPrefsSaveService.Main.LoadString("Inventory", "{}");
            _inventory = JsonUtility.FromJson<InventoryData>(inventoryJson);
            if (string.IsNullOrEmpty(_inventory.EquippedGameThemeId)
                || string.IsNullOrEmpty(_inventory.EquippedPlayerThemeId))
            {
                _inventory.EquippedGameThemeId = _inventory.EquippedPlayerThemeId = "default";
            }
            // TODO: publish an event to notify that the inventory has been loaded
        }

        private void saveInventory()
        {
            string inventoryJson = JsonUtility.ToJson(_inventory);
            PlayerPrefsSaveService.Main.SaveString("Inventory", inventoryJson);
            onEnventoryUpdated.Raise();
        }

        private bool isDefaultTheme(string themeId)
        {
            return themeId == "default";
        }

        public bool OwnsTheme(string themeId)
        {
            return _inventory.OwnedThemeIds.Contains(themeId) || isDefaultTheme(themeId);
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
            return true;
        }

        public void EquipTheme(string category, string themeId)
        {
            if (!OwnsTheme(themeId))
            {
                return;
            }

            switch (category)
            {
                case "GameTheme":
                    _inventory.EquippedGameThemeId = themeId;
                    break;
                case "PlayerTheme":
                    _inventory.EquippedPlayerThemeId = themeId;
                    break;
            }

            saveInventory();
        }

        public bool IsThemeEquipped(string category, string themeId)
        {
            return ((category == "GameTheme" && _inventory.EquippedGameThemeId == themeId)
                || (category == "PlayerTheme" && _inventory.EquippedPlayerThemeId == themeId));
        }

        public string GetEquippedThemeId(string category)
        {
            switch (category)
            {
                case "PlayerTheme":
                    return _inventory.EquippedPlayerThemeId;
                case "GameTheme":
                    return _inventory.EquippedGameThemeId;
                default: return null;
            }
        }

        public void AddPowerUp(string powerUpId)
        {
            for (int i = 0; i < _inventory.PowerUps.Count; i++)
            {
                if (_inventory.PowerUps[i].PowerUpId == powerUpId)
                {
                    _inventory.PowerUps[i].Count++;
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
