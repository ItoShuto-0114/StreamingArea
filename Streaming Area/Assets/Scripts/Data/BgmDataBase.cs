using UnityEngine;

[System.Serializable]
public class BgmData : ISoundData
{
    [SerializeField] private string _key;
    [SerializeField] private AudioClip _clip;

    public string key => _key;
    public AudioClip clip => _clip;
}

[CreateAssetMenu(fileName = "BgmDatabase", menuName = "ScriptableObject/BGMDatabase")]
public class BgmDataBase : SoundDataBase<BgmData> { }
