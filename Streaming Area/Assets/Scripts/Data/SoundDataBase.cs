using System.Collections.Generic;
using UnityEngine;

public interface ISoundData
{
    public string key { get; }
    public AudioClip clip { get; }
}

public abstract class SoundDataBase<T> : ScriptableObject where T : ISoundData
{
    [SerializeField] private List<T> _items = new List<T>();
    private Dictionary<string, T> _dictionary;
    public IReadOnlyList<T> Items => _items;

    private void BuildDictionary()
    {
        _dictionary = new Dictionary<string, T>(_items.Count);
        foreach (var item in _items)
        {
            if (string.IsNullOrEmpty(item.key))
            {
                Debug.LogWarning($"[{name}] IDが空のデータがあります");
                continue;
            }
            if (!_dictionary.TryAdd(item.key, item))
            {
                Debug.LogWarning($"[{name}] IDが重複しています: {item.key}");
            }
        }
    }

    public bool TryGet(string id, out T data)
    {
        if (_dictionary == null) BuildDictionary();
        return _dictionary.TryGetValue(id, out data);
    }

    private void OnValidate() { _dictionary = null; }
}