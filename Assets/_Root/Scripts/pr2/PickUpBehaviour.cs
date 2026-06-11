using UnityEngine;
using Unity.Netcode;

public class PickupBehaviour : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        Debug.Log("Spawned. IsServer=" + IsServer + " IsOwner=" + IsOwner + " IsClient=" + IsClient);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!IsServer || collision.gameObject.CompareTag("Cube")) return;
        GetComponent<NetworkObject>().Despawn(true);
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 20;
        style.normal.textColor = Color.white;

        GUI.Label(new Rect(10, 10, 400, 100),
            $"IsServer: {IsServer}\nIsOwner: {IsOwner}\nIsClient: {IsClient}",
        style);
    }
}