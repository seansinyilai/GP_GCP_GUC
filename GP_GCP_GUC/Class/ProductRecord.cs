using MongodbConnect.DataClass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 生產資料紀錄</summary>
    public class ProductRecord : MongodbDataBaseClass, IFindFilterInterface, INotifyPropertyChanged
    {
        ///// <summary> 生產時間</summary>
        //public DateTime TimeSpan { get; set; }
        /// <summary> 生產開始時間</summary>
        private DateTime _StartTime;
        /// <summary> 生產結束時間</summary>
        private DateTime _EndTime;
        /// <summary> 紀錄站別 </summary>
        public PLCStation PLCStation { get; set; }
        /// <summary> 工單批號</summary>
        private string _JobId;
        /// <summary> 料號</summary>
        private string _PartId;
        /// <summary> 批號</summary>
        private string _LotId;
        /// <summary> 板號</summary>
        private string _SubstrateId;
        /// <summary> 工單批號</summary>
        public string JobId
        {
            get { return this._JobId; }
            set
            {
                this._JobId = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 料號</summary>
        public string PartId
        {
            get { return this._PartId; }
            set
            {
                this._PartId = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 批號</summary>
        public string LotId
        {
            get { return this._LotId; }
            set
            {
                this._LotId = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 板號</summary>
        public string SubstrateId
        {
            get { return this._SubstrateId; }
            set
            {
                this._SubstrateId = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 生產開始時間</summary>
        public DateTime StartTime
        {
            get { return this._StartTime; }
            set
            {
                this._StartTime = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 生產結束時間</summary>
        public DateTime EndTime
        {
            get { return this._EndTime; }
            set
            {
                this._EndTime = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 生產資料紀錄</summary>
        public ProductRecord(PLCStation p)
        {
            PLCStation = p;
        }
        /// <summary> 設定開始生產時間</summary>
        public void SetStartTime()
        {
            StartTime = DateTime.Now;
        }
        /// <summary> 設定結束生產時間</summary>
        public void SetEndTime()
        {
            EndTime = DateTime.Now;
        }
        public bool FindfilterSort<T>(T filter)
        {
            throw new NotImplementedException();
        }

        public object Sortby<T>(T filter)
        {
            return StartTime;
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
