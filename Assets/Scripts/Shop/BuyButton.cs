using UnityEngine;
using TMPro;

namespace CropInvasion
{
    public class BuyButton : MonoBehaviour
    {
        [SerializeField]
        private Plant plant;

        [SerializeField]
        private TextMeshProUGUI priceText;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            priceText.text = plant.SeedPrice.ToString() + " €";
        }

        public void Buy()
        {
            if (Player.Instance.CurrentPlant != null)
                return;

            if (Player.Instance.Money >= plant.SeedPrice)
            {
                Player.Instance.CurrentPlant = plant;
                Player.Instance.Money -= plant.SeedPrice;
            }
        }
    }
}
