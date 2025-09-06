using System;
using UnityEngine;

public class Health
{
    private int _currentValue;
    private int _maxValue;

    public event Action<int> OnChanged;
    public event Action OnDead;

    public bool IsDead => _currentValue <= 0;

    public void SetMaxValue(int maxValue)
    {
        _maxValue = maxValue;
        _currentValue = _maxValue;
    }

    public void Lose(int damage)
    {
        if (IsDead)
            return;

        _currentValue = Mathf.Clamp(_currentValue - damage, 0, _maxValue);

        OnChanged?.Invoke(_currentValue);

        if (IsDead)
            OnDead?.Invoke();
    }
}