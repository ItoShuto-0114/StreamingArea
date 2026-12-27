using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class LiveNovelLine
{
    public string portraitId;   // 立ち絵ID
    public string voiceId;      // ボイスID(未設定の場合、ボイスなし)
    [TextArea(1, 4)]
    public string text;         // テキスト

    public bool HasVoice => !string.IsNullOrEmpty(voiceId);
}

[CreateAssetMenu(fileName = "LiveNovelData", menuName = "ScriptableObject/LiveNovelData")]
public class LiveNovelData : ScriptableObject
{
    [SerializeField] private string novelId;
    [SerializeField] private List<LiveNovelLine> lines = new List<LiveNovelLine>();

    public string NovelId => string.IsNullOrEmpty(novelId) ? name : novelId;
    public IReadOnlyList<LiveNovelLine> Lines => lines;

#if UNITY_EDITOR
    public void Setup(string id, List<LiveNovelLine> newLines)
    {
        novelId = id;
        lines = newLines;
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}
