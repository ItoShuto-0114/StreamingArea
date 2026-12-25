using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LiveCommentUI : MonoBehaviour
{
    [SerializeField] LiveCommentDatabase _commentData;
    [SerializeField]SuperChatDataBase _superchatData;
    [SerializeField] float _slowInterval = 4.0f;
    [SerializeField] float _fastInterval = 0.5f;
    [SerializeField] int _commentCount = 5;
    [SerializeField] Transform _root;
    [SerializeField] TextMeshProUGUI _commentUi;
    float _timer;
    ComboCounter _counter;

    IEnumerator Start()
    {
        var player = FindFirstObjectByType<Player>();
        while (player != null && player.ComboCounter == null) yield return null;
        if (player == null) yield break;
        _counter = player.ComboCounter;
    }

    void Update()
    {
        if (_counter == null) return;

        float interval = Mathf.Lerp(_slowInterval, _fastInterval, _counter.Ratio);
        _timer += Time.deltaTime;
        if (_timer < interval) return;
        _timer = 0f;

        string comment = PickNext();
        if (comment == null)
        {
            Debug.LogWarning("コメントのデータがありません");
            return;
        }
        Show(comment);
    }
    string PickLiveComments()
    {
        var commentlist = new List<LiveComment>();
        foreach(var c in _commentData.Comments)
            if(c.CommentState == CommentState.Normal)
            {
                commentlist.Add(c);
            }
        if(commentlist.Count == 0)
        {
            return null;
        }
        return commentlist[Random.Range(0, commentlist.Count)].Text;
    }
    string PickNext()
    {
        float chance = Mathf.Lerp(_superchatData.SuperMin, _superchatData.SuperMax, _counter.Ratio);
        if(_superchatData.SuperChats.Count>0&&Random.value<chance)
        {
            var SuparChat = _superchatData.SuperChats[Random.Range(0, _superchatData.SuperChats.Count)];
            GameManager.Instance.userData.TotalMoney += SuparChat.Money;
            return $"<color=#FFD700>¥{SuparChat.Money} {SuparChat.SuperChatText}</color>";
        }
        else
        {
            return PickLiveComments();
        }
    }
    void Show(string text)
    {
        var CommentText = Instantiate(_commentUi, _root);
        CommentText.text = text;
        if(_commentCount<_root.childCount)
        {
            Destroy(_root.GetChild(0).gameObject);
        }
    }
}
