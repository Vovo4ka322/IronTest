using System;
using config;
using UnityEngine;

public class BuildingItem : MonoBehaviour, IDamageable
{
    public event Action OnDead;
    
    [field: SerializeField] public BuildingConfig Config {get; private set;}

    public Health Health { get; private set; }

    public int OwnerLayer => gameObject.layer;
    
    private void OnDestroy() => Health.OnDead -= Die;

    public void Init()
    {
        Health = new();
        Health.SetMaxValue(Config.HealthValue);
        Health.OnDead += Die;
    }

    public void ApplyDamage(int damage) => Health.Lose(damage);

    private void Die()
    {
        OnDead?.Invoke();
        
        Destroy(gameObject);
    }
}