using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Vector3 _direction;
    private float _speed;
    private int _damage;
    private float _maxDistance;
    private ObjectPool<Bullet> _pool;
    private Coroutine _flyRoutine;
    private Vector3 _startPos;
    
    public void Init(Vector3 direction, float speed, int damage, float maxDistance, ObjectPool<Bullet> pool, int ownerLayer)
    {
        _direction = direction.normalized;
        _speed = speed;
        _damage = damage;
        _maxDistance = maxDistance;
        _pool = pool;

        gameObject.layer = ownerLayer;

        if (_direction.sqrMagnitude > 0.0001f)
            transform.right = _direction;

        _startPos = transform.position;
        
        if (_flyRoutine != null)
            StopCoroutine(_flyRoutine);

        _flyRoutine = StartCoroutine(Fly());
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) 
            return;

        if (other.TryGetComponent(out IDamageable damageable))
        {
            if (damageable.OwnerLayer == gameObject.layer)
                return;

            damageable.ApplyDamage(_damage);
        }

        ReturnToPool();
    }

    private IEnumerator Fly()
    {
        float distanceTravelled = 0f;

        while (distanceTravelled < _maxDistance)
        {
            float step = _speed * Time.deltaTime;
            transform.position += _direction * step;
            distanceTravelled = Vector3.Distance(_startPos, transform.position);
            yield return null;
        }

        ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (_flyRoutine != null)
        {
            StopCoroutine(_flyRoutine);
            _flyRoutine = null;
        }

        _pool.Release(this);
    }
}
