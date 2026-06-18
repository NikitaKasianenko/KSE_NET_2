using _Root.Scripts.Core;
using _Root.Scripts.Data;
using UnityEngine;

namespace _Root.Scripts.Level
{
    public class LevelContentActivator : MonoBehaviour
    {
        [SerializeField] private GameObject wolfRoot;
        [SerializeField] private int wolfFirstLevelIndex = 1;

        private bool warnedMissingWolfRoot;

        private void OnEnable()
        {
            EventBus.OnLevelSetup += OnLevel;
        }

        private void OnDisable()
        {
            EventBus.OnLevelSetup -= OnLevel;
        }

        private void OnLevel(int levelIndex, LevelData _)
        {
            if (wolfRoot == null)
            {
                if (!warnedMissingWolfRoot)
                {
                    warnedMissingWolfRoot = true;
                }

                return;
            }

            wolfRoot.SetActive(levelIndex >= wolfFirstLevelIndex);
        }
    }
}