using UnityEngine;

namespace _Root.Scripts.Guard.Core
{
    public abstract class GuardDesiredVelocityProvider : MonoBehaviour
    {
        [SerializeField, Range(0f, 5f)] private float weight = 1f;

        public float Weight
        {
            get => weight;
            set => weight = Mathf.Max(0f, value);
        }

        protected GuardAgent Agent { get; private set; }

        protected virtual void Awake()
        {
            Agent = GetComponent<GuardAgent>();
        }

        public abstract Vector3 GetDesiredVelocity();
    }
}
