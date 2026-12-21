using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameResult
{
    None,
    Clear,
    GameOver
}
public class GameManager : Singleton<GameManager>
{
    [SerializeField]UserData _userData;
    public UserData userData {  get { return _userData; } }
    public GameResult Result { get; private set; } = GameResult.None;
    [Header("Å‘å”M‹¶’l"),SerializeField]private float _feverLimit;
    public float FeverLimit => _feverLimit;
    float _startTime;
    bool _isPlaying;
    public void ResultGame(GameResult result)
    {
        if (Result != GameResult.None) return;
        Result = result;
        if(_isPlaying)
        {
            if(result == GameResult.Clear)
            {
                _userData.ClearTime = Time.time - _startTime;
                _isPlaying = false;
            }
        }
        EnemyManager.Instance?.ResetState();
        SceneController.Instance.SceneChanger("Result");
    }
    public void StartStage()
    {
        ResetResult();
        _startTime = Time.time;
        _isPlaying = true;
    }
    public void ResetResult()
    {
        Result = GameResult.None;
        _userData.ResetData();
    }

}
