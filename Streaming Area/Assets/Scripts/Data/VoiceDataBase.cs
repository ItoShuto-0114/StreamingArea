using UnityEngine;

[System.Serializable]
public class VoiceData : ISoundData
{
    [SerializeField] private string _key;
    [SerializeField] private AudioClip _clip;

    public string key => _key;
    public AudioClip clip => _clip;
}

[CreateAssetMenu(fileName = "VoiceDatabase", menuName = "ScriptableObject/VoiceDatabase")]
public class VoiceDataBase : SoundDataBase<VoiceData> { }
