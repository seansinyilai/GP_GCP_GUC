using GPCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace GP_GCP_GUC
{
    /// <summary> 屬性變更通知</summary>
    public abstract class NotifyObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void Notify([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// 畫面上的一個 PLC 點位，只讀取。PLC 未連線或尚未讀到時沒有值，不沿用舊值。
    /// 由 PLC 的執行緒通知，要在畫面執行緒處理時由使用端轉送
    /// </summary>
    public class LivePoint : NotifyObject
    {
        /// <summary> 沒有值時顯示的文字</summary>
        public const string NoValue = "—";

        private readonly PLCStationBase PLC;
        private readonly GPPLCValueInfo Point;
        /// <summary> 兩個字組的高位字組，沒有時為 null</summary>
        private readonly GPPLCValueInfo HighWord;
        /// <summary> 點位的初始值是 -1，用是否收到過通知分辨真正的 -1</summary>
        private volatile bool PointRead, HighWordRead;

        /// <summary> 名稱，LanguagesControl 的文字名稱；警報為 ALID</summary>
        public string NameKey { get; set; }
        /// <summary> PLC 位址</summary>
        public string Address => Point?.Point ?? NoValue;
        /// <summary> 單位</summary>
        public string Unit { get; set; } = string.Empty;
        /// <summary> 倍率，已由點位換算的為 1</summary>
        public double Scale { get; set; } = 1;
        /// <summary> 數值格式</summary>
        public string Format { get; set; } = "0";
        /// <summary> 以文字顯示的狀態碼：各值對應的文字名稱，未定義的值顯示原數字</summary>
        public string[] TextKeys { get; set; }
        /// <summary> ON 時要提醒操作員的訊號</summary>
        public bool IsCaution { get; set; }

        public LivePoint(PLCStationBase plc, string description)
        {
            PLC = plc;
            Point = plc[description];
            HighWord = plc[description + "_H"];
            NameKey = description;
            PointRead = Point != null && Point.Val != "-1";
            HighWordRead = HighWord != null && HighWord.Val != "-1";
            if (Point != null)
                Point.PropertyChanged += (s, e) =>
                {
                    PointRead = true;
                    Changed();
                };
            if (HighWord != null)
                HighWord.PropertyChanged += (s, e) =>
                {
                    HighWordRead = true;
                    Changed();
                };
            plc.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(PLCStationBase.PLCConnect))
                    Changed();
            };
        }

        private void Changed()
        {
            Notify(nameof(HasValue));
            Notify(nameof(IsOn));
            Notify(nameof(IsTextKey));
            Notify(nameof(Display));
        }

        /// <summary> 換算後的數值，沒有值時為 null</summary>
        public double? Value
        {
            get
            {
                if (!PLC.PLCConnect || !PointRead || HighWord != null && !HighWordRead)
                    return null;
                if (HighWord != null)
                {
                    if (!long.TryParse(Point.Val, out long low) || !long.TryParse(HighWord.Val, out long high))
                        return null;
                    return (((high & 0xFFFF) << 16) | (low & 0xFFFF)) * Scale;
                }
                return double.TryParse(Point.DemoVal, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ? value * Scale : (double?)null;
            }
        }
        public bool HasValue => Value.HasValue;
        /// <summary> 位元是否為 1</summary>
        public bool IsOn => Value == 1;
        /// <summary> 狀態碼對應的文字名稱，沒有對應時為 null</summary>
        private string TextKey => TextKeys != null && Value is double value && value >= 0 && value < TextKeys.Length ? TextKeys[(int)value] : null;
        /// <summary> Display 是 LanguagesControl 的文字名稱，要換成目前語言的文字</summary>
        public bool IsTextKey => TextKey != null;
        /// <summary> 顯示內容：狀態碼為文字名稱，其餘為數字，沒有值時為「—」</summary>
        public string Display => TextKey ?? Value?.ToString(Format, CultureInfo.InvariantCulture) ?? NoValue;
    }

    /// <summary> 一組數值</summary>
    public class LivePointGroup
    {
        /// <summary> 標題的文字名稱</summary>
        public string TitleKey { get; }
        public IReadOnlyList<LivePoint> Items { get; }

        public LivePointGroup(string titleKey, params LivePoint[] items)
        {
            TitleKey = titleKey;
            Items = items;
        }
    }
}
