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
    public void ResultGame(GameResult result)
    {
        if (Result != GameResult.None) return;
        Result = result;
        EnemyManager.Instance?.ResetState();
        SceneController.Instance.SceneChanger("Result");
    }
    public void ResetResult()
    {
        Result = GameResult.None;
        //_userData = new();
    }
}
