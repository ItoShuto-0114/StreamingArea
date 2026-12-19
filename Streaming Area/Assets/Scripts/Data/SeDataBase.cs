using UnityEngine;

[System.Serializable]
public class SeData : ISoundData
{
    [SerializeField] private string _key;
    [SerializeField] private AudioClip _clip;

    public string key => _key;

    public AudioClip clip => _clip;
}

[CreateAssetMenu(fileName = "SeDatabase", menuName = "ScriptableObject/SEDatabase")]
public class SeDataBase : SoundDataBase<SeData> { }
