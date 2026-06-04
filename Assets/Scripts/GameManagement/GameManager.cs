using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CropInvasion.GameManagement
{
    public class GameManager : MonoBehaviour
    {
        private static GameManager instance;

        private readonly List<AsyncOperation> scenesLoading = new();

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Debug.LogWarning("Multiple Game Managers! Destroying...", gameObject);
                Destroy(gameObject);
                return;
            }
        }

        public static void LoadMenu()
        {
            instance.scenesLoading.Add(SceneManager.LoadSceneAsync((int)SceneIndex.MainMenu, LoadSceneMode.Additive));
            
        }

        public static void LoadGame()
        {
            instance.scenesLoading.Add(SceneManager.UnloadSceneAsync((int)SceneIndex.MainMenu));
            instance.scenesLoading.Add(SceneManager.LoadSceneAsync((int)SceneIndex.TowerDefense, LoadSceneMode.Additive));
            instance.scenesLoading.Add(SceneManager.LoadSceneAsync((int)SceneIndex.UI, LoadSceneMode.Additive));
        }

        void Start() 
        {
           // LoadMenu();
        }
    }
}
