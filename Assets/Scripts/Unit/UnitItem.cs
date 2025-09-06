using System;
using UnityEngine;

public class UnitItem : MonoBehaviour, IDamageable
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private CircleCollider2D _circleCollider2D;
    [SerializeField] private DetectionZone _detectionZone;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private ParticleSystem _particleSystem;

    private Weapon _weapon;
    private Coroutine _shootCoroutine;
    private Coroutine _moveCoroutine;
    private BuildingItem _currentBuilding;
    private UnitMovement _movement;
    private Transform _baseTarget;
    private Transform _currentTarget;
    private Vector3 _firePointPosition;

    public event Action<UnitItem> OnUnitDead;

    public Health Health { get; private set; }

    public UnitConfig UnitConfig { get; private set; }

    public UnitType Type { get; private set; }

    public int OwnerLayer => gameObject.layer;

    public void Init(UnitConfig config, Transform baseTarget)
    {
        if (_firePoint != null)
            _firePointPosition = _firePoint.localPosition;

        UnitConfig = config;
        Health = new Health();
        Health.SetMaxValue(config.HealthValue);

        _movement = new UnitMovement();
        _baseTarget = baseTarget;

        _detectionZone.Init(this, config.Range);
        _detectionZone.OnTargetEntered += OnTargetEntered;
        _detectionZone.OnTargetExited += OnTargetExited;
        _detectionZone.OnBuildingEntered += OnBuildingEntered;

        _weapon = new Weapon(_bulletPrefab, _firePoint, GetAimDirection, config.BulletSpeed, config.Damage,
            config.MaxDistance, config.RateFire, config.AmmoCount, config.ReloadTime, gameObject.layer);

        if (Type == UnitType.Enemy && _baseTarget != null)
            _moveCoroutine = StartCoroutine(_movement.StartMove(transform, _baseTarget, config.MovementSpeed));
    }

    public void EnableDead() => Health.OnDead += Dead;

    public void DisableDead() => Health.OnDead -= Dead;


    public void ApplyDamage(int damage)
    {
        Health.Lose(damage);
        _particleSystem.Play();
    }

    public void SetType(UnitType type) => Type = type;
    public void SetColor(Color color) => _spriteRenderer.color = color;

    public void SetFlip(bool flip)
    {
        _spriteRenderer.flipX = flip;

        Vector3 position = _firePointPosition;
        position.x = Mathf.Abs(position.x) * (flip ? -1f : 1f);
        _firePoint.localPosition = position;
    }

    private void Dead()
    {
        if (_moveCoroutine != null)
        {
            StopCoroutine(_moveCoroutine);
            _moveCoroutine = null;
        }

        if (_shootCoroutine != null)
        {
            StopCoroutine(_shootCoroutine);
            _shootCoroutine = null;
        }

        if (_detectionZone != null)
        {
            _detectionZone.OnTargetEntered -= OnTargetEntered;
            _detectionZone.OnTargetExited -= OnTargetExited;
            _detectionZone.OnBuildingEntered -= OnBuildingEntered;
        }

        OnUnitDead?.Invoke(this);
    }

    private void OnBuildingEntered(BuildingItem building)
    {
        if (Type != UnitType.Enemy)
            return;

        _currentBuilding = building.transform != null ? building : null;

        if (_moveCoroutine != null)
        {
            StopCoroutine(_moveCoroutine);

            _moveCoroutine = null;
        }

        if (_shootCoroutine == null)
            _shootCoroutine = StartCoroutine(_weapon.StartShoot());
    }

    private void OnTargetEntered(UnitItem enemy)
    {
        _currentTarget = enemy.transform;

        if (_moveCoroutine != null)
        {
            StopCoroutine(_moveCoroutine);

            _moveCoroutine = null;
        }

        if (_shootCoroutine == null)
            _shootCoroutine = StartCoroutine(_weapon.StartShoot());
    }

    private void OnTargetExited(UnitItem enemy)
    {
        if (_currentTarget == enemy.transform)
            _currentTarget = null;

        if (!_detectionZone.HasTargets && !_detectionZone.HasBuilding)
        {
            if (_shootCoroutine != null)
            {
                StopCoroutine(_shootCoroutine);

                _shootCoroutine = null;
            }

            if (Type == UnitType.Enemy && _baseTarget != null && _moveCoroutine == null)
                _moveCoroutine = StartCoroutine(_movement.StartMove(transform, _baseTarget, UnitConfig.MovementSpeed));
        }
    }

    private Vector2 GetAimDirection()
    {
        if (_currentTarget != null)
            return _currentTarget.position - _firePoint.position;

        if (Type == UnitType.Enemy && _detectionZone.HasBuilding)
        {
            BuildingItem building = _detectionZone.GetAnyBuilding();

            if (building != null)
                return building.transform.position - _firePoint.position;
        }

        if (Type == UnitType.Enemy && _baseTarget != null)
            return _baseTarget.position - _firePoint.position;

        return Vector2.zero;
    }
}