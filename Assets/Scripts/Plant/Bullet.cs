using System;
using UnityEngine;

namespace CropInvasion
{
    public class Bullet : MonoBehaviour
    {
        private bool shot = false;

        private Vector3 target;
        private Action shotAction;

        private float speed = 20.0f;
        private float explosionRange = 0.1f;

        public void Shoot(Vector3 from, Vector3 to, Action atEnd)
        {
            shot = true;

            transform.position = from;
            target = to;
            shotAction = atEnd;
        }

        public void Update()
        {
            if (shot)
            {
                transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

                if ((transform.position - target).sqrMagnitude <= explosionRange * explosionRange)
                {
                    shotAction?.Invoke();
                    Destroy(gameObject);
                    return;
                }
            }
        }
    }
}
