using UnityEngine;

public class SpawnManager
{
    private UnitFactory _unitFactory;
    private BaseFactory _baseFactory;
    private BuildingItem _buildingItem;

    public void Init(UnitFactory unitFactory, BaseFactory baseFactory)
    {
        _unitFactory = unitFactory;
        _baseFactory = baseFactory;
    }

    public void SpawnUnit(int layerIndex, Color color, bool flip, UnitType unitType, Transform spawnPoint)
    {
        Transform baseTarget = (unitType == UnitType.Enemy) ? _buildingItem?.transform : null;
        
        _unitFactory.Create(layerIndex, color, flip, unitType, spawnPoint, baseTarget);
    }

    public BuildingItem SpawnBase(Transform at)
    {
        _buildingItem = _baseFactory.Create(at);
        
        return _buildingItem;
    }
}