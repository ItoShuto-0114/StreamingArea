using System;
using UnityEngine;
public enum CommentState
{
    None,
    Idle,
    Normal,
}
[Serializable]
public class LiveComment
{
    public string Text => _text;
    public CommentState CommentState => _state;

    [SerializeField,TextArea] string _text;
    [SerializeField]CommentState _state;
}
