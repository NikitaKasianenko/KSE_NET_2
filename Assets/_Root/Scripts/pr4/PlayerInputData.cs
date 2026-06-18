using FishNet.Object.Prediction;
using UnityEngine;


    public struct PlayerInputData : IReplicateData
    {
        public float Horizontal;
        public float Vertical;
        public Vector3 Forward;
        public Vector3 Right;
        public bool Jump;
        public bool Dash;

        private uint _tick;
        public void Dispose() { }
        public uint GetTick() => _tick;
        public void SetTick(uint value) => _tick = value;
    }
    