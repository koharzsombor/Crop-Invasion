using NUnit.Framework.Constraints;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assemblies;

namespace CropInvasion
{
    public class Spawner : MonoBehaviour
    {
        public static Spawner Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        private static readonly WaitForSeconds _waitForSeconds10_0 = new(10.0f);
        private static readonly WaitForSeconds _waitForSeconds0_10 = new(0.75f);


        [SerializeField]
        private Enemy[] enemies;

        [SerializeField]
        private Transform[] positions;

        public readonly List<Enemy> activeEnemies = new();
        private readonly Queue<Enemy> startingEnemies = new();

        private void Start()
        {
            TurnManager.Instance.OnTurnStart += Spawn;
        }

        public void Spawn(int turn)
        {
            for (int i = 0; i < enemies.Length; i++)
            {
                int amount = Mathf.FloorToInt(Mathf.Pow(1.1f, turn - (i * 5)));

                for (int j = 0; j < amount; j++)
                {
                    Enemy newEnemy = Instantiate(enemies[i], transform.parent);
                    newEnemy.Positions = positions;
                    newEnemy.transform.position = transform.position;
                    activeEnemies.Add(newEnemy);
                }
            }

            foreach (Enemy enemy in activeEnemies)
            {
                startingEnemies.Enqueue(enemy);
            }

            StartCoroutine(Send());
        }

        public IEnumerator Send()
        {
            while (startingEnemies.TryDequeue(out Enemy startingEnemy))
            {
                startingEnemy.Started = true;
                yield return _waitForSeconds0_10;
            }

            yield return _waitForSeconds10_0;
            TurnManager.Instance.EndTurn();
        }
    }
}
