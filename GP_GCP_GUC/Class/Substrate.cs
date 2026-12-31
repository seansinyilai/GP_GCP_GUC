using MongodbConnect;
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
    public class Substrate : MongodbDataBaseClass, IFindFilterInterface, INotifyPropertyChanged
    {
        /// <summary> 生產時間</summary>
        public DateTime TimeSpan { get; set; }
        /// <summary> 生產結束時間</summary>
        public DateTime EndTimeSpan { get; set; }
        /// <summary> 二維瑪</summary>
        private string _Barcode;
        /// <summary> FrameId</summary>
        private string _FrameId;
        /// <summary> 工單批號</summary>
        private string _JobId;
        /// <summary> 料號</summary>
        private string _PartId;
        /// <summary> 批號</summary>
        private string _LotId;
        /// <summary> 二維瑪</summary>
        public string Barcode
        {
            get { return this._Barcode; }
            set
            {
                this._Barcode = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 框Id</summary>
        public string FrameId
        {
            get { return this._FrameId; }
            set
            {
                this._FrameId = value;
                NotifyPropertyChanged();
            }
        }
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
        /// <summary> 生產資料紀錄</summary>
        public Substrate()
        {
            TimeSpan = DateTime.Now;
        }
        /// <summary> 生產資料紀錄</summary>
        public Substrate(string barcode)
        {
            TimeSpan = DateTime.Now;
            Barcode = barcode;
        }
        /// <summary> 結束生產</summary>
        public void StartProduct()
        {
            TimeSpan = DateTime.Now;
            DBConnect.InsertData("GCP_GUC", "Product", this);
        }
        /// <summary> 結束生產</summary>
        public void EndProduct()
        {
            EndTimeSpan = DateTime.Now;
            BackgroundSave.Run(() => DBConnect.UpdateData("GCP_GUC", "Product", this));
        }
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
}
