using System;
using UnityEngine;

[Serializable]
public class SuperChat
{
    public string SuperChatText => _superChatText;
    public int Money => _money;
    
    [SerializeField,TextArea] string _superChatText;
    [SerializeField]int _money;
}
