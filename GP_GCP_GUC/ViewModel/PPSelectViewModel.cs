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
    public class PPSelectViewModel : INotifyPropertyChanged
    {
        public async Task<Tuple<bool, GPCore.ProcessProgram.PPBase<ProcessProgram>>> Show()
        {
            PPManager.InitialData();
            SelectedItem = null;
            await Task.Run(() => {
                IsShown = Visibility.Visible;
                Lock.WaitOne();
                IsShown = Visibility.Collapsed;
            });

            return Tuple.Create(_Result, SelectedItem);
        }
        public PPManager PPManager { get; }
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
        private GPCore.ProcessProgram.PPBase<ProcessProgram> _SelectedItem;
        public GPCore.ProcessProgram.PPBase<ProcessProgram> SelectedItem
        {
            get
            {
                return _SelectedItem;
            }
            set
            {
                _SelectedItem = value;
                NotifyPropertyChanged(nameof(SelectedItem));
            }
        }
        /// <summary> 選擇PP</summary>
        public PPSelectViewModel()
        {
            PPManager = new PPManager();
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
