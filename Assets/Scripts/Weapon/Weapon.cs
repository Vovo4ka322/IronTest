using System;
using System.Collections;
using UnityEngine;

public class Weapon
{
    private readonly Bullet _bulletPrefab;
    private readonly ObjectPool<Bullet> _pool;
    private readonly Transform _firePoint;
    private readonly Func<Vector2> _getDirection;
    private readonly float _bulletSpeed;
    private readonly int _damage;
    private readonly float _maxDistance;
    private readonly float _shotInterval;
    private readonly int _magSize;
    private readonly float _reloadTime;
    private readonly int _ownerLayer;
    private int _currentAmmo;
    private readonly int _minAmmoCount = 8;
    private readonly int _maxPoolSize = 30;

    public Weapon(Bullet bulletPrefab, Transform firePoint, Func<Vector2> getDirection, float bulletSpeed, 
        int damage, float maxDistance, float rateFire, int ammoCount, float reloadTime, int ownerLayer)
    {
        _bulletPrefab = bulletPrefab;
        _pool = new ObjectPool<Bullet>(_bulletPrefab, new PoolSettings(_minAmmoCount, _maxPoolSize, false));
        _firePoint = firePoint;
        _getDirection = getDirection;

        _bulletSpeed = bulletSpeed;
        _damage = damage;
        _maxDistance = maxDistance;
        
        _shotInterval = rateFire > 0 ? 1f / rateFire : 0.2f;

        _magSize = Mathf.Max(1, ammoCount);
        _reloadTime = Mathf.Max(0, reloadTime);
        _currentAmmo = _magSize;
        _ownerLayer = ownerLayer;
    }

    public IEnumerator StartShoot()
    {
        WaitForSeconds waitBetweenShots = new (_shotInterval);
        
        while (true)
        {
            if (_currentAmmo <= 0)
            {
                Debug.Log("Reloading...");
                
                yield return new WaitForSeconds(_reloadTime);
                
                _currentAmmo = _magSize;
            }

            Shoot();
            
            _currentAmmo--;

            yield return waitBetweenShots;
        }
    }

    private void Shoot()
    {
        Vector3 direction = _getDirection();
        if (direction.sqrMagnitude < 0.0001f)
            direction = _firePoint.right;

        direction = direction.normalized;

        Bullet bullet = _pool.Get();
        
        if (bullet == null)
            return;

        const float offset = 0.5f;
        
        Vector3 spawnPos = _firePoint.position + direction * offset;
        bullet.transform.position = spawnPos;

        bullet.Init(direction, _bulletSpeed, _damage, _maxDistance, _pool, _ownerLayer);
    }
}