using ScriptableObjects.GameEvents;
using ScriptableObjects.Services;
using System;
using UnityEngine;

namespace WalletManager
{
    public class WalletManager : MonoBehaviour
    {
        //I don’t like the Singleton pattern, but for now, I prefer to maintain the project's integrity.
        //TODO: We should use a better pattern(like Service Locator) later on.

        public static WalletManager Instance;

        [SerializeField]
        private IntEvent OnWalletUpdated;
        [SerializeField]
        private NullEvent OnNotEnoughMoney;

        public int Balance
        {
            get
            {
                return _balance;
            }
        }
        private int _balance = 0;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            loadWallet();
        }

        public void TopUp(int amount)
        {
            _balance += amount;
            saveWallet();
            //TODO: SFX sound
        }

        public bool Spend(int amount)
        {
            if (amount > _balance)
            {
                //TODO: SFX
                OnNotEnoughMoney.Raise();
                return false;
            }
            _balance -= amount;
            saveWallet();
            return true;
        }

        private void loadWallet()
        {
            _balance = PlayerPrefsSaveService.Main.LoadInt("WalletBalance", 0);
            OnWalletUpdated.Raise(_balance);
        }

        private void saveWallet()
        {
            PlayerPrefsSaveService.Main.SaveInt("WalletBalance", _balance);
            OnWalletUpdated.Raise(_balance);
        }
    }
}
