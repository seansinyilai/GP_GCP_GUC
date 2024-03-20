using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using GPCore;
using MongodbConnect.DataClass;

namespace GP_GCP_GUC
{
    /// <summary> OP輸入位置</summary>
    public class OPInputData :MongodbDataBaseClass, INotifyPropertyChanged
    {

        /// <summary> OP輸入時間</summary>
        public DateTime InputTime { get; set; }
        /// <summary> 讀進的Barcode </summary>
        private String _BarcodeReaded;
        /// <summary> 工單批號</summary>
        private String _JobId;
        /// <summary> 人員工號</summary>
        private String _OPId;
        /// <summary> 料號</summary>
        private String _PartId;
        /// <summary> 批號</summary>
        private String _LotId;
        /// <summary> 數量</summary>
        private int _Amount;
        /// <summary> 已生產數量</summary>
        private int _ProducedAmount;
        /// <summary> 特殊紀錄</summary>
        private String _Note;
        /// <summary> 讀進的Barcode </summary>
        public String BarcodeReaded
        {
            get { return this._BarcodeReaded; }
            set
            {

                this._BarcodeReaded = value;
                //CheckInput(value);
                NotifyPropertyChanged();
            }
        }
        /// <summary> 工單批號</summary>
        public String JobId
        {
            get { return this._JobId; }
            set
            {
                this._JobId = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 人員工號</summary>
        public String OPId
        {
            get { return this._OPId; }
            set
            {
                this._OPId = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 料號</summary>
        public String PartId
        {
            get { return this._PartId; }
            set
            {
                this._PartId = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 批號</summary>
        public String LotId
        {
            get { return this._LotId; }
            set
            {
                this._LotId = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 數量</summary>
        public int Amount
        {
            get { return this._Amount; }
            set
            {
                this._Amount = value;
                NotifyPropertyChanged();
                NotifyPropertyChanged(nameof(RemainingAmount));
            }
        }
        /// <summary> 已生產數量</summary>
        public int ProducedAmount
        {
            get { return this._ProducedAmount; }
            set
            {
                this._ProducedAmount = value;
                NotifyPropertyChanged();
                NotifyPropertyChanged(nameof(RemainingAmount));
            }
        }
        /// <summary> 已生產數量</summary>
        public int RemainingAmount
        {
            get { return this._Amount - this._ProducedAmount; }
        }
        private GPCore.ProcessProgram.PPBase<ProcessProgram> _SelectedPP;
        public GPCore.ProcessProgram.PPBase<ProcessProgram> SelectedPP
        {
            get
            {
                return _SelectedPP;
            }
            set
            {
                _SelectedPP = value;
                NotifyPropertyChanged(nameof(SelectedPP));
            }
        }

        /// <summary> 特殊紀錄</summary>
        public String Note
        {
            get { return this._Note; }
            set
            {
                this._Note = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 輸入資料完整性</summary>
        public Boolean EnterComplete
        {
            get
            {
                return true;
                ////假如有填生產類別//JobId//OPId
                //if (!ProductType.Equals(ProductType.None) && !JobId.Equals(String.Empty) && !OPId.Equals(String.Empty))
                //    return true;
                //else
                //    return false;
            }
        }

        /// <summary> 初始化OPInputData</summary>
        public OPInputData()
        {
            BarcodeReaded = String.Empty;
            JobId = String.Empty;
            LotId = String.Empty;
            PartId = String.Empty;
            //TextChangedEvent = new RelayCommand(TextChangedEventConnect, param => true);
            TextChangedEvent = new RelayCommand(e =>
            {
                var args = (KeyEventArgs)e;
                if (args.Key == Key.Enter)
                {
                    CheckInput(BarcodeReaded);
                }
            });
        }
        /// <summary> 確認資料正確性</summary>
        public void CheckInput(String Value)
        {
            if (Value.Length >= 16 && Value[4].Equals('-'))
            {
                JobId = Value;
                BarcodeReaded = String.Empty;
                /*ProductType = ProductType.None;/*///每次條秒掃描時默認都不選
            }
            if (Value.Length == 10 && Value.StartsWith("Z") && Value.EndsWith("$"))
            {
                OPId = Value.Substring(1,8);
                BarcodeReaded = String.Empty;
                /*ProductType = ProductType.None;*///每次條秒掃描時默認都不選
            }
            NotifyPropertyChanged(nameof(EnterComplete));
        }
        /// <summary> 相關輸入變更View</summary>
        public ICommand TextChangedEvent
        {
            get;
            //set { _TextChangedEvent = value; }
        }

        /// <summary> 取得相關資料並回饋PLC</summary>
        private void TextChangedEventConnect(Object Msg)
        {
            CheckInput((String)Msg);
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
