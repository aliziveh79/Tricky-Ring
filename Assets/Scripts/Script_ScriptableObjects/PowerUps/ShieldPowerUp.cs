using UnityEngine;
namespace PowerUp
{
    [CreateAssetMenu(menuName = "PowerUps/Shield")]
    public class ShieldPowerUp : PowerUpBase
    {
        public override bool IsActive()
        {
            // TODO: check it in PowerUpManager
            return false;
        }

        public override bool CanActivate()
        {
            // TODO: check it in PowerUpManager
            return false;
        }

        public override void Activate()
        {
            // TODO: tell PowerUpManager to activate shield...
        }
    }
}