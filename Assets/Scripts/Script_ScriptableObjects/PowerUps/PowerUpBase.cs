using UnityEngine;

namespace PowerUp
{
    public abstract class PowerUpBase : ScriptableObject
    {
        public string Id;
        public Sprite Icon;

        // TODO: this architecture is bad... I have to rethink and refactor whole of PowerUp System
        public virtual bool IsActive(PowerUpManager manager)
        {
            return false;
        }

        public virtual bool CanActivate(PowerUpManager manager)
        {
            return false;
        }

        public abstract void Activate(PowerUpManager manager);
    }
}