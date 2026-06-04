using TMPro;
using UnityEngine;

namespace CropInvasion
{
    public class StatusText : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text healthText;

        [SerializeField]
        private TMP_Text moneyText;

        private void Start()
        {
            Player.OnHealthChanged += SetHealthText;
            Player.OnMoneyChanged += SetMoneyText;

            SetMoneyText(Player.Instance.Money);
            SetHealthText(Player.Instance.Health);
        }

        private void SetHealthText(int health)
        {
            healthText.text = health.ToString();
        }

        private void SetMoneyText(int money)
        {
            moneyText.text = money.ToString() + " €";
        }
    }
}
