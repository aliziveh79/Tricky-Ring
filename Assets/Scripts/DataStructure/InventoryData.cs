using System;
using System.Collections.Generic;

namespace DataStructure
{
    [Serializable]
    public class InventoryData
    {
        public List<string> OwnedThemeIds = new();
        public string EquippedPlayerThemeId;
        public string EquippedGameThemeId;

        public List<PowerUpStack> PowerUps = new();
    }

    [Serializable]
    public class PowerUpStack
    {
        public string PowerUpId;
        public int Count;
    }
}