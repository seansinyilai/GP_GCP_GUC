using GPCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace GP_GCP_GUC
{
    /// <summary> 選擇PP</summary>
    public class ADDLOTViewModel : INotifyPropertyChanged
    {
        public async Task<Tuple<bool, (string lotid, int Amount)>> Show()
        {
            Lotid = string.Empty;
            Amount = 0;
            await Task.Run(() =>
            {
                IsShown = Visibility.Visible;
                Lock.WaitOne();
                IsShown = Visibility.Collapsed;
            });

            return Tuple.Create(_Result, (Lotid, Amount));
        }
        private string _Lotid;
        /// <summary> Lotid輸入值</summary>
        public string Lotid
        {
            get => _Lotid;
            set
            {
                _Lotid = value;
                NotifyPropertyChanged();
            }
        }
        private int _Amount { get; set; }
        /// <summary> 數量輸入值</summary>
        public int Amount
        {
            get => _Amount;
            set
            {
                _Amount = value;
                NotifyPropertyChanged();
            }
        }
        private readonly AutoResetEvent Lock;
        private Visibility _IsShown = Visibility.Collapsed;
        private bool _Result;
        public bool Result
        {
            get => _Result;
            set
            {
                _Result = value;
                NotifyPropertyChanged();
            }
        }
        public Visibility IsShown
        {
            get => _IsShown;
            set
            {
                _IsShown = value;
                NotifyPropertyChanged();
            }
        }
        public RelayCommand OkayCommand { get; }
        public RelayCommand CancelCommand { get; }
        /// <summary> 選擇PP</summary>
        public ADDLOTViewModel()
        {
            Lotid = string.Empty;
            Amount = 0;
            Lock = new AutoResetEvent(false);
            OkayCommand = new RelayCommand(e =>
            {
                Result = true;
                Lock.Set();
            }, param => true);

            CancelCommand = new RelayCommand(e =>
            {
                Result = false;
                Lock.Set();
            }, param => true);
        }
        #region PropertyChangedEventHandler
        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion PropertyChangedEventHandler
    }
}
