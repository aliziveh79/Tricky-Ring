using UnityEngine;

namespace PowerUp
{
    [CreateAssetMenu(menuName = "PowerUps/Catalog")]
    public class PowerUpCatalog : ScriptableObject
    {
        public PowerUpBase[] Items;

        public PowerUpBase Get(string id)
        {
            for (int i = 0; i < Items.Length; ++i)
            {
                if (Items[i].Id == id)
                {
                    return Items[i];
                }
            }
            return null;
        }
    }
}