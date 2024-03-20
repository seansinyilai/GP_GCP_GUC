using GPCore;
using MongodbConnect;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace GP_GCP_GUC
{
    /// <summary> 溫度歷史集合</summary>
    public class TemperatureHistory : INotifyPropertyChanged
    {
        /// <summary> Default</summary>
        public ICommand ButtonDefault { get; set; }
        /// <summary> Search</summary>
        public ICommand ButtonSearch { get; set; }
        /// <summary> 判斷是否正在查詢資料</summary>
        public Boolean _Standby;
        /// <summary> 判斷是否正在查詢資料</summary>
        public Boolean Standby
        {
            get
            {
                return _Standby;
            }
            set
            {
                _Standby = value;
                NotifyPropertyChanged();
            }
        }

        /// <summary> 烤箱生產歷史資料集合</summary>
        private List<TemperatureRecord> _ProductRecordCollection;
        /// <summary> 烤箱生產歷史資料集合(特定資料)</summary>
        public List<TemperatureRecord> ProductRecordCollection => new List<TemperatureRecord>(_ProductRecordCollection.FindAll(o => true).OrderByDescending(o => o.TimeStamp));
        public MachineTemperatureChartView MachineTemperatureChartView
        {
            get;
        }
        /// <summary> 查詢日期</summary>
        private DateTime _SearchDate;
        /// <summary> 查詢日期</summary>
        public DateTime SearchDate
        {
            get { return _SearchDate; }
            set
            {
                _SearchDate = value;
            }
        }
        /// <summary> 查詢時間</summary>
        private int _SearchStartTime;
        /// <summary> 查詢時間</summary>
        public int SearchStartTime
        {
            get { return _SearchStartTime; }
            set
            {
                _SearchStartTime = value;
                if (_SearchEndTime < _SearchStartTime)
                {
                    _SearchEndTime = _SearchStartTime;
                    NotifyPropertyChanged(nameof(SearchEndTime));
                }
            }
        }
        /// <summary> 查詢時間</summary>
        private int _SearchEndTime;
        /// <summary> 查詢時間</summary>
        public int SearchEndTime
        {
            get { return _SearchEndTime; }
            set
            {
                _SearchEndTime = value;
                if (_SearchEndTime < _SearchStartTime)
                {
                    _SearchStartTime = _SearchEndTime;
                    NotifyPropertyChanged(nameof(SearchStartTime));
                }
            }
        }

        /// <summary> 查詢委派語法</summary>
        Expression<Func<TemperatureRecord, bool>> expr;


        /// <summary> 生產歷史集合</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "VSTHRD101:避免不支援的非同步委派", Justification = "<暫止>")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "VSTHRD002:避免有問題的同步等候", Justification = "<暫止>")]
        public TemperatureHistory()
        {
            Standby = true;
            SearchDate = DateTime.Now.Date;
            SearchStartTime = 0;
            SearchEndTime = 23;
            MachineTemperatureChartView = new MachineTemperatureChartView();
            ReFreshAsync().Wait();
            ButtonSearch = new RelayCommand(async o =>
            {
                await ReFreshAsync();
            }, parm => true);
            ButtonDefault = new RelayCommand(async o => {
                SearchDate = DateTime.Now.Date;
                SearchStartTime = 0;
                SearchEndTime = 23;
                NotifyPropertyChanged(nameof(SearchDate));
                NotifyPropertyChanged(nameof(SearchStartTime));
                NotifyPropertyChanged(nameof(SearchEndTime));
                await ReFreshAsync();
            }, parm => true);
        }

        /// <summary> 重整資料</summary>
        public Task ReFreshAsync()
        {
            Standby = false;
            _ProductRecordCollection = null;
            expr = n => n.TimeStamp >= SearchDate.Date.AddHours(SearchStartTime) && n.TimeStamp < SearchDate.Date.AddHours(SearchEndTime);
            return Task.Factory.StartNew(() =>
            {
                try
                {
                    _ProductRecordCollection = new List<TemperatureRecord>(DBConnect.FindData("GCP_GUC", "TemperatureRecord", expr));
                    MachineTemperatureChartView.ClearGraph();
                    MachineTemperatureChartView.RestoreGraph(_ProductRecordCollection);
                }
                catch (Exception ex)
                {
                    ex.ToString();
                }
                finally
                {
                    Standby = true;
                }
            });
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
