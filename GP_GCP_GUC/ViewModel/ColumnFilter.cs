using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace GP_GCP_GUC
{
    /// <summary> 欄位篩選下拉選單的一個選項</summary>
    public class FilterOption : INotifyPropertyChanged
    {
        /// <summary> 比對用的值，null 表示全部</summary>
        public string Key { get; }
        /// <summary> 顯示文字，可以是 LanguagesControl 的文字名稱</summary>
        public string Title { get; }
        private int _Count;
        /// <summary> 符合此選項，且符合其他欄位篩選的筆數</summary>
        public int Count
        {
            get => _Count;
            set
            {
                if (_Count == value)
                    return;
                _Count = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
            }
        }

        public FilterOption(string key, string title)
        {
            Key = key;
            Title = title;
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    /// <summary> 表格一個欄位的下拉式篩選，選項由清單內容產生。選取的選項變成 0 筆時仍保留，不會自己跳回全部</summary>
    public class ColumnFilter<T> : INotifyPropertyChanged
    {
        private readonly Func<T, string> KeyOf;
        private readonly Func<string, string> TitleOf;
        /// <summary> 固定列出的值；沒有指定時依清單內容，由大到小</summary>
        private readonly string[] FixedKeys;
        private readonly FilterOption All = new FilterOption(null, "EventAll");

        public ObservableCollection<FilterOption> Options { get; } = new ObservableCollection<FilterOption>();

        private FilterOption _Selected;
        /// <summary> 目前選取的選項，不會是 null</summary>
        public FilterOption Selected
        {
            get => _Selected;
            set
            {
                if (value == null || value == _Selected)
                    return;
                _Selected = value;
                NotifyPropertyChanged();
                NotifyPropertyChanged(nameof(IsActive));
                Changed?.Invoke();
            }
        }
        /// <summary> 此欄位正在篩選</summary>
        public bool IsActive => Selected != All;

        /// <summary> 使用者改變選取</summary>
        public event Action Changed;

        public ColumnFilter(Func<T, string> keyOf, Func<string, string> titleOf, params string[] fixedKeys)
        {
            KeyOf = keyOf;
            TitleOf = titleOf;
            FixedKeys = fixedKeys;
            Options.Add(All);
            foreach (string key in fixedKeys)
                Options.Add(new FilterOption(key, titleOf(key)));
            _Selected = All;
        }

        public bool Matches(T item)
        {
            return !IsActive || KeyOf(item) == Selected.Key;
        }

        public void Clear()
        {
            Selected = All;
        }

        /// <summary> 以符合其他欄位篩選的資料重算選項與筆數。保留原有的選項物件，選取才不會被重設</summary>
        public void Rebuild(IEnumerable<T> items)
        {
            Dictionary<string, int> counts = items.GroupBy(KeyOf).ToDictionary(o => o.Key, o => o.Count());
            All.Count = counts.Values.Sum();
            if (FixedKeys.Length == 0)
            {
                foreach (FilterOption option in Options.Where(o => o != All && o != Selected && !counts.ContainsKey(o.Key)).ToList())
                    Options.Remove(option);
                foreach (string key in counts.Keys.Where(o => Options.All(option => option.Key != o)).ToList())
                {
                    int index = 1;
                    while (index < Options.Count && string.CompareOrdinal(Options[index].Key, key) > 0)
                        index++;
                    Options.Insert(index, new FilterOption(key, TitleOf(key)));
                }
            }
            foreach (FilterOption option in Options.Where(o => o != All))
                option.Count = counts.TryGetValue(option.Key, out int count) ? count : 0;
        }

        #region PropertyChangedEventHandler
        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion PropertyChangedEventHandler
    }
}
