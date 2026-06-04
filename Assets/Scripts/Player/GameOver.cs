using TMPro;
using UnityEngine;

namespace CropInvasion
{
    public class GameOver : MonoBehaviour
    {
        [SerializeField]
        private GameObject panel;

        [SerializeField]
        private TMP_Text scoreText;

        public static GameOver Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        public void Show()
        {
            panel.SetActive(true);
            scoreText.text = "Score: " + Player.Instance.Money.ToString();
        }
    }
}
