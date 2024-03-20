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
    /// <summary> S10F1 ViewModel</summary>
    public class TerminalReplyViewModel : INotifyPropertyChanged
    {
        public async Task<Tuple<bool, string>> ShowAsync()
        {
            SendTxt = string.Empty;
            await Task.Run(() => {
                IsShown = Visibility.Visible;
                Lock.WaitOne();
                IsShown = Visibility.Collapsed;
            });

            return Tuple.Create(_Result, SendTxt);
        }
        private string _SendTxt;
        /// <summary> Lotid輸入值</summary>
        public string SendTxt
        {
            get => _SendTxt;
            set
            {
                _SendTxt = value;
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
        /// <summary> S10F1 ViewModel</summary>
        public TerminalReplyViewModel()
        {
            SendTxt = string.Empty;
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
