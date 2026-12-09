using TMPro;
using UnityEngine;

public class ResultUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _resultText;
    [SerializeField] TextMeshProUGUI _timerText;
    [SerializeField] TextMeshProUGUI _commentCount;
    [SerializeField] TextMeshProUGUI _maxFeverText;
    [SerializeField] TextMeshProUGUI _maxMoneyText;
    void Start()
    {
        var data = GameManager.Instance?.userData;
        _resultText.text = GameManager.Instance?.Result == GameResult.Clear ? "Game Clear" : "Game Over";
        _timerText.text = GameManager.Instance?.Result == GameResult.Clear ?"ClearTime:" + data.ClearTime.ToString() :"LifeTime" + data.ClearTime.ToString();
        _commentCount.text ="MaxComment :" + data.MaxComment.ToString();
        _maxFeverText.text = "MaxFever :" + data.MaxFever.ToString();
        _maxMoneyText.text = "TortalMoney :" + data.TotalMoney.ToString();

    }
}
