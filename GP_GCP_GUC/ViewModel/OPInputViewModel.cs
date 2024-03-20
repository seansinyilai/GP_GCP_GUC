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
    /// <summary> 提供給OP輸入資料的ViewModel</summary>
    public class OPInputViewModel : INotifyPropertyChanged
    {
        public async Task<Tuple<bool, OPInputData>> Show()
        {
            await fIFOTaskActionList.Run(() => {
                PPManager.InitialData();
                OPInputData = new OPInputData();
                IsShown = Visibility.Visible;
                Lock.WaitOne();
                IsShown = Visibility.Collapsed;
            });
            return new Tuple<bool, OPInputData> (_Result, OPInputData);
        }

        private readonly AutoResetEvent Lock;
        private FIFOTaskActionList fIFOTaskActionList;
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
        public PPManager PPManager { get; }

        private OPInputData _OPInputData;
        public OPInputData OPInputData
        {
            get
            {
                return _OPInputData;
            }
            set
            {
                _OPInputData = value;
                NotifyPropertyChanged(nameof(OPInputData));
            }
        }
        /// <summary> OPInput View Model</summary>
        public OPInputViewModel()
        {
            Lock = new AutoResetEvent(false);
            PPManager = new PPManager();
            fIFOTaskActionList = new FIFOTaskActionList();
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
