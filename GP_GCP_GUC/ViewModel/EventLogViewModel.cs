using GPCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using System.Windows.Threading;

namespace GP_GCP_GUC
{
    /// <summary> 主頁的今日事件，由新到舊。過了午夜自動換成新的一天，之前的事件只留在檔案。須在畫面執行緒建立</summary>
    public class EventLogViewModel : INotifyPropertyChanged
    {
        private readonly Dispatcher Dispatcher = Dispatcher.CurrentDispatcher;
        /// <summary> 計時器要保留參考，換日才會繼續檢查</summary>
        private readonly DispatcherTimer DayTimer;
        /// <summary> 今天最近的事件，由新到舊，最多保留可選上限的最大值</summary>
        private readonly List<EventRecord> Today = new List<EventRecord>();
        private DateTime Day = DateTime.Now.Date;

        /// <summary> 目前清單，已套用上限</summary>
        private readonly ObservableCollection<EventRecord> Records = new ObservableCollection<EventRecord>();
        /// <summary> 畫面顯示的清單，已套用欄位篩選</summary>
        public ICollectionView View { get; }
        /// <summary> 時間欄，以小時篩選</summary>
        public ColumnFilter<EventRecord> TimeFilter { get; }
        /// <summary> 類別欄</summary>
        public ColumnFilter<EventRecord> CategoryFilter { get; }
        /// <summary> 清除所有欄位篩選</summary>
        public RelayCommand ClearFiltersCommand { get; }
        public bool IsFiltered => TimeFilter.IsActive || CategoryFilter.IsActive;

        /// <summary> 可選的上限</summary>
        public int[] LimitOptions { get; } = { 100, 200, 500, 1000 };
        private int _Limit = 500;
        /// <summary> 畫面最多保留的筆數</summary>
        public int Limit
        {
            get => _Limit;
            set
            {
                _Limit = value;
                NotifyPropertyChanged();
                Records.Clear();
                foreach (EventRecord record in Today.Take(value))
                    Records.Add(record);
                Recount();
            }
        }
        /// <summary> 今日總筆數，含超過上限的</summary>
        public int TotalToday { get; private set; }
        /// <summary> 顯示中的筆數</summary>
        public int ShownCount { get; private set; }

        public EventLogViewModel(EventLogStore store)
        {
            TimeFilter = new ColumnFilter<EventRecord>(o => o.Time.ToString("HH"), o => $"{o}:00–{o}:59");
            CategoryFilter = new ColumnFilter<EventRecord>(o => o.CategoryKey, o => o,
                Enum.GetValues(typeof(EventCategory)).Cast<EventCategory>().Select(EventRecord.CategoryKeyOf).ToArray());
            View = new ListCollectionView(Records) { Filter = o => TimeFilter.Matches((EventRecord)o) && CategoryFilter.Matches((EventRecord)o) };
            TimeFilter.Changed += Refilter;
            CategoryFilter.Changed += Refilter;
            ClearFiltersCommand = new RelayCommand(o =>
            {
                TimeFilter.Clear();
                CategoryFilter.Clear();
            }, o => true);
            List<EventRecord> loaded = store.Load(Day);
            TotalToday = loaded.Count;
            Today.AddRange(Enumerable.Reverse(loaded).Take(LimitOptions.Last()));
            Limit = _Limit;
            store.Recorded += o => Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() => Add(o)));
            DayTimer = new DispatcherTimer(TimeSpan.FromSeconds(30), DispatcherPriority.Background, (s, e) => ChangeDay(DateTime.Now.Date), Dispatcher);
        }

        private void Add(EventRecord record)
        {
            ChangeDay(record.Time.Date);
            if (record.Time.Date != Day)//換日前的事件較晚送達，只留在檔案
                return;
            TotalToday++;
            Today.Insert(0, record);
            if (Today.Count > LimitOptions.Last())
                Today.RemoveAt(Today.Count - 1);
            Records.Insert(0, record);
            if (Records.Count > Limit)
                Records.RemoveAt(Records.Count - 1);
            Recount();
        }

        private void ChangeDay(DateTime day)
        {
            if (day <= Day)
                return;
            Day = day;
            Today.Clear();
            Records.Clear();
            TotalToday = 0;
            Recount();
        }

        private void Refilter()
        {
            View.Refresh();
            NotifyPropertyChanged(nameof(IsFiltered));
            Recount();
        }

        /// <summary> 重算筆數，每個欄位只計算符合另一欄篩選的事件</summary>
        private void Recount()
        {
            TimeFilter.Rebuild(Records.Where(CategoryFilter.Matches));
            CategoryFilter.Rebuild(Records.Where(TimeFilter.Matches));
            ShownCount = Records.Count(o => TimeFilter.Matches(o) && CategoryFilter.Matches(o));
            NotifyPropertyChanged(nameof(TotalToday));
            NotifyPropertyChanged(nameof(ShownCount));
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
