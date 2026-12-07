using PowerUp;
using UnityEngine;

namespace PowerUp
{
    [CreateAssetMenu(menuName = "PowerUps/Double Score")]
    public class DoubleScorePowerUp : PowerUpBase
    {
        public int Multiplier = 2;

        public float Duration = 10f;

        public override bool CanActivate(PowerUpManager manager)
        {
            return manager.ScoreMultiplier == 1;
        }

        public override bool IsActive(PowerUpManager manager)
        {
            return manager.ScoreMultiplier > 1;
        }

        public override void Activate(PowerUpManager manager)
        {
            manager.StartScoreMultiplier(Multiplier, Duration);
        }
    }
}