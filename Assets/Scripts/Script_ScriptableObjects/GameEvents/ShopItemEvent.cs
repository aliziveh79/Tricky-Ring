using UnityEngine;
using System;
using NaughtyAttributes;
using DataStructure;

namespace ScriptableObjects.GameEvents
{
    [CreateAssetMenu(menuName = "GameEvents/ShopItemEvent")]
    public class ShopItemEvent : ScriptableObject
    {
        public event Action<ShopItem> OnEventRaised;
        public void Raise(ShopItem value)
        {
            OnEventRaised?.Invoke(value);
        }
    }
}
