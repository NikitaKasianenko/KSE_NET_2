using Unity.Netcode;
using UnityEngine;

public class PlayerManager : NetworkBehaviour
{
    public static PlayerManager Instance;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    
    [ServerRpc(RequireOwnership = false)]
    public void ApplyDamageToAllServerRpc(float damage)
    {

        foreach (NetworkClient client in NetworkManager.Singleton.ConnectedClientsList)
        {
            NetworkObject playerNetObject = client.PlayerObject;

            if (playerNetObject != null)
            {
                if (playerNetObject.TryGetComponent(out HealthComponent healthObject))
                {
                    healthObject.ApplyDamageServerRpc(damage); 
                }
            }
        }
    }
}