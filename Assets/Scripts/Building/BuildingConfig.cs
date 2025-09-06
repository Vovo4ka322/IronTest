using UnityEngine;

namespace config
{
    [CreateAssetMenu(fileName = "Building", menuName = "Config/Building", order = 1)]
    public class BuildingConfig : ScriptableObject
    {
        [field: SerializeField] public int HealthValue { get; private set; }
    }
}