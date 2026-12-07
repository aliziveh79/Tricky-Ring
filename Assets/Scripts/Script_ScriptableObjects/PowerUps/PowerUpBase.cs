using UnityEngine;

namespace PowerUp
{
    public abstract class PowerUpBase : ScriptableObject
    {
        public string Id;
        public Sprite Icon;

        public virtual bool IsActive()
        {
            return false;
        }

        public virtual bool CanActivate()
        {
            return false;
        }

        public abstract void Activate();
    }
}