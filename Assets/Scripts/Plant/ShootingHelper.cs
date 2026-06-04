using System;
using UnityEngine;

namespace CropInvasion
{
    public class ShootingHelper : MonoBehaviour
    {
        public static ShootingHelper Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        [SerializeField]
        private Bullet bullet;

        public void ShootBullet(Vector3 from, Vector3 to, Action atEnd)
        {
            Bullet newBullet = Instantiate(bullet, transform);
            newBullet.Shoot(from, to, atEnd);
        }
    }
}
