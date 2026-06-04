using UnityEngine;

namespace CropInvasion
{
    public class Enemy : MonoBehaviour
    {
        [SerializeField]
        private int health;

        public int Health 
        { 
            get { return health; }
            set
            {
                health = value;
                
                if (health < 0)
                {
                    Destroy(gameObject);
                }
            }
        }

        [field: SerializeField]
        public int Damage { get; set; }

        [field: SerializeField]
        public float Speed { get; set; }

        public bool Started { get; set; } = false;

        public Transform[] Positions { get; set; } = null;

        private int currentTarget = 0;

        private void Update()
        {
            if (!Started)
                return;

            if (Positions == null)
                return;

            if ((Positions[currentTarget].position - transform.position).sqrMagnitude <= 0.1f * 0.1f)
            {
                currentTarget++;
            }

            if (currentTarget >= Positions.Length)
            {
                Player.Instance.RecieveEnemy(this);
                return;
            }

            transform.position = Vector3.MoveTowards(transform.position, Positions[currentTarget].position, Speed * Time.deltaTime);
        }

        private void OnDestroy()
        {
            Spawner.Instance.activeEnemies.Remove(this);
        }
    }
}
