using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Threading.Tasks;
using System.Threading;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using GPCore;

namespace GP_GCP_GUC
{
    public class CheckPopUp : INotifyPropertyChanged, IDialogService
    {
        public async Task<bool> Show(string msg, Boolean support_cancel)
        {
            if (support_cancel == false)
            {
                SupportCancel = Visibility.Hidden;
            }
            else
            {
                SupportCancel = Visibility.Visible;
            }
            Message = msg;
            IsShown = Visibility.Visible;

            await Task.Factory.StartNew(() =>
            {
                Lock.WaitOne();
            },
                                        TaskCreationOptions.LongRunning);

            IsShown = Visibility.Collapsed;

            return _Result;
        }

        public async Task Show(string msg, TimeSpan delay)
        {
            Message = msg;
            IsShown = Visibility.Visible;

            await Task.Delay(delay);

            IsShown = Visibility.Collapsed;
        }

        private readonly AutoResetEvent Lock;
        private Visibility _IsShown = Visibility.Collapsed;
        private string _Message;
        private bool _Result;

        private Visibility _SupportCancel;

        public Visibility SupportCancel
        {
            get => _SupportCancel;
            set
            {
                _SupportCancel = value;
                NotifyPropertyChanged();
            }
        }

        public bool Result
        {
            get => _Result;
            set
            {
                _Result = value;
                NotifyPropertyChanged();
            }
        }

        public string Message
        {
            get => _Message;
            set
            {
                _Message = value;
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

        public CheckPopUp()
        {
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
