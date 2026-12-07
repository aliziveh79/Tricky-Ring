using DataStructure;
using ScriptableObjects.GameEvents;
using System.IO;
using UnityEngine;

namespace Data
{
    public class ShopDataManager : MonoBehaviour
    {
        public enum DataSource
        {
            File,
            HttpApi
        }

        public ShopData CurrentShopData
        {
            get
            {
                return _shopData;
            }
        }

        private ShopData _shopData;

        [SerializeField]
        private string defaultJsonPath;

        [SerializeField]
        private string apiUrl => "https://something.paeezan.ir";

        [SerializeField]
        private NullEvent onShopDataLoaded;

        [SerializeField]
        private DataSource source;

        [SerializeField]
        private uint serializationVersion = 1;  // add version to every json file for backward campability

        private void Start()
        {
            loadData();
        }

        // TODO: we need make loadData Async (or IEnumerator) later
        private void loadData()
        {
            _shopData = (source == DataSource.File ? loadDataFromFile() : loadDataFromServer());
            migrateOlderVersions();

            onShopDataLoaded.Raise();
        }

        private ShopData loadDataFromFile()
        {
            string json = Resources.Load<TextAsset>("Shop/" + defaultJsonPath).text;
            return JsonUtility.FromJson<ShopData>(json);
        }

        private ShopData loadDataFromServer()
        {
            // TODO: we have to create a public static HTTPClient class to handle all of Api endpoints.
            return new ShopData();
        }

        private void migrateOlderVersions()
        {
            if (_shopData.Version == serializationVersion)
            {
                return; // no migration needed
            }

            switch (_shopData.Version)
            {
                case 1:
                    migrateV1();
                    break;
            }
        }

        private void migrateV1()
        {
            // we are on version 1, so no migration needed!
        }

        public ShopItem GetShopItemById(string itemId)
        {
            foreach (var item in _shopData.Items)
            {
                if (item.ItemId == itemId)
                {
                    return item;
                }
            }
            return null; // Item not found
        }
    }
}