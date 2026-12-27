using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
#endif

/// <summary>
/// LiveNovelData（独立したScriptableObject）への参照を一覧で持ち、IDから引けるようにする。
/// エディタ上では、CSV(TextAsset)から LiveNovelData のアセットを作成・更新する。
/// </summary>
[CreateAssetMenu(menuName = "LiveNovel/DataBase", fileName = "LiveNovelDataBase")]
public class LiveNovelDataBase : ScriptableObject
{
    [Header("LiveNovelData 一覧(CSV取り込みで自動更新)")]
    [SerializeField] private List<LiveNovelData> novels = new List<LiveNovelData>();

    private Dictionary<string, LiveNovelData> dict;

    public IReadOnlyList<LiveNovelData> Novels => novels;

    public bool TryGet(string novelId, out LiveNovelData data)
    {
        if (dict == null) BuildDictionary();
        return dict.TryGetValue(novelId, out data);
    }

    public LiveNovelData Get(string novelId)
    {
        if (TryGet(novelId, out var data)) return data;
        Debug.LogError($"[LiveNovelDataBase] LiveNovelID が見つかりません: {novelId}", this);
        return null;
    }

    public bool Contains(string novelId)
    {
        if (dict == null) BuildDictionary();
        return dict.ContainsKey(novelId);
    }

    private void BuildDictionary()
    {
        dict = new Dictionary<string, LiveNovelData>();
        foreach (var n in novels)
        {
            if (n == null) continue;
            if (!dict.TryAdd(n.NovelId, n))
                Debug.LogError($"[LiveNovelDataBase] LiveNovelID が重複しています: {n.NovelId}", this);
        }
    }

    private void OnEnable()
    {
        dict = null;
    }

#if UNITY_EDITOR
    [Header("------ここからエディタ専用設定------")]
    [Header("取り込み設定")]
    [Tooltip("スプレッドシートから書き出したCSV")]
    [SerializeField] private TextAsset source;

    [Header("LiveNovelDataの出力先フォルダ、未指定の場合このアセットと同じフォルダ")]
    [SerializeField] private DefaultAsset outputFolder;

    [SerializeField, TextArea(2, 10)] private string importLog;
    [SerializeField, HideInInspector] private string importedHash;

    /// <summary>CSVの中身が変わった状態でアセットが読み込まれた時に自動で取り込む。</summary>
    private void OnValidate()
    {
        if (source == null) return;
        if (ComputeHash(source.text) == importedHash) return;

        // OnValidate中はアセット操作が不安定なので、次のエディタ更新で実行する
        EditorApplication.delayCall -= Reload;
        EditorApplication.delayCall += Reload;
    }

