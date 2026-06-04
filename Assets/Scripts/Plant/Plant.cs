using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

namespace CropInvasion
{
    public class Plant : MonoBehaviour
    {
        [field: SerializeField]
        public int SeedPrice { get; set; }

        [field: SerializeField]
        public int CropPrice { get; set; }

        [field: SerializeField]
        public int GrowTime { get; set; }

        [SerializeField]
        private TMP_Text growTimer;

        [field: SerializeField]
        public int Damage { get; set; }

        [field: SerializeField]
        public float Range { get; set; }

        [field: SerializeField]
        public float FireRate { get; set; }

        private Coroutine shooting;

        private bool grown = false;

        private void Start()
        {
            TurnManager.Instance.OnTurnEnd += Tick;
            
            if (GrowTime <= 0)
            {
                shooting = StartCoroutine(Shoot());
                growTimer.text = "";
                grown = true;
            }
            else
            {
                growTimer.text = GrowTime.ToString();
            }
        }

        private void OnDestroy()
        {
            if (shooting != null)
                StopCoroutine(shooting);
        }

        public void Tick(int _)
        {
            if (GrowTime > 0)
            {
                GrowTime--;
                growTimer.text = GrowTime.ToString();
            }
            else if (!grown)
            {
                growTimer.text = "";
                shooting = StartCoroutine(Shoot());
                grown = true;
            }
        }

        public void Sell()
        {
            if (GrowTime > 0)
            {
                Player.Instance.Money += Mathf.RoundToInt(0.9f * SeedPrice);
            }
            else
            {
                Player.Instance.Money += CropPrice;
            }

            Destroy(gameObject);
            return;
        }

        private IEnumerator Shoot()
        {
            while (true)
            {
                foreach (Enemy enemy in Spawner.Instance.activeEnemies)
                {
                    if (!enemy.Started)
                        continue;
                    
                    if ((enemy.transform.position - transform.position).sqrMagnitude <= Range * Range)
                    {
                        ShootingHelper.Instance.ShootBullet(transform.position, enemy.transform.position, () => { if (enemy != null) enemy.Health -= Damage; });
                        break;
                    }
                }

                yield return new WaitForSeconds(FireRate);
            }
        }
    }
}
