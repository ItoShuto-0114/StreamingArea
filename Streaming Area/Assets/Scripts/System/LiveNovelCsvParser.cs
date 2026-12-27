#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;

/// <summary>
/// スプレッドシートから書き出したCSV/TSVを LiveNovelLine のリストに変換する(エディタ専用)
/// 列は見出し名で特定（LiveNovelID / 立ち絵ID / ボイスID / テキスト）。列順は自由
/// LiveNovelID は「シナリオの先頭行だけ」に書く方式。空欄なら直前のIDを引き継ぐ
/// ダブルクォート囲みとセル内改行に対応。
/// </summary>
public static class LiveNovelCsvParser
{
    private const string ColNovelId = "LiveNovelID";
    private const string ColPortrait = "立ち絵ID";
    private const string ColVoice = "ボイスID";
    private const string ColText = "テキスト";

    /// <param name="warnings">アセットが見つからない行の記録先。取り込みは止めず、警告として扱う。</param>
    /// <param name="portraitExists">立ち絵IDに対応するアセットが存在するか。nullなら確認しない。</param>
    public static List<(string id, List<LiveNovelLine> lines)> Parse(
        string csv,
        List<string> errors,
        List<string> warnings = null,
        System.Func<string, bool> portraitExists = null)
    {
        List<(string id, List<LiveNovelLine> lines)> result = new List<(string id, List<LiveNovelLine> lines)>();

        if (string.IsNullOrEmpty(csv))
        {
            errors.Add("CSVが空です");
            return result;
        }
        if (csv[0] == '\uFEFF') csv = csv.Substring(1); //BOM除去(なんの事か不明、問題があれば削除します)

        List<List<string>> records = ReadRecords(csv, DetectSeparator(csv));
        if (records.Count == 0)
        {
            errors.Add("CSVが空です");
            return result;
        }

        // 見出し行から列位置を特定
        List<string> header = records[0];
        int iId = IndexOf(header, ColNovelId);
        int iPortrait = IndexOf(header, ColPortrait);
        int iVoice = IndexOf(header, ColVoice);
        int iText = IndexOf(header, ColText);

        if (iId < 0) errors.Add($"1行目: 見出し「{ColNovelId}」が見つかりません");
        if (iPortrait < 0) errors.Add($"1行目: 見出し「{ColPortrait}」が見つかりません");
        if (iVoice < 0) errors.Add($"1行目: 見出し「{ColVoice}」が見つかりません");
        if (iText < 0) errors.Add($"1行目: 見出し「{ColText}」が見つかりません");
        if (errors.Count > 0) return result;

        HashSet<string> finished = new HashSet<string>();
        string currentId = null;
        List<LiveNovelLine> currentLines = null;

        for (int i = 1; i < records.Count; i++)
        {
            List<string> r = records[i];
            int rowNo = i + 1; // スプレッドシート上の行番号(見出しが1行目)

            string id = Get(r, iId);
            string portrait = Get(r, iPortrait);
            string voice = Get(r, iVoice);
            string text = GetRaw(r, iText);

            if (id.Length == 0 && portrait.Length == 0 && voice.Length == 0 && text.Trim().Length == 0)
                continue;

            if (id.Length > 0)
            {
                if (id != currentId)
                {
                    if (currentId != null) finished.Add(currentId);

                    if (finished.Contains(id))
                    {
                        errors.Add($"{rowNo}行目: LiveNovelID「{id}」が離れた場所で再度登場しています（同じIDは連続した行にまとめてください）");
                        continue;
                    }
                    currentId = id;
                    currentLines = new List<LiveNovelLine>();
                    result.Add((currentId, currentLines));
                }
            }
            else if (currentId == null)
            {
                errors.Add($"{rowNo}行目: 最初の行にLiveNovelIDがありません");
                continue;
            }

            // 立ち絵IDは空でもよい（立ち絵なしの行）。入力されている場合だけ存在を確認する。
            // 画像が見つからなくても取り込みは止めず、警告として記録する（アセットは後から追加できるため）。
            // ボイスは AudioManager(VoiceDataBase) がランタイムに引くので、取り込み時には確認しない。
            if (portrait.Length > 0 && portraitExists != null && !portraitExists(portrait))
                warnings?.Add($"{rowNo}行目: 立ち絵ID「{portrait}」に対応する画像が見つかりません");

            if (text.Trim().Length == 0)
                errors.Add($"{rowNo}行目: テキストが空です");

            currentLines?.Add(new LiveNovelLine
            {
                portraitId = portrait,
                voiceId = voice,
                text = text,
            });
        }

        if (result.Count == 0 && errors.Count == 0)
            errors.Add("シナリオが1つも見つかりませんでした");

        return result;
    }

    private static char DetectSeparator(string csv)
    {
        int nl = csv.IndexOf('\n');
        string firstLine = nl >= 0 ? csv.Substring(0, nl) : csv;
        return firstLine.Contains("\t") ? '\t' : ',';
    }

    private static List<List<string>> ReadRecords(string text, char sep)
    {
        List<List<string>> records = new List<List<string>>();
        List<string> row = new List<string>();
        StringBuilder sb = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"') { sb.Append('"'); i++; } // "" → "
                    else inQuotes = false;
                }
                else if (c != '\r') sb.Append(c); // セル内改行は\nとして保持
            }
            else
            {
                if (c == '"') inQuotes = true;
                else if (c == sep) { row.Add(sb.ToString()); sb.Clear(); }
                else if (c == '\r') { /* 無視 */ }
                else if (c == '\n')
                {
                    row.Add(sb.ToString()); sb.Clear();
                    records.Add(row); row = new List<string>();
                }
                else sb.Append(c);
            }
        }
        if (sb.Length > 0 || row.Count > 0)
        {
            row.Add(sb.ToString());
            records.Add(row);
        }
        return records;
    }

    private static int IndexOf(List<string> header, string name)
    {
        for (int i = 0; i < header.Count; i++)
            if (header[i].Trim() == name) return i;
        return -1;
    }

    private static string GetRaw(List<string> row, int index) =>
        index >= 0 && index < row.Count ? row[index] : string.Empty;

    private static string Get(List<string> row, int index) => GetRaw(row, index).Trim();
}
#endif