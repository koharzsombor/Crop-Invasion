using System.Collections;
using UnityEngine;

namespace CropInvasion
{
    public class TurnManager : MonoBehaviour
    {
        public static TurnManager Instance { get; private set; }

        public void Awake()
        {
            Instance = this;
        }

        IEnumerator Start()
        {
            yield return new WaitForSeconds(3.0f);
            OnTurnStart?.Invoke(currentTurn);
        }

        private int currentTurn = 0; 

        public event System.Action<int> OnTurnEnd;

        public event System.Action<int> OnTurnStart;

        public void EndTurn()
        {
            print("End Turn");

            OnTurnEnd?.Invoke(currentTurn);

            currentTurn++;

            OnTurnStart?.Invoke(currentTurn);
        }
    }
}
