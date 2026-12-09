using System.Collections.Generic;
using UnityEngine;

// Singleton を継承する
public class AudioManager : Singleton<AudioManager>
{
    [Header("音を鳴らすコンポーネント")]
    [SerializeField] private AudioSource _bgmSource;
    [SerializeField] private AudioSource _seSource;

    [Header("音データ一覧")]
    [SerializeField] private SoundData _soundData;

    [Header("音量設定")]
    [SerializeField, Range(0f, 1f)] private float _bgmVol = 1f;
    [SerializeField, Range(0f, 1f)] private float _seVol = 1f;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this) return;
        // 音量を設定する
        SetBGMVolume(_bgmVol);
        SetSEVolume(_seVol);
    }

    // BGMを再生する
    public void PlayBGM(AudioClip clip)
    {
        if (clip == null) return;

        // すでに同じBGMが流れているなら、頭からやり直さない
        if (_bgmSource.clip == clip && _bgmSource.isPlaying) return;

        _bgmSource.clip = clip;
        _bgmSource.loop = true;
        _bgmSource.Play();
    }

    // Keyを指定してBGMを再生する
    public void PlayBGM(string key)
    {
        AudioClip clip = FindClip(key, true);
        PlayBGM(clip);
    }

    // BGMを止める
    public void StopBGM()
    {
        _bgmSource.Stop();
    }

    // SE（効果音）を再生する
    public void PlaySE(AudioClip clip)
    {
        if (clip == null) return;

        _seSource.PlayOneShot(clip);
    }

    // Keyを指定してSEを再生する
    public void PlaySE(string key)
    {
        AudioClip clip = FindClip(key, false);
        PlaySE(clip);
    }

    // 指定したキーからBGM/SEを探索する
    private AudioClip FindClip(string key, bool isBgm)
    {
        if (_soundData == null)
        {
            Debug.LogWarning("SoundData が設定されていません。");
            return null;
        }

        // BGM用リストとSE用リストのどちらを探すか決める
        List<SoundData.SoundItem> targetList;
        if (isBgm)
        {
            targetList = _soundData.bgmList;
        }
        else
        {
            targetList = _soundData.seList;
        }

        // リストを1つずつ見て、同じ key があるか探す
        foreach (SoundData.SoundItem item in targetList)
        {
            if (item.key == key)
            {
                if (item.clip == null)
                {
                    Debug.LogWarning($"キー '{key}' の AudioClip が空です。");
                }
                return item.clip;
            }
        }

        Debug.LogWarning($"キー '{key}' が見つかりませんでした。");
        return null;
    }

    // BGM音量を変更する
    public void SetBGMVolume(float volume)
    {
        _bgmSource.volume = volume;
        _bgmVol = volume;
    }

    // SE音量を変更する
    public void SetSEVolume(float volume)
    {
        _seSource.volume = volume;
        _seVol = volume;
    }

    // 現在のBGM音量を取得
    public float GetBGMVolume()
    {
        return _bgmVol;
    }

    // 現在のSE音量を取得
    public float GetSEVolume()
    {
        return _seVol;
    }
}