using UnityEngine;

namespace PowerUp
{
    [CreateAssetMenu(menuName = "PowerUps/Clear Threats")]
    public class ClearThreatsPowerUp : PowerUpBase
    {
        public override void Activate(PowerUpManager manager)
        {
            /*
             * I dont know what approach is best here... Telling the PowerUpManager to clear threats OR telling the ObstacleManager to clear threats.
             * The question is: where is the implementation of the ClearThreats() method? Is it in the PowerUpManager or ClearThreatsPowerUp?
             * I think it should be in the PowerUpManager, but then the PowerUpManager needs to know about the ObstacleManager.
             * For now, I'll do it via the PowerUpManager and we'll see if that works. If not, we can change it later.
             */

            // TODO: tell PowerUpManager to clear threats...
            manager.ClearThreats();
        }
    }
}