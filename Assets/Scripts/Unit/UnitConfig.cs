using UnityEngine;

[CreateAssetMenu(fileName = "Unit", menuName = "Config/Unit", order = 1)]
public class UnitConfig : ScriptableObject
{
    [Header("Base characteristics")]
    [field: SerializeField] public float MovementSpeed { get; private set; }

    [field: SerializeField] public float Range { get; private set; }
    
    [field: SerializeField] public int HealthValue { get; private set; }

    [Header("Weapon data")]
    [field: SerializeField] public int Damage { get; private set; }
    
    [field: SerializeField] public int AmmoCount { get; private set; }
    
    [field: SerializeField] public int RateFire { get; private set; }
    
    [field: SerializeField] public int ReloadTime { get; private set; }
    
    [field: SerializeField] public int BulletSpeed { get; private set; }
    
    [field: SerializeField] public float MaxDistance { get; private set; }
}