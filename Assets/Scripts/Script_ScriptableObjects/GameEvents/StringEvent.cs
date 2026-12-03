using UnityEngine;
using System;
using NaughtyAttributes;

namespace ScriptableObjects.GameEvents
{
    [CreateAssetMenu(menuName = "GameEvents/StringEvent")]
    public class StringEvent : ScriptableObject
    {
        public event Action<string> OnEventRaised;
        public void Raise(string value)
        {
            OnEventRaised?.Invoke(value);
        }


        [Header("For Test Event")]
        public string test = "0";
        [Button]
        public void RaiseTest()
        {
            OnEventRaised?.Invoke(test);
        }
    }
}
