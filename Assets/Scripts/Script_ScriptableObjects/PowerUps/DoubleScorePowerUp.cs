using UnityEngine;

namespace PowerUp
{
    [CreateAssetMenu(menuName = "PowerUps/Double Score")]
    public class DoubleScorePowerUp : PowerUpBase
    {
        public int Multiplier = 2;

        public float Duration = 10f;

        public override bool CanActivate()
        {
            // TODO: check it in PowerUpManager
            return false;
        }

        public override bool IsActive()
        {
            // TODO: check it in PowerUpManager
            return false;
        }

        public override void Activate()
        {
            // TODO: tell PowerUpManager to start score multiplier...
        }
    }
}