using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class HealthComponent : NetworkBehaviour
{
    public NetworkVariable<float> MaxHealth;
    public NetworkVariable<float> CurrentHealth;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private Color originalColor;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            MaxHealth.Value = 100f;
            CurrentHealth.Value = MaxHealth.Value;
        }
        CurrentHealth.OnValueChanged += OnHealthChanged;
    }

    private void OnHealthChanged(float previousValue, float newValue)
    {
        Debug.Log($"Health changed from {previousValue} to {newValue} - {gameObject.name}");
    }

    [ServerRpc(RequireOwnership = false)]
    public void ApplyDamageServerRpc(float amount)
    {
        if (amount <= 0 || amount > MaxHealth.Value)
        { 
             Debug.LogWarning("Rejected damage " + amount);
             return; 
        }
        CurrentHealth.Value = Mathf.Max(0, CurrentHealth.Value - amount);
        DamageFlashClientRpc();
    }

    [ClientRpc]
    private void DamageFlashClientRpc()
    {
        if (meshRenderer == null) return;

        StopAllCoroutines(); 
        StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        float flashDuration = 0.15f; 
        
        meshRenderer.material.color = Color.red;

        yield return new WaitForSeconds(0.05f);

        float elapsed = 0f;
        while (elapsed < flashDuration)
        {
            meshRenderer.material.color = Color.Lerp(Color.red, originalColor, elapsed / flashDuration);
            elapsed += Time.deltaTime;
            
            yield return null; 
        }

        meshRenderer.material.color = originalColor;
    }
    
}