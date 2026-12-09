using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName =("LiveCommentData"))]
public class LiveCommentDatabase : ScriptableObject
{
    [SerializeField] private List<LiveComment> _liveCommentData = new();
}
