using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// コードから Play(key)を呼ぶ(動作確認だけなら playOnStartId にIDを入れる)
///
/// クリック等の入力は使わず、すべてボイスの再生時間を基準に進行する
/// </summary>
public class LiveNovel : MonoBehaviour
{
    [Header("データ")]
    [SerializeField] private LiveNovelDataBase database;

    [Header("表示")]
    [SerializeField] private Image portraitImage;
    [SerializeField] private TMP_Text bodyText;

    [Header("1秒あたりの表示文字数。0以下なら一括表示")]
    [SerializeField] private float charsPerSecond = 30f;

    [Header("ボイスが終わってから次の行へ進むまでの秒数")]
    [SerializeField] private float gapAfterVoice = 0.3f;

    [Header("ボイスの無い行を表示しておく秒数(最小0.1秒)")]
    [SerializeField] private float silentLineSeconds = 2f;

    [Header("動作確認用")]
    [Tooltip("空でなければ Start 時に自動再生する")]
    [SerializeField] private string playOnStartId;

    /// <summary>シナリオを最後まで再生し終えたときに呼ばれる、引数はLiveNovelID</summary>
    public event Action<string> Finished;

    public bool IsPlaying { get; private set; }

    private LiveNovelData current;
    private int index;

    // ── 行ごとのタイムライン（すべて AudioSettings.dspTime の時刻、単位は秒）──
    private double lineStartDsp;                              // ボイス開始・本文表示開始の基準時刻
    private double lineEndDsp = double.PositiveInfinity;      // この秒数を過ぎたら次の行へ

    //------テキスト表示の状態管理用変数------
    private int totalChars;
    private bool textComplete;

    private void Start()
    {
        if (!string.IsNullOrEmpty(playOnStartId)) Play(playOnStartId);
    }

    private void Update()
    {
        if (!IsPlaying) return;

        double now = AudioSettings.dspTime;

        UpdateText(now);

        // 本文を出し切っていて、かつボイスの終了時刻を過ぎたら次の行へ
        if (textComplete && now >= lineEndDsp)
            AdvanceLine();
    }

    /// <summary>
    /// LiveNovelIDを指定して再生を開始
    /// </summary>
    /// <param name="novelId">LiveNovelIDを指定</param>
    public void Play(string novelId)
    {
        if (database == null)
        {
            Debug.LogError("[LiveNovelPlayer] LiveNovelDataBase が設定されていません", this);
            return;
        }
        if (!database.TryGet(novelId, out var data))
        {
            Debug.LogError($"[LiveNovelPlayer] LiveNovelID が見つかりません: {novelId}", this);
            return;
        }
        if (data.Lines.Count == 0)
        {
            Debug.LogWarning($"[LiveNovelPlayer] セリフが空です: {novelId}", this);
            return;
        }

        Stop();
        current = data;
        index = 0;
        IsPlaying = true;
        gameObject.SetActive(true);
        ShowLine(current.Lines[index]);
    }

    /// <summary>再生を中断する(Finishedは呼ばれない)</summary>
    public void Stop()
    {
        // 再生中のボイスはAudioManager側で管理されるため、ここでは止めない(後から修正して停止処理の呼び出しを追加予定)
        IsPlaying = false;
        current = null;
        lineEndDsp = double.PositiveInfinity;
    }

    private void ShowLine(LiveNovelLine line)
    {
        ShowPortrait(line.portraitId);

        // 再生時間取得のためクリップを先に読み込み(読み込み時間を開始時刻に含めない)
        AudioClip clip = LoadVoiceClip(line);
        bool hasVoice = line.HasVoice;

        // 再生を依頼する直前の時刻を基準にする、本文表示もこの時刻から始める
        lineStartDsp = AudioSettings.dspTime;

        // ボイスIDがあれば、再生時間用のクリップが取得できなくても再生は依頼する
        if (hasVoice)
            AudioManager.Instance.PlayVoice(line.voiceId);

        lineEndDsp = CalcLineEnd(clip, hasVoice);
        SetText(line.text);
    }

    /// <summary>この行の終了時刻(dspTime)を返す</summary>
    private double CalcLineEnd(AudioClip clip, bool hasVoice)
    {
        if (hasVoice && clip != null)
        {
            // clip.length(float)より誤差の少ない samples / frequency で再生時間を出す
            // samples が取れない場合（読み込み前など）は clip.length で代用する
            double duration = clip.samples > 0 && clip.frequency > 0
                ? (double)clip.samples / clip.frequency
                : clip.length;
            return lineStartDsp + duration + Math.Max(0f, gapAfterVoice);
        }

        // ボイスが無い行は、秒数で進める
        return lineStartDsp + Math.Max(0.1f, silentLineSeconds);
    }

    private void ShowPortrait(string portraitId)
    {
        if (portraitImage == null) return;

        Sprite sprite = LiveNovelAssetLoader.LoadPortrait(portraitId);
        if (sprite == null && !string.IsNullOrEmpty(portraitId))
            Debug.LogWarning($"[LiveNovelPlayer] 立ち絵が見つかりません: {portraitId}", this);

        portraitImage.sprite = sprite;
        portraitImage.enabled = sprite != null;
    }

    /// <summary>
    /// この行のボイスのクリップ(再生時間の取得用)を返す
    /// </summary>
    private AudioClip LoadVoiceClip(LiveNovelLine line)
    {
        if (!line.HasVoice) return null;

        AudioClip clip = LiveNovelAssetLoader.LoadVoice(line.voiceId);
        if (clip == null)
        {
            string reason = LiveNovelAssetLoader.VoiceClipResolver == null
                ? "LiveNovelAssetLoader.VoiceClipResolver が未設定です。AudioManager側で設定してください"
                : "VoiceDataBase にこのIDのクリップが見つかりません";
            Debug.LogWarning(
                $"[LiveNovelPlayer] ボイス「{line.voiceId}」の再生時間を取得できません（{reason}）。" +
                $"再生は依頼しますが、{Math.Max(0.1f, silentLineSeconds)}秒で次の行へ進みます", this);
        }
        return clip;
    }

    private void SetText(string text)
    {
        if (bodyText == null)
        {
            textComplete = true;
            return;
        }

        bodyText.text = text ?? string.Empty;
        bodyText.ForceMeshUpdate();
        totalChars = bodyText.textInfo.characterCount;

        if (charsPerSecond <= 0f || totalChars == 0)
        {
            CompleteText();
            return;
        }

        textComplete = false;
        bodyText.maxVisibleCharacters = 0;
    }

    /// <summary>ボイス開始時刻からの経過時間で、表示する文字数を決定</summary>
    private void UpdateText(double now)
    {
        if (textComplete || bodyText == null) return;

        double elapsed = now - lineStartDsp;
        if (elapsed <= 0) return;

        int visible = (int)Math.Min(totalChars, elapsed * charsPerSecond);
        if (visible >= totalChars)
        {
            CompleteText();
            return;
        }
        bodyText.maxVisibleCharacters = visible;
    }

    private void CompleteText()
    {
        if (bodyText != null) bodyText.maxVisibleCharacters = int.MaxValue;
        textComplete = true;
    }

    private void AdvanceLine()
    {
        index++;
        if (index >= current.Lines.Count)
        {
            Finish();
            return;
        }
        ShowLine(current.Lines[index]);
    }

    private void Finish()
    {
        string id = current != null ? current.NovelId : null;
        Stop();
        Finished?.Invoke(id);
    }
}