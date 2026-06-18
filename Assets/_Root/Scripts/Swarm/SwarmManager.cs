using System.Collections.Generic;
using UnityEngine;

namespace _Root.Scripts.Swarm
{
    public class SwarmManager : MonoBehaviour
    {
        public static SwarmManager Instance { get; private set; }

        [Header("Spawn")]
        [SerializeField] private GameObject swarmUnitPrefab;
        [SerializeField] private int swarmSize    = 10;
        [SerializeField] private float spawnRadius  = 2.5f;
        [SerializeField] private float spawnHeightOffset = 1.5f;
    
        [SerializeField] private Transform[] alarmTransforms;

        [Header("State")]
        public bool IsActive { get; private set; }
        public IReadOnlyList<SwarmUnit> ActiveUnits => _units;
        
        [Header("Player Transform")]
        [SerializeField] private Transform playerTransform;
        public Transform PlayerTransform => playerTransform;
        private readonly List<SwarmUnit> _units = new();

    
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

    
        public void TriggerSwarm()
        {
            if (IsActive) return;
            IsActive = true;

            foreach (var alarm in alarmTransforms)
            {
                for (int i = 0; i < swarmSize; i++)
                {
                    Vector2 rnd    = Random.insideUnitCircle * spawnRadius;
                    Vector3 offset = new Vector3(rnd.x, spawnHeightOffset, rnd.y);
                    Vector3 pos    = alarm.position + offset;

                    var swarmUnit =  Instantiate(swarmUnitPrefab, pos, Quaternion.identity);
                }

                Debug.Log($"[SwarmManager] Swarm triggered! {swarmSize} units spawned at {alarm}");
            }
        }
    
        public void RegisterUnit(SwarmUnit unit)
        {
            if (!_units.Contains(unit))
                _units.Add(unit);
        }
    
        public void UnregisterUnit(SwarmUnit unit)
        {
            _units.Remove(unit);

            if (_units.Count == 0)
            {
                IsActive = false;
                Debug.Log("[SwarmManager] All swarm units destroyed.");
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.15f);
            foreach (var u in _units)
                if (u != null) Gizmos.DrawWireSphere(u.transform.position, 0.4f);
        }
    }
}
