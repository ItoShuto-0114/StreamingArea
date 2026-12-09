using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SoundData", menuName = "ScriptableObject/SoundData")]
public class SoundData : ScriptableObject
{
    [System.Serializable]
    public class SoundItem
    {
        public string key;
        public AudioClip clip;
    }

    // BGMとSEの名前・オーディオクリップをまとめたリスト
    public List<SoundItem> bgmList = new List<SoundItem>();
    public List<SoundItem> seList = new List<SoundItem>();
}