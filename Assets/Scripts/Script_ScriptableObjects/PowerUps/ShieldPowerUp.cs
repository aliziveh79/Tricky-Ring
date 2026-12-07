using UnityEngine;
namespace PowerUp
{
    [CreateAssetMenu(menuName = "PowerUps/Shield")]
    public class ShieldPowerUp : PowerUpBase
    {
        public override bool IsActive(PowerUpManager manager)
        {
            return manager.ShieldActive;
        }

        public override bool CanActivate(PowerUpManager manager)
        {
            return !manager.ShieldActive;
        }

        public override void Activate(PowerUpManager manager)
        {
            manager.SetShield(true);
        }
    }
}