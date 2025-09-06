using UnityEngine;
using UnityEngine.UI;

public class SpawnManagerUi : MonoBehaviour
{
    [SerializeField] private Button _spawnButtonLeftEnemyUnit;
    [SerializeField] private Button _spawnButtonRightEnemyUnit;
    [SerializeField] private Button _spawnButtonRightPlayerUnit;
    [SerializeField] private Button _spawnButtonLeftPlayerUnit;

    private int _playerIndex = 7;
    private int _enemyIndex = 6;
    
    public void Init(SpawnManager spawnManager, Transform leftPlayer, Transform rightPlayer, Transform leftEnemy, Transform rightEnemy)
    {
        _spawnButtonLeftEnemyUnit.onClick.AddListener(
            () => spawnManager.SpawnUnit(_enemyIndex, Color.red, true,  UnitType.Enemy, leftEnemy));
        _spawnButtonRightEnemyUnit.onClick.AddListener(
            () => spawnManager.SpawnUnit(_enemyIndex, Color.red, false, UnitType.Enemy, rightEnemy));
        _spawnButtonLeftPlayerUnit.onClick.AddListener(
            () => spawnManager.SpawnUnit(_playerIndex, Color.white, false, UnitType.Player, leftPlayer));
        _spawnButtonRightPlayerUnit.onClick.AddListener(
            () => spawnManager.SpawnUnit(_playerIndex, Color.white, true,  UnitType.Player, rightPlayer));
    }
}