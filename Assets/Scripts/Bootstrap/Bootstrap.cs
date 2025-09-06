using System;
using System.Collections.Generic;
using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private UnitItem _unitItem;
    [SerializeField] private List<UnitConfig> _playerConfigs;
    [SerializeField] private List<UnitConfig> _enemyConfigs;
    [SerializeField] private PoolSettings _poolSettings;
    [SerializeField] private SpawnManagerUi _spawnManagerUi;
    [SerializeField] private BaseFactory _baseFactory;
    [SerializeField] private BuildingItem _buildingItem;
    [SerializeField] private GameOver _gameOver;
    [SerializeField] private Transform _playerLeft;
    [SerializeField] private Transform _playerRight;
    [SerializeField] private Transform _enemyRight;
    [SerializeField] private Transform _enemyLeft;
    [SerializeField] private Transform _basePosition;

    private SpawnManager _spawnManager;
    private UnitFactory _unitFactory;
    private ObjectPool<UnitItem> _unitPool;

    private void Awake()
    {
        _unitPool = new(_unitItem, _poolSettings);
        _unitFactory = new(_unitPool, _playerConfigs, _enemyConfigs);
        
        _baseFactory.Init(_buildingItem);
        _spawnManager = new();
        _spawnManager.Init(_unitFactory, _baseFactory);
        _spawnManagerUi.Init(_spawnManager, _playerLeft, _playerRight, _enemyLeft, _enemyRight);
        
        BuildingItem spawnedBase = _spawnManager.SpawnBase(_basePosition);
        _gameOver.Init(spawnedBase);
    }
}