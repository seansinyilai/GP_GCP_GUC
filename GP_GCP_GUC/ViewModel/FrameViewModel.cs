using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 紀錄Frame</summary>
    public class FrameViewModel:INotifyPropertyChanged
    {
        /// <summary> 紀錄站別 </summary>
        public PLCStation PLCStation { get; set; }

        private string _FrameID;
        /// <summary> Frame的ID</summary>
        public string FrameID
        {
            get
            {
                return _FrameID;
            }
            set
            {
                _FrameID = value;
                NotifyPropertyChanged();
            }
        }
        private Substrate _ProductRecord;
        public Substrate ProductRecord {
            private set {
                _ProductRecord = value;
                NotifyPropertyChanged();
            }
            get
            {
                return _ProductRecord;
            }
        }
        /// <summary> 紀錄Frame</summary>
        public FrameViewModel(PLCStation p) {
            PLCStation = p;
            FrameID = string.Empty;
            ProductRecord = null;
        }
        /// <summary> 放置Substrate資料</summary>
        /// <param name="oPInputData"> OP輸入資料</param>
        public void PutProductRecord(Substrate productRecord) {
            ProductRecord = productRecord;
        }
        /// <summary> 取出並清空Substrate資料</summary>
        public Substrate GetProductRecord()
        {
            var Tmp = ProductRecord;
            ProductRecord = null;
            return Tmp;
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
