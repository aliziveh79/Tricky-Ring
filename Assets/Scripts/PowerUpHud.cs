using UnityEngine;

namespace PowerUp
{
    public class PowerUpHud : MonoBehaviour
    {
        [SerializeField] 
        private PowerUpCatalog catalog;
        
        [SerializeField] 
        private PowerUpManager manager;
        
        [SerializeField] 
        private GameObject buttonPrefab;
        
        [SerializeField] 
        private Transform container;
        
        private void Start()
        {
            foreach (var item in catalog.Items)
            {
                var buttonObj = Instantiate(buttonPrefab, container);
                buttonObj.GetComponent<PowerUpHudButton>().Init(item, manager);
            }
        }
    }
}