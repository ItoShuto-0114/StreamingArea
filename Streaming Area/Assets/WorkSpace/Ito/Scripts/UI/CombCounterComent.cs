using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CombCounterComent : MonoBehaviour
{
    [SerializeField]TextMeshProUGUI _text;
    ComboCounter _counter;
    [SerializeField] int _maxComent = 3;
    [SerializeField] Transform _content;
    [SerializeField] float _lifetime = 3f;
    [SerializeField] Image _maxFeverImage;
    float _maxFever;
    float _currentFever;
    IEnumerator Start()
    { 
        var player = FindFirstObjectByType<Player>();
        while (player != null && player.ComboCounter == null)
        {
            yield return null;
        }
        if (player == null) yield break;
        _counter = player.ComboCounter;
        _maxFever = GameManager.Instance.FeverLimit;
        _counter.OnFeverChanged += FeverComment;
    }
   public void FeverComment(float point, string reason)
    {
        var text = Instantiate(_text, _content);
        Debug.Log(reason);
        if (point >= 0)
        {
            text.text = "+" + point.ToString();
        }
        else
        {
            text.text = point.ToString();
        }
        Destroy(text.gameObject, _lifetime);
        if (_content.childCount > _maxComent)
            Destroy(_content.GetChild(0).gameObject);
        
    }
    void OnDestroy()
    {
        if (_counter != null) _counter.OnFeverChanged -= FeverComment;
    }
}
