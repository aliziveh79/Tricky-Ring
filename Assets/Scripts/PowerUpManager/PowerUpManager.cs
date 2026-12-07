using GameCore;
using ScriptableObjects.GameEvents;
using UnityEngine;

namespace PowerUp
{
    public class PowerUpManager : MonoBehaviour
    {
        [SerializeField]
        private NullEvent onRunStarted;
        [SerializeField]
        private NullEvent onRunEnded;
        [SerializeField]
        private ObstacleManager obstacles;

        public bool RunActive { get; private set; }
        public bool ShieldActive { get; private set; }
        public int ScoreMultiplier { get; private set; } = 1;
        public event System.Action StateChanged;

        private Coroutine _multRoutine;

        private void OnEnable()
        {
            onRunStarted.OnEventRaised += beginRun;
            onRunEnded.OnEventRaised += endRun;
        }

        private void OnDisable()
        {
            onRunStarted.OnEventRaised -= beginRun;
            onRunEnded.OnEventRaised -= endRun;
        }

        private void Start()
        {
            beginRun();
        }

        private void beginRun()
        {
            resetModifiers();
            RunActive = true;
            StateChanged?.Invoke();
        }
        private void endRun()
        {
            RunActive = false; resetModifiers(); StateChanged?.Invoke();
        }


        private void resetModifiers()
        {
            if (_multRoutine != null)
            {
                StopCoroutine(_multRoutine);
            }
            ScoreMultiplier = 1; ShieldActive = false;
        }

        private System.Collections.IEnumerator multRoutine(int mult, float duration)
        {
            ScoreMultiplier = mult; StateChanged?.Invoke();
            yield return new WaitForSeconds(duration);
            ScoreMultiplier = 1; StateChanged?.Invoke();
        }

        public bool TryUse(PowerUpBase powerUp)
        {
            if (!RunActive || powerUp == null)
            {
                return false;
            }
            
            var inventory = Inventory.InventoryManager.Instance;
            // TODO: very bad architecture!!! we HAVE TO change this! when we call powerUp.CanActivate(this), actually we are calling PowerUpMnager's method!
            if (inventory.GetPowerUpCount(powerUp.Id) <= 0 || !powerUp.CanActivate(this))
            {
                return false;
            }

            if (!inventory.TryConsumePowerUp(powerUp.Id))
            {
                return false;
            }

            powerUp.Activate(this);
            StateChanged?.Invoke();

            return true;
        }

        public bool TryBlock()
        {
            if (!ShieldActive)
            {
                return false;
            }

            ShieldActive = false; 
            StateChanged?.Invoke(); 
            return true;
        }

        public void SetShield(bool on)
        {
            ShieldActive = on;
        }

        public void ClearThreats()
        {
            obstacles.ClearThreats();
        }

        public void StartScoreMultiplier(int mult, float duration)
        {
            if (_multRoutine != null)
            {
                StopCoroutine(_multRoutine);
            }
            _multRoutine = StartCoroutine(multRoutine(mult, duration));
        }
    }
}