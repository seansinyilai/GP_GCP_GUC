using Serilog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace GP_GCP_GUC
{
    /// <summary>
    /// KCC 事件、DV、警報等級與 SV 名稱的定義。
    /// 內容只維護 Document\ITRIinit\EqpInitData 的 csv，建置時內嵌到程式；
    /// 啟動時把現場 C:\ITRIinit\EqpInitData 缺少的部分補上，現場已填的內容不變，改之前先備份
    /// </summary>
    public static class KccDefinitions
    {
        /// <summary> 送給 Host 的 SV 名稱長度上限（取自 Definition 欄），超過會被截斷而重複</summary>
        private const int SVNameLength = 20;
        /// <summary> 用來確認資料夾屬於本機型的 SV（1000 = 第 1 段溫控 PV）</summary>
        private const string MachineSV = "GCP_Temp";
        /// <summary> 以單位元組讀寫，原檔的中文不會因字碼頁而改變</summary>
        private static readonly Encoding FileEncoding = Encoding.GetEncoding(28591);

        private static readonly Lazy<Dictionary<int, string[]>> Events = new Lazy<Dictionary<int, string[]>>(() => Load("EqpEvent.csv"));
        private static readonly Lazy<Dictionary<int, string[]>> Variables = new Lazy<Dictionary<int, string[]>>(() => Load("EqpDV.csv"));
        private static readonly Lazy<Dictionary<int, string[]>> Alarms = new Lazy<Dictionary<int, string[]>>(() => Load("EqpAlarm.csv"));

        /// <summary> 事件要由程式填值的 DV（名稱、VID），依欄位順序</summary>
        public static IEnumerable<KeyValuePair<string, int>> VariablesOf(int ceid)
        {
            if (!Events.Value.TryGetValue(ceid, out string[] row))
                return Enumerable.Empty<KeyValuePair<string, int>>();
            return Cell(row, 3).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse)
                .Select(id => new KeyValuePair<string, int>(Cell(Variables.Value[id], 0), id));
        }

        /// <summary> 是否為嚴重警報（ALCD = 3）。沒有定義的警報視為嚴重</summary>
        public static bool IsSerious(int alid)
        {
            return !Alarms.Value.TryGetValue(alid, out string[] row) || Cell(row, 8) != "2";
        }

        /// <summary> 補上現場設定檔缺少的內容。任何錯誤只寫紀錄，不影響程式啟動</summary>
        public static void Merge(string directory)
        {
            try
            {
                string sv = Path.Combine(directory, "EqpSV.csv");
                if (!File.Exists(sv) || !File.ReadAllLines(sv, FileEncoding).Any(line => line.StartsWith(MachineSV, StringComparison.Ordinal)))
                {
                    Log.Logger.Warning($"{directory} 不是本機型的 SECS 設定，沒有補上 KCC 定義");
                    return;
                }
                Update(sv, ShortenNames);
                Update(Path.Combine(directory, "EqpDV.csv"), lines => AddRows(lines, Variables.Value, false));
                Update(Path.Combine(directory, "EqpEvent.csv"), lines => AddRows(lines, Events.Value, true));
                Update(Path.Combine(directory, "EqpAlarm.csv"), AddAlarmLevels);
            }
            catch (Exception e)
            {
                Log.Logger.Error(e, "補上 KCC 定義失敗");
            }
        }

        /// <summary> 過長的 SV 說明（送給 Host 的名稱）改為短名稱，Name 與編號不變</summary>
        private static void ShortenNames(List<string> lines)
        {
            Dictionary<int, string[]> names = Load("EqpSV.csv");
            for (int i = 0; i < lines.Count; i++)
            {
                string[] row = Split(lines[i]);
                if (Cell(row, 5).Length > SVNameLength && names.TryGetValue(IdOf(lines[i]), out string[] named))
                {
                    row[5] = Cell(named, 5);
                    lines[i] = string.Join(",", row);
                }
            }
        }

        /// <summary> 加入缺少的列。設定為 VID_Sorting，同一檔內編號要由小到大</summary>
        private static void AddRows(List<string> lines, Dictionary<int, string[]> rows, bool fillVids)
        {
            foreach (KeyValuePair<int, string[]> row in rows.OrderBy(o => o.Key))
            {
                int index = lines.FindIndex(line => IdOf(line) == row.Key);
                if (index < 0)
                {
                    index = lines.FindIndex(line => IdOf(line) > row.Key);
                    lines.Insert(index < 0 ? lines.Count : index, string.Join(",", row.Value));
                }
                else if (fillVids && Cell(Split(lines[index]), 3).Length == 0 && Cell(row.Value, 3).Length > 0)
                {
                    lines[index] = string.Join(",", Split(lines[index]).Concat(new[] { "", "", "" }).Take(3).Concat(new[] { Cell(row.Value, 3) }));
                }
            }
        }

        /// <summary> 補上 ALTY、ALCD、UNITID 三欄，並填入空白的警報等級</summary>
        private static void AddAlarmLevels(List<string> lines)
        {
            int title = lines.FindIndex(line => Cell(Split(line), 1).Equals("ID", StringComparison.OrdinalIgnoreCase));
            if (title < 0)
            {
                Log.Logger.Warning("EqpAlarm.csv 沒有標題列，沒有補上警報等級");
                return;
            }
            List<string> titles = Split(lines[title]).ToList();
            foreach (string name in new[] { "ALTY", "ALCD", "UNITID" })
            {
                if (!titles.Any(o => o.Trim().Equals(name, StringComparison.OrdinalIgnoreCase)))
                    titles.Add(name);
            }
            lines[title] = string.Join(",", titles);
            int column = titles.FindIndex(o => o.Trim().Equals("ALCD", StringComparison.OrdinalIgnoreCase));
            for (int i = 0; i < lines.Count; i++)
            {
                if (!Alarms.Value.TryGetValue(IdOf(lines[i]), out string[] alarm))
                    continue;
                List<string> row = Split(lines[i]).ToList();
                while (row.Count < titles.Count)
                    row.Add(string.Empty);
                if (string.IsNullOrWhiteSpace(row[column]))
                    row[column] = Cell(alarm, 8);
                lines[i] = string.Join(",", row);
            }
        }

        private static void Update(string path, Action<List<string>> change)
        {
            if (!File.Exists(path))
            {
                Log.Logger.Warning($"找不到 {path}，沒有補上 KCC 定義");
                return;
            }
            string[] original = File.ReadAllLines(path, FileEncoding);
            List<string> lines = original.ToList();
            change(lines);
            if (lines.SequenceEqual(original))
                return;
            File.Copy(path, $"{path}.bak-{DateTime.Now:yyyyMMddHHmmss}", true);
            File.WriteAllText(path, string.Join("\r\n", lines) + "\r\n", FileEncoding);
            Log.Logger.Information($"已補上 KCC 定義：{path}");
        }

        /// <summary> 讀取內嵌的定義檔</summary>
        private static Dictionary<int, string[]> Load(string file)
        {
            using (Stream stream = typeof(KccDefinitions).Assembly.GetManifestResourceStream("EqpInitData." + file))
            using (StreamReader reader = new StreamReader(stream))
            {
                return reader.ReadToEnd().Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                    .Where(line => IdOf(line) > 0).ToDictionary(IdOf, Split);
            }
        }

        /// <summary> 該列的編號；註解與標題列為 0</summary>
        private static int IdOf(string line)
        {
            return !line.TrimStart().StartsWith("//", StringComparison.Ordinal) && int.TryParse(Cell(Split(line), 1), out int id) ? id : 0;
        }

        /// <summary> 只切開引號外的逗號</summary>
        private static string[] Split(string line)
        {
            return Regex.Split(line, ",(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)");
        }

        private static string Cell(string[] row, int index)
        {
            return index < row.Length ? row[index].Trim() : string.Empty;
        }
    }
}