    /// <summary>
    /// CSVを読み込み、シナリオごとに LiveNovelData のアセットを作成・更新する。
    /// インスペクター右上「?」から手動実行できる。
    /// </summary>
    [ContextMenu("Reload From CSV")]
    public void Reload()
    {
        if (this == null || source == null) return;

        string dbPath = AssetDatabase.GetAssetPath(this);
        if (string.IsNullOrEmpty(dbPath)) return;

        string text = source.text;
        importedHash = ComputeHash(text); //同じCSVでエラーが出続けても連続実行しない

        //パース+検証(ここでエラーがあれば、アセットには一切触らない)
        List<string> errors = new List<string>();
        List<string> warnings = new List<string>(); //アセット未配置など、取り込みは止めない
        List<(string id, List<LiveNovelLine> lines)> parsed = LiveNovelCsvParser.Parse(
            text,
            errors,
            warnings,
            portraitExists: id => LiveNovelAssetLoader.LoadPortrait(id) != null);

        if (errors.Count == 0)
        {
            //IDはファイル名になるので、使用できない文字を弾く
            char[] invalid = Path.GetInvalidFileNameChars();
            foreach (var (id, _) in parsed)
            {
                if (id.IndexOfAny(invalid) >= 0)
                    errors.Add($"LiveNovelID「{id}」にファイル名に使えない文字が含まれています");
            }
        }

        if (errors.Count > 0)
        {
            importLog = string.Join("\n", errors);
            Debug.LogError($"[LiveNovelDataBase] 取り込み失敗（既存データはそのままです）:\n{importLog}", this);
            EditorUtility.SetDirty(this);
            return;
        }

        //既存の LiveNovelData をIDで引けるようにする
        Dictionary<string,LiveNovelData> byId = new Dictionary<string, LiveNovelData>();
        List<LiveNovelData> legacySubAssets = new List<LiveNovelData>();
        foreach (var n in novels)
        {
            if (n == null) continue;
            if (AssetDatabase.IsSubAsset(n)) { legacySubAssets.Add(n); continue; }
            byId.TryAdd(n.NovelId, n);
        }

        //シナリオごとに LiveNovelData アセットを作成 or 更新
        string folder = ResolveOutputFolder(dbPath);
        HashSet<string> parsedIds = new HashSet<string>();
        int created = 0, updated = 0;

        foreach (var (id, lines) in parsed)
        {
            parsedIds.Add(id);

            if (byId.TryGetValue(id, out var data))
            {
                updated++;
            }
            else
            {
                string assetPath = $"{folder}/{id}.asset";
                data = AssetDatabase.LoadAssetAtPath<LiveNovelData>(assetPath); //リストから外れていた同名アセットを再利用
                if (data != null)
                {
                    updated++;
                }
                else
                {
                    data = CreateInstance<LiveNovelData>();
                    AssetDatabase.CreateAsset(data, assetPath);
                    created++;
                }
                byId[id] = data;
            }
            data.Setup(id, lines);
        }

        foreach (var legacy in legacySubAssets)
        {
            AssetDatabase.RemoveObjectFromAsset(legacy);
            DestroyImmediate(legacy, true);
        }

        //DBのリストを更新(CSV順)、CSVに無いIDのアセットは削除せずリストに残す
        List<LiveNovelData> result = parsed.Select(p => byId[p.id]).ToList();
        List<LiveNovelData> notInCsv = novels.Where(n => n != null && !parsedIds.Contains(n.NovelId)).ToList();
        result.AddRange(notInCsv);
        novels = result;
        dict = null;

        importLog = $"OK: 新規{created}本・更新{updated}本（出力先: {folder}）";
        if (warnings.Count > 0)
        {
            string detail = string.Join("\n", warnings);
            importLog += $"\n警告: アセットが見つからない行が{warnings.Count}件あります（取り込みは完了しています）:\n{detail}";
            Debug.LogWarning($"[LiveNovelDataBase] アセットが見つからない行があります:\n{detail}", this);
        }
        if (notInCsv.Count > 0)
        {
            string names = string.Join(", ", notInCsv.Select(n => n.NovelId));
            importLog += $"\n注意: CSVに無いシナリオがリストに残っています（削除はしません）: {names}";
            Debug.LogWarning($"[LiveNovelDataBase] CSVに無いシナリオがリストに残っています: {names}", this);
        }

        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
        Debug.Log($"[LiveNovelDataBase] {importLog}", this);
    }

    private string ResolveOutputFolder(string dbPath)
    {
        if (outputFolder != null)
        {
            string specified = AssetDatabase.GetAssetPath(outputFolder);
            if (AssetDatabase.IsValidFolder(specified)) return specified;
        }

        string parent = Path.GetDirectoryName(dbPath).Replace('\\', '/');
        string defaultPath = parent + "/Novels";
        if (!AssetDatabase.IsValidFolder(defaultPath))
            AssetDatabase.CreateFolder(parent, "Novels");
        return defaultPath;
    }

    private static string ComputeHash(string s)
    {
        using (MD5 md5 = MD5.Create())
        {
            byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(s ?? string.Empty));
            return System.BitConverter.ToString(bytes);
        }
    }
#endif
}