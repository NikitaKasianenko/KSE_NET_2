using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerInput : NetworkBehaviour
{
    private void Update()
    {
        if (!IsOwner) return;

        if (Input.GetKeyDown(KeyCode.K))
        {
            // var healthComponent = GetComponent<HealthComponent>();
            // if (healthComponent != null)
            // {
            //     healthComponent.ApplyDamageServerRpc(10);
            // }
            PlayerManager.Instance.ApplyDamageToAllServerRpc(10);
        }
        
        if (Input.GetKeyDown(KeyCode.G))
        {
            // var healthComponent = GetComponent<HealthComponent>();
            // if (healthComponent != null)
            // {
            //     healthComponent.ApplyDamageServerRpc(-9999);
            // }
            PlayerManager.Instance.ApplyDamageToAllServerRpc(-9999);

        }
    }
}