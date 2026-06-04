using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CropInvasion
{
    public class Player : MonoBehaviour
    {
        public static Player Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        public static event Action<int> OnMoneyChanged;
        public static event Action<int> OnHealthChanged;

        [SerializeField]
        private Transform background;

        private int health = 100;
        public int Health
        {
            get => health;
            private set
            {
                health = value;
                OnHealthChanged?.Invoke(health);
            }
        }

        private int money = 10;
        public int Money {
            get => money;
            set
            {
                money = value;
                OnMoneyChanged?.Invoke(money);
            }
        }

        public Plant CurrentPlant { get; set; }

        private Camera cam;

        private void Start()
        {
            cam = Camera.main;
        }

        private void Die()
        {
            GameOver.Instance.Show();
            Time.timeScale = 0;
        }

        public void RecieveEnemy(Enemy enemy)
        {
            Health -= enemy.Damage;
            
            if (Health <= 0)
                Die();

            Destroy(enemy.gameObject);
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current.IsPointerOverGameObject())
                    return;

                if (CurrentPlant == null)
                    return;

                Vector3 clickPos = cam.ScreenToWorldPoint(Input.mousePosition);
                clickPos.z = 0;

                Collider2D[] colliders = Physics2D.OverlapPointAll(clickPos);

                foreach (Collider2D collider in colliders)
                {
                    if (collider.gameObject.TryGetComponent(out Plant _))
                    {
                        return;
                    }
                }

                Instantiate(CurrentPlant, clickPos, Quaternion.identity, background);
                CurrentPlant = null;
            }
            else if (Input.GetMouseButtonDown(1))
            {
                if (EventSystem.current.IsPointerOverGameObject())
                    return;

                Vector2 clickPos = cam.ScreenToWorldPoint(Input.mousePosition);

                Collider2D[] colliders = Physics2D.OverlapPointAll(clickPos);

                foreach (Collider2D collider in colliders)
                {
                    if (collider.gameObject.TryGetComponent(out Plant clickedPlant))
                    {
                        clickedPlant.Sell();
                    }
                }
            }
        }
    }
}
