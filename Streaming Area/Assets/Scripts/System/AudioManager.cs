using UnityEngine;

// Singleton を継承する
public class AudioManager : Singleton<AudioManager>
{
    [Header("音を鳴らすコンポーネント")]
    [SerializeField] private AudioSource _bgmSource;
    [SerializeField] private AudioSource _seSource;
    [SerializeField] private AudioSource _voiceSource;

    [Header("音データ一覧")]
    [SerializeField] private BgmDataBase _bgmDataBase;
    [SerializeField] private SeDataBase _seDataBase;
    [SerializeField] private VoiceDataBase _voiceDataBase;

    [Header("音量設定")]
    [SerializeField, Range(0f, 1f)] private float _bgmVol = 1f;
    [SerializeField, Range(0f, 1f)] private float _seVol = 1f;
    [SerializeField, Range(0f, 1f)] private float _voiceVol = 1f;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this) return;
        // 音量を設定する
        SetBGMVolume(_bgmVol);
        SetSEVolume(_seVol);
        LiveNovelAssetLoader.VoiceClipResolver = GetVoice;
    }

    // BGMを再生する
    public void PlayBGM(string key)
    {
        if (!_bgmDataBase.TryGet(key,out var data))
        {
            Debug.LogWarning($"BGMが見つかりません{key}");
            return;
        }

        // すでに同じBGMが流れているなら、頭からやり直さない
        if (_bgmSource.clip == data.clip && _bgmSource.isPlaying) return;

        _bgmSource.clip = data.clip;
        _bgmSource.loop = true;
        _bgmSource.Play();
    }

    // BGMを止める
    public void StopBGM()
    {
        _bgmSource.Stop();
    }

    // SE（効果音）を再生する
    public void PlaySE(string key)
    {
        if (!_seDataBase.TryGet(key, out var data))
        {
            Debug.LogWarning($"SEが見つかりません{key}");
            return;
        }
        _seSource.PlayOneShot(data.clip);
    }

    public void PlayVoice(string key)
    {
        if (!_voiceDataBase.TryGet(key,out var data))
        {
            Debug.LogWarning($"ボイスが見つかりません: {key}");
            return;
        }
        _voiceSource.Stop();
        _voiceSource.clip = data.clip;
        _voiceSource.Play();
    }

    public AudioClip GetVoice(string key)
    {
        return _voiceDataBase.TryGet(key,out var data) ? data.clip : null;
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

    public void SetVoiceVolume(float volume)
    {
        _voiceSource.volume = volume;
        _voiceVol = volume;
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

    public float GetVoiceVolume()
    {
        return _voiceVol;
    }
}