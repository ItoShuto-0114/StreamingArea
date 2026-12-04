using UnityEngine;

// Singleton を継承する
public class AudioManager : Singleton<AudioManager>
{
    [Header("音を鳴らすコンポーネント")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource seSource;

    // BGMを再生する
    public void PlayBGM(AudioClip clip)
    {
        if (clip == null) return;

        // すでに同じBGMが流れているなら、頭からやり直さない
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    // BGMを止める
    public void StopBGM()
    {
        bgmSource.Stop();
    }

    // SE（効果音）を再生する
    public void PlaySE(AudioClip clip)
    {
        if (clip == null) return;

        seSource.PlayOneShot(clip);
    }
}