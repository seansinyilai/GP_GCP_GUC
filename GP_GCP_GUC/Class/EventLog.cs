using GPCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 事件紀錄的分類。顯示文字在 LanguagesControl，名稱為 EventCategory_ 加上列舉名稱</summary>
    public enum EventCategory
    {
        /// <summary> 程式啟動、程式產生的提醒</summary>
        System,
        /// <summary> PLC 閘道、PLC 與 SECS 連線</summary>
        Connection,
        /// <summary> 警報發生與解除</summary>
        Alarm,
        /// <summary> 機台狀態與點燈狀態</summary>
        Unit,
        /// <summary> 批號</summary>
        Production,
        /// <summary> 操作員的操作</summary>
        Operation,
        /// <summary> Host 命令與訊息</summary>
        Host,
    }

    /// <summary> 一筆事件</summary>
    public class EventRecord
    {
        public DateTime Time { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public EventCategory Category { get; set; }
        /// <summary> 事件名稱，對應 LanguagesControl 的文字</summary>
        public string Key { get; set; }
        /// <summary> 警報為 ALID，機台狀態為 LanguagesControl 的文字名稱，其他為原文</summary>
        public string Detail { get; set; }
        /// <summary> 來源：System、Host、PLC 站別或工號</summary>
        public string Source { get; set; }
        [JsonIgnore]
        public string CategoryKey => CategoryKeyOf(Category);
        [JsonIgnore]
        public bool HasDetail => !string.IsNullOrEmpty(Detail);

        public static string CategoryKeyOf(EventCategory category)
        {
            return $"EventCategory_{category}";
        }
        /// <summary> 事件內容的顯示文字</summary>
        public string DetailText(Languages languages)
        {
            if (!HasDetail)
                return string.Empty;
            string text = null;
            if (Category == EventCategory.Alarm)
                text = PLCDescripCollectionGCFModle.GetPLCDescriptionDesc(Detail, languages);
            else if (Category == EventCategory.Unit)
                return CurrentGCPGUCMonitorTextDictionary.GetPLCDescriptionDesc(Detail, languages) ?? Detail;
            return string.IsNullOrEmpty(text) ? Detail : $"{Detail} {text}";
        }
    }

    /// <summary>
    /// 事件紀錄存檔，每天一個檔案（yyyy-MM-dd.jsonl，一行一筆），不會自動刪除。
    /// 可由任何執行緒呼叫，寫檔在背景依序進行，不會佔住呼叫端持有的鎖
    /// </summary>
    public class EventLogStore
    {
        private readonly string Folder;
        private readonly object WriteLock = new object();
        private Task LastWrite = Task.CompletedTask;

        /// <summary> 每記錄一筆就觸發，在呼叫 Write 的執行緒上</summary>
        public event Action<EventRecord> Recorded;

        public EventLogStore(string folder)
        {
            Folder = folder;
        }

        public void Write(EventCategory category, string key, string detail = null, string source = null)
        {
            var record = new EventRecord()
            {
                Time = DateTime.Now,
                Category = category,
                Key = key,
                Detail = string.IsNullOrWhiteSpace(detail) ? null : detail.Trim(),
                Source = source ?? (category == EventCategory.Host ? "Host" : "System"),
            };
            lock (WriteLock)
            {
                LastWrite = LastWrite.ContinueWith(o => Append(record), TaskScheduler.Default);
                Recorded?.Invoke(record);
            }
        }

        /// <summary> 等待寫檔完成，程式關閉前呼叫</summary>
        public void Flush()
        {
            Task last;
            lock (WriteLock)
            {
                last = LastWrite;
            }
            last.Wait(TimeSpan.FromSeconds(3));
        }

        /// <summary> 讀取某一天的事件，由舊到新；損壞的行略過</summary>
        public List<EventRecord> Load(DateTime day)
        {
            var records = new List<EventRecord>();
            try
            {
                string path = PathOf(day);
                if (!File.Exists(path))
                    return records;
                foreach (string line in File.ReadLines(path, Encoding.UTF8))
                {
                    try
                    {
                        var record = JsonConvert.DeserializeObject<EventRecord>(line);
                        if (record?.Key != null)
                            records.Add(record);
                    }
                    catch (JsonException)//程式異常結束時最後一行可能不完整
                    {
                    }
                }
            }
            catch (Exception e)
            {
                Log.Logger.Error(e, "事件紀錄讀取失敗");
            }
            return records;
        }

        private void Append(EventRecord record)
        {
            try
            {
                Directory.CreateDirectory(Folder);
                File.AppendAllText(PathOf(record.Time), JsonConvert.SerializeObject(record) + Environment.NewLine, new UTF8Encoding(false));
            }
            catch (Exception e)
            {
                Log.Logger.Error(e, "事件紀錄存檔失敗");
            }
        }

        private string PathOf(DateTime day)
        {
            return Path.Combine(Folder, $"{day:yyyy-MM-dd}.jsonl");
        }
    }

    /// <summary> 把既有的操作紀錄與 Host 命令紀錄同時列入事件紀錄</summary>
    public class EventLogSink : ILogEventSink
    {
        private readonly Action<string> Write;

        public EventLogSink(Action<string> write)
        {
            Write = write;
        }

        public void Emit(LogEvent logEvent)
        {
            Write(logEvent.RenderMessage());
        }
    }
}
