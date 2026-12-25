using System;
using UnityEngine;

public class ComboCounter
{
    UserData _data;
    float _maxFever;
    private float _currentScore;
    private float _feverRate = 1;
    public float CurrentScore => _currentScore;
    public float MaxFever => _maxFever;
    public float Ratio => _maxFever <= 0 ? 0 : _currentScore / _maxFever;
    public ComboCounter(float max, UserData data)
    {
        _maxFever = max;
        _data = data;
        if (_data != null) _data.CurrentFever = 0;
    }
    public void AddFever(float value, string reason)
    {
        _currentScore = Mathf.Clamp(_currentScore + value * _feverRate, 0, _maxFever);
        if (_data != null)
        {
            _data.CurrentFever = _currentScore;
            if (_currentScore > _data.MaxFever) _data.MaxFever = _currentScore;
        }
        OnFeverChanged?.Invoke(value * _feverRate, reason);
    }
    public void SetFeverRate(float feverrate)
    {
        _feverRate = feverrate;
    }
    public event Action<float, string> OnFeverChanged;
}