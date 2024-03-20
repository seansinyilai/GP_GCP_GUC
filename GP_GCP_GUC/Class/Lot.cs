using GP_SECS_GEM;
using MongodbConnect;
using MongodbConnect.DataClass;
using Serilog;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 生產資料紀錄</summary>
    public class Lot : MongodbDataBaseClass, IFindFilterInterface, INotifyPropertyChanged
    {
        /// <summary> 建立時間</summary>
        public DateTime TimeSpan { get; set; }
        /// <summary> 批開始生產時間</summary>
        public DateTime StartTimeSpan { get; set; }
        /// <summary> 批結束生產時間</summary>
        public DateTime EndTimeSpan { get; set; }
        /// <summary> 料號</summary>
        private String _PartID;
        /// <summary> 批號</summary>
        private String _LotID;
        /// <summary> 數量</summary>
        public int _Amount;
        /// <summary> 料號</summary>
        public String PartID
        {
            get { return this._PartID; }
            //set
            //{
            //    this._PartId = value;
            //    NotifyPropertyChanged();
            //}
        }
        /// <summary> 批號</summary>
        public String LotID
        {
            get { return this._LotID; }
            //set
            //{
            //    this._LotId = value;
            //    NotifyPropertyChanged();
            //}
        }
        /// <summary> 數量</summary>
        public int Amount
        {
            get { return this._Amount; }
            private set
            {
                this._Amount = value;
                NotifyPropertyChanged();
                NotifyPropertyChanged(nameof(RemainingAmount));
            }
        }
        /// <summary> 已生產數量</summary>
        public int ProducedAmount
        {
            get { return this.Substrates.Count; }
        }
        /// <summary> 剩餘數量</summary>
        public int RemainingAmount
        {
            get { return Amount - ProducedAmount; }
        }
        ///// <summary> 完成生產數量</summary>
        //public int CompleteAmount
        //{
        //    get { return this.Substrates.Where(s => ); }
        //}
        private LotState _LotState;
        /// <summary> Lot目前狀態</summary>
        public LotState LotState
        {
            get
            {
                return _LotState;
            }
            private set
            {
                _LotState = value;
                NotifyPropertyChanged();
            }
        }
        private ObservableCollection<Substrate> _Substrates;
        public ObservableCollection<Substrate> Substrates
        {
            get
            {
                return _Substrates;
            }
            private set
            {
                _Substrates = value;
            }
        }
        /// <summary> GEM連結</summary>
        EqpBase EqpBase;
        /// <summary> 生產資料紀錄</summary>
        [Obsolete("use only for design mode", true)]
        public Lot()
        {
            TimeSpan = DateTime.Now;
            LotState = LotState.NOT_ACCESSED;
            _LotID = string.Empty;
            _PartID = string.Empty;
            _Amount = 0;
            _Substrates = new ObservableCollection<Substrate>();
            _Substrates.CollectionChanged += (e, s) =>
            {
                NotifyPropertyChanged(nameof(ProducedAmount));
                NotifyPropertyChanged(nameof(RemainingAmount));
            };
        }
        /// <summary> 生產資料紀錄</summary>
        public Lot(string lotid, int Amount, EqpBase eqpbase)
        {
            TimeSpan = DateTime.Now;
            LotState = LotState.NOT_ACCESSED;
            _LotID = lotid;
            _PartID = string.Empty;
            _Amount = Amount;
            _Substrates = new ObservableCollection<Substrate>();
            _Substrates.CollectionChanged += (e, s) =>
            {
                NotifyPropertyChanged(nameof(ProducedAmount));
                NotifyPropertyChanged(nameof(RemainingAmount));
            };
            EqpBase = eqpbase;
        }
        /// <summary> 增加一片生產</summary>
        public void AddSubstrate(Substrate s)
        {
            Substrates.Add(s);
            s.LotId = LotID;
            DBConnect.UpdateData("GCP_GUC", "LotProduct", this);
        }
        /// <summary> 確認是否批生產完成</summary>
        public void EndSubstrate(Substrate s)
        {
            if (Substrates.Last().Equals(s) && RemainingAmount.Equals(0))
            {
                COMPLETEDLOT();
            }
        }
        /// <summary> 開始批號生產 </summary>
        public void ProductStart()
        {
            STARTLOT();
        }
        /// <summary> 開始批號 </summary>
        /// <param name="lotid">批號</param>
        private void STARTLOT()
        {
            LotState = LotState.IN_ACCESS;
            //int? tmp = SECSTool.GEM?.GemDVDataUpdateNew(EqpBase.EqpDVViewModel, "LotIDStarted", LotID);
            //if (tmp != null && !tmp.Equals(0))
            //{
            //    Log.Logger.Warning($"ControllerBase UpdateSV Error, Name = {"LotIDStarted"}, Code = {tmp}");
            //}
            StartTimeSpan = DateTime.Now;
            EndTimeSpan = DateTime.Now;//防呆
            //var CEID = EqpBase.EqpEventViewModel.DataCollection.First(ce => ce.Name.Equals("LotStart")).ID;
            //SECSTool.GEM.AxQGWrapper.EventReportSend(Convert.ToInt32(CEID));
            DBConnect.UpdateData("GCP_GUC", "LotProduct", this);
        }
        /// <summary> 結束批號 </summary>
        /// <param name="lotid">批號</param>
        private void COMPLETEDLOT()
        {
            LotState = LotState.COMPLETE;
            int? tmp = SECSTool.GEM?.GemDVDataUpdateNew(EqpBase.EqpDVViewModel, "LotIDCompleted", LotID);
            if (tmp != null && !tmp.Equals(0))
            {
                Log.Logger.Warning($"ControllerBase UpdateSV Error, Name = {"LotIDCompleted"}, Code = {tmp}");
            }
            EndTimeSpan = DateTime.Now;
            var CEID = EqpBase.EqpEventViewModel.DataCollection.First(ce => ce.Name.Equals("LotCompleted")).ID;
            SECSTool.GEM.AxQGWrapper.EventReportSend(Convert.ToInt32(CEID));
            CompletedLot?.Invoke(LotID);
            DBConnect.UpdateData("GCP_GUC", "LotProduct", this);
        }

        public Action<string> CompletedLot;
        public bool FindfilterSort<T>(T filter)
        {
            throw new NotImplementedException();
        }

        public object Sortby<T>(T filter)
        {
            return TimeSpan;
        }
        #region PropertyChangedEventHandler
        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion PropertyChangedEventHandler
    }
    /// <summary> LotState</summary>
    public enum LotState
    {
        NOT_ACCESSED = 0,
        IN_ACCESS = 1,
        COMPLETE = 2,
        STOPPED = 3
    }
}
