using GP_SECS_GEM;
using GPCore;
using GPCore.PLCConnect;
using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 個別控制器的Base(目前因為跟PLC有關 SO...)</summary>
    public abstract class ControllerBase : INotifyPropertyChanged
    {
        /// <summary> SECS可轉發的清單列表 </summary>
        private EqpBase EqpBase;
        /// <summary> 連結的方式</summary>
        private GPPLCGate _Link;
        /// <summary> 連結的方式</summary>
        private GPPLCGate Link
        {
            get { return _Link; }
        }
        /// <summary> = = 尚須知道哪個PLC = =</summary>
        private PLCStation _PLCStation;
        /// <summary> = = 尚須知道哪個PLC = =</summary>
        private PLCStation PLCStation
        {
            get { return _PLCStation; }
        }
        /// <summary> 還要幫他取名...</summary>
        private String _ControllerName;
        /// <summary> 還要幫他取名...</summary>
        public String ControllerName
        {
            get { 
                return _ControllerName;
            }
        }
        /// <summary> 個別控制器的Base(目前因為跟PLC有關 SO...)</summary>
        public ControllerBase(GPPLCGate link, PLCStation pLCStation, String Name, EqpBase eqpBase)
        {
            EqpBase = eqpBase;
            _Link = link;
            _PLCStation = pLCStation;
            _ControllerName = Name;
        }
        /// <summary> 設定參數</summary>
        protected void SetValue(String Define, String Value)
        {
            Link.GPServiceClient.SetDeviceByDefine(((int)PLCStation).ToString(), new string[1] { $"{ControllerName}_{Define}" }, new string[1] { Value });
        }
        /// <summary> 為了值變而值變</summary>
        protected void ValueChanged(GPPLCValueInfo o)
        {
            int? tmp = SECSTool.GEM?.GemSVDataUpdateNew(EqpBase.EqpSVViewModel, o.Description, Convert.ToDouble(o.DemoVal));
            if (tmp != null && !tmp.Equals(0))
            {
                Log.Logger.Warning($"ControllerBase UpdateSV Error, Name = {o.Description}, Code = {tmp}");
            }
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
