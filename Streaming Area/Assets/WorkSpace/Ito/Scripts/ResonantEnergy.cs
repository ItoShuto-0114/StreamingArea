using UnityEngine;

public class ResonantEnergy
{
    private float _currentEnergy;
    private float _maxenergy;

    public ResonantEnergy(float max)
    {
        _maxenergy = max;
    }
    public float Ratio
    {
        get { return _currentEnergy / _maxenergy; }
    }
    public bool IsFull
    {
        get { return _currentEnergy>=_maxenergy; }
    }
    public void AddResonantEnergy(float value)
    {
        _currentEnergy = Mathf.Clamp(_currentEnergy + value,0,_maxenergy);
        if(IsFull)
        {
            Debug.Log("‹¤Ua‚è”­“®‰Â”\!");
        }
    }
    public void Reset()
    {
        _currentEnergy = 0;
    }
}
