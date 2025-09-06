using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DetectionZone : MonoBehaviour
{
    [SerializeField] private CircleCollider2D _collider2D;
    
    private readonly HashSet<UnitItem> _inside = new();
    private readonly HashSet<BuildingItem> _bases = new();
    
    private UnitItem _owner;

    public event Action<UnitItem> OnTargetEntered;
    public event Action<UnitItem> OnTargetExited;
    public event Action<BuildingItem> OnBuildingEntered;
    
    public bool HasTargets => _inside.Count > 0;
    
    public bool HasBuilding => _bases.Count > 0;
    
    public void Init(UnitItem owner, float radius)
    {
        _owner = owner;
        _collider2D.isTrigger = true;
        _collider2D.radius = radius;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out UnitItem unit))
        {
            if (unit.Type == _owner.Type) 
                return;
            
            if (_inside.Add(unit))
                OnTargetEntered?.Invoke(unit);
        }
        else if (other.TryGetComponent(out BuildingItem building))
        {
            if (building.gameObject.layer == _owner.gameObject.layer)
                return;
            
            if (_bases.Add(building))
                OnBuildingEntered?.Invoke(building);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out UnitItem unit))
        {
            if (_inside.Remove(unit))
                OnTargetExited?.Invoke(unit);
        }
        else if (other.TryGetComponent(out BuildingItem building))
        {
            _bases.Remove(building);
        }
    }
    
    public BuildingItem GetAnyBuilding() => _bases.Count > 0 ? _bases.First() : null;
}