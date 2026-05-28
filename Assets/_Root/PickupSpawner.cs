using System;
using Unity.Netcode;
using UnityEngine;

public class PickupSpawner : NetworkBehaviour
{
    [SerializeField] private GameObject pickupPrefab;
    [SerializeField] private Vector3[] spawnPoints;
    public bool SpawnOneMore;
    [SerializeField] private float spawnInterval = 5f;
    private float timer = 0;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        SpawnObjects();
    }

    private void SpawnObjects()
    {
        foreach (Vector3 pos in spawnPoints)
        {
            GameObject pickup = Instantiate(pickupPrefab, pos, Quaternion.identity);
            pickup.GetComponent<NetworkObject>().Spawn();
        }
    }

    private void Update()
    {
        if (!IsServer) return;
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0;
            SpawnObjects();
        }
    }

    private void OnValidate()
    {
        if (SpawnOneMore)
        {
            SpawnOneMore = false;
            if (!IsServer) return;
            SpawnObjects();
        }
    }
}