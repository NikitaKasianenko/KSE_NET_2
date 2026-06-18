using System;
using _Root.Scripts.Data;
using UnityEngine;

namespace _Root.Scripts.Core
{
    public static class EventBus 
    {
        public static event Action<ItemData,GameObject> OnItemStolen;
        public static event Action<int> OnItemStored; 
        public static event Action<int, int, int> OnScoreChanged;
    
        public static event Action OnFadeOutRequest; 
        public static event Action OnFadeInRequest;  

        public static event Action OnDeliveryDayAdvanceRequest;

        public static event Action<int, LevelData> OnLevelSetup;

        public static void ItemStolen(ItemData item, GameObject gameObject)
        {
            OnItemStolen?.Invoke(item,gameObject);
        }
    
        public static void ItemStored(int points)
        {
            OnItemStored?.Invoke(points);
        }
    
        public static void ScoreChanged(int currentScore, int target, int remaining)
        {
            OnScoreChanged?.Invoke(currentScore, target, remaining);
        }
    
        public static void RequestFadeOut()
        {
            OnFadeOutRequest?.Invoke();
        }

        public static void RequestFadeOutAndAdvanceDay()
        {
            OnFadeOutRequest?.Invoke();
            OnDeliveryDayAdvanceRequest?.Invoke();
        }

        public static void RequestFadeIn()
        {
            OnFadeInRequest?.Invoke();
        }

        public static void NotifyLevelSetup(int levelIndex, LevelData data)
        {
            OnLevelSetup?.Invoke(levelIndex, data);
        }
    }
}