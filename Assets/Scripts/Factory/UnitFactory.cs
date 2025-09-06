using System.Collections.Generic;
using UnityEngine;

public class UnitFactory
{
    private readonly List<UnitConfig> _playerConfigs;
    private readonly List<UnitConfig> _enemyConfigs;
    private readonly ObjectPool<UnitItem> _pool;

    public UnitFactory(ObjectPool<UnitItem> pool, List<UnitConfig> playerConfigs, List<UnitConfig> enemyConfigs)
    {
        _pool = pool;
        _playerConfigs = playerConfigs;
        _enemyConfigs = enemyConfigs;
    }

    public void Create(int layerIndex, Color color, bool flip, UnitType unitType, Transform spawnPoint, Transform baseTarget)
    {
        var unit = _pool.Get();
        unit.gameObject.layer = layerIndex;
        unit.SetColor(color);
        unit.SetFlip(flip);
        unit.SetType(unitType);

        UnitConfig config = unitType == UnitType.Player
            ? _playerConfigs[Random.Range(0, _playerConfigs.Count)]
            : _enemyConfigs[Random.Range(0, _enemyConfigs.Count)];

        unit.transform.position = spawnPoint.position;
        unit.Init(config, baseTarget);

        unit.EnableDead();
        unit.OnUnitDead += ReturnToPool;
    }

    private void ReturnToPool(UnitItem unit)
    {
        unit.OnUnitDead -= ReturnToPool;
        unit.DisableDead();
        _pool.Release(unit);
    }
}