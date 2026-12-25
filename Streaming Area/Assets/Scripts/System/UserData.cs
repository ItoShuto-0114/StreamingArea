using UnityEngine;

[System.Serializable]
public class UserData
{
    public float ClearTime;
    public int MaxComment;
    public float MaxFever;
    public float CurrentFever;
    public float TotalMoney;

    public void ResetData()
    {
        CurrentFever = 0;
        MaxFever = 0;
    }

}
