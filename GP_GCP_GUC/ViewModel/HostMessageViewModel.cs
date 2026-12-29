using GPCore;
using Serilog;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;

namespace GP_GCP_GUC
{
    /// <summary> Host 傳來的訊息</summary>
    public class HostMessage
    {
        /// <summary> 收到時間</summary>
        public DateTime Time { get; set; }
        /// <summary> 來源與等級</summary>
        public string Source { get; set; }
        /// <summary> 內容</summary>
        public string Text { get; set; }
    }

    /// <summary>
    /// Host 訊息（終端訊息與操作員呼叫）。未確認的訊息集中在同一個畫面，確認後移到歷史，歷史存檔保留最近 1000 筆
    /// </summary>
    public class HostMessageViewModel : INotifyPropertyChanged
    {
        /// <summary> 歷史保留筆數</summary>
        public const int HistoryLimit = 1000;
        private const string TimeFormat = "yyyy/MM/dd HH:mm:ss";
        private readonly string HistoryFile;
        private readonly Timer Buzzer;

        /// <summary> 尚未確認的訊息，最新的在最上面</summary>
        public ObservableCollection<HostMessage> Pending { get; } = new ObservableCollection<HostMessage>();
        /// <summary> 已確認的訊息，最後確認的在最上面</summary>
        public ObservableCollection<HostMessage> History { get; } = new ObservableCollection<HostMessage>();

        /// <summary> 確認一筆訊息</summary>
        public RelayCommand ConfirmCommand { get; }
        /// <summary> 關閉蜂鳴器</summary>
        public RelayCommand BuzzerOffCommand { get; }
        /// <summary> 開啟畫面</summary>
        public RelayCommand ShowCommand { get; }
        /// <summary> 關閉畫面；還有未確認的訊息時不能關閉</summary>
        public RelayCommand CloseCommand { get; }

        private Visibility _IsShown = Visibility.Collapsed;
        public Visibility IsShown
        {
            get => _IsShown;
            private set
            {
                _IsShown = value;
                NotifyPropertyChanged();
            }
        }

        private bool _IsBuzzing;
        /// <summary> 蜂鳴器是否作用中</summary>
        public bool IsBuzzing
        {
            get => _IsBuzzing;
            private set
            {
                _IsBuzzing = value;
                Buzzer.Change(value ? 0 : Timeout.Infinite, value ? 2000 : Timeout.Infinite);
                NotifyPropertyChanged();
            }
        }

        public HostMessageViewModel() : this(@"C:\GP\HostMessage\History.txt")
        {
        }

        public HostMessageViewModel(string historyFile)
        {
            HistoryFile = historyFile;
            Buzzer = new Timer(o => SystemSounds.Hand.Play(), null, Timeout.Infinite, Timeout.Infinite);
            ConfirmCommand = new RelayCommand(o => Confirm(o as HostMessage), o => true);
            BuzzerOffCommand = new RelayCommand(o => IsBuzzing = false, o => true);
            ShowCommand = new RelayCommand(o => IsShown = Visibility.Visible, o => true);
            CloseCommand = new RelayCommand(o => IsShown = Pending.Count > 0 ? Visibility.Visible : Visibility.Collapsed, o => true);
            Load();
        }

        /// <summary> 收到訊息，可由任何執行緒呼叫</summary>
        /// <param name="buzzer"> 是否要蜂鳴</param>
        public void Receive(string source, string text, bool buzzer)
        {
            HostMessage message = new HostMessage() { Time = DateTime.Now, Source = source, Text = text ?? string.Empty };
            Application.Current?.Dispatcher.BeginInvoke(new Action(() =>
            {
                Pending.Insert(0, message);
                IsShown = Visibility.Visible;
                if (buzzer)
                    IsBuzzing = true;
            }));
        }

        private void Confirm(HostMessage message)
        {
            if (message == null || !Pending.Remove(message))//連點時第二次已不在清單中
                return;
            History.Insert(0, message);
            while (History.Count > HistoryLimit)
                History.RemoveAt(History.Count - 1);
            if (Pending.Count == 0)
            {
                IsBuzzing = false;
                IsShown = Visibility.Collapsed;
            }
            Save();
        }

        #region "歷史存檔"
        private void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(HistoryFile));
                File.WriteAllLines(HistoryFile, History.Select(o => string.Join("\t", o.Time.ToString(TimeFormat), OneLine(o.Source), OneLine(o.Text))), Encoding.UTF8);
            }
            catch (Exception e)
            {
                Log.Logger.Error(e, "Host 訊息歷史存檔失敗");
            }
        }

        private void Load()
        {
            try
            {
                if (!File.Exists(HistoryFile))
                    return;
                foreach (string[] cells in File.ReadLines(HistoryFile, Encoding.UTF8).Select(o => o.Split('\t')).Where(o => o.Length == 3).Take(HistoryLimit))
                {
                    if (DateTime.TryParse(cells[0], out DateTime time))
                        History.Add(new HostMessage() { Time = time, Source = cells[1], Text = cells[2] });
                }
            }
            catch (Exception e)
            {
                Log.Logger.Error(e, "Host 訊息歷史讀取失敗");
            }
        }

        private static string OneLine(string text)
        {
            return (text ?? string.Empty).Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
        }
        #endregion "歷史存檔"

        #region PropertyChangedEventHandler
        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion PropertyChangedEventHandler
    }
}
