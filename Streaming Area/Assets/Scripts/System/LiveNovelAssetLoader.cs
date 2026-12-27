using System;
using UnityEngine;

/// <summary>
/// 立ち絵・ボイスを引く。
///
/// 立ち絵: Resources/LiveNovel/Portraits/{立ち絵ID} から読む(Texture Type: Sprite)(後から修正予定)
/// ボイス: 再生は AudioManager(VoiceDataBase)が行う。ここでは「再生時間を知るため」に、
///           IDからAudioClipを引く処理を VoiceClipResolver 経由で AudioManager 側から受け取る。
/// </summary>
public static class LiveNovelAssetLoader
{
    public const string PortraitFolder = "LiveNovel/Portraits/";

    /// <summary>
    /// ボイスIDからAudioClipを返す処理。AudioManager の Awake などで設定する。
    /// 例: LiveNovelAssetLoader.VoiceClipResolver = id => voiceDataBase.GetClip(id);
    /// 未設定、または null を返した場合、その行は LiveNovelPlayer の silentLineSeconds で進む
    /// </summary>
    public static Func<string, AudioClip> VoiceClipResolver;

    public static Sprite LoadPortrait(string portraitId)
    {
        if (string.IsNullOrEmpty(portraitId)) return null;
        return Resources.Load<Sprite>(PortraitFolder + portraitId);
    }

    public static AudioClip LoadVoice(string voiceId)
    {
        if (string.IsNullOrEmpty(voiceId)) return null;
        return VoiceClipResolver?.Invoke(voiceId);
    }
}