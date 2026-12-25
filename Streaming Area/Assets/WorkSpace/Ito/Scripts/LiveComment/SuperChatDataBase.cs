using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = ("SuperChatData"))]
public class SuperChatDataBase : ScriptableObject
{
    [SerializeField] float _superMin = 0.02f;
    [SerializeField] float _superMax = 0.2f;
    public float SuperMin => _superMin;
    public float SuperMax => _superMax;
    [SerializeField] private List<SuperChat> _superChatData = new();
    public IReadOnlyList<SuperChat> SuperChats => _superChatData;

}
