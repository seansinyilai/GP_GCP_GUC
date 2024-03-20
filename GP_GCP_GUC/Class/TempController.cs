using GP_SECS_GEM;
using GPCore;
using GPCore.PLCConnect;
using System.Collections.Generic;
using System.Linq;

namespace GP_GCP_GUC
{
    /// <summary> 一種基礎的溫控器沒有其他想法只有監控功能</summary>
    public class TempController : ControllerBase
    {
        private GPPLCValueInfo _TargTemp;
        private GPPLCValueInfo _TemperaturePV;

        /// <summary> 取得目標溫度設定值</summary>
        public string TargTempValue
        {
            get { return _TargTemp.DemoVal; }
        }
        /// <summary> 取得目前溫度值</summary>
        public string TemperaturePVValue
        {
            get { return _TemperaturePV.DemoVal; }
        }
        /// <summary> 溫度控制器</summary>
        public TempController(GPPLCGate link, PLCStation pLCStation, string Name, List<GPPLCValueInfo> GPPLCInfoList, EqpBase eqpBase) : base(link, pLCStation, Name, eqpBase)
        {
            IEnumerable<GPPLCValueInfo> Tmp = GPPLCInfoList.Where(o => o.Description.StartsWith(ControllerName));
            _TargTemp = Tmp.First(o => o.Description.Contains("SV"));
            _TargTemp.ValChanged += ValueChanged;
            _TargTemp.ValChanged += (o) => { NotifyPropertyChanged(nameof(TargTempValue)); };
            _TemperaturePV = Tmp.First(o => o.Description.Contains("PV"));
            _TemperaturePV.ValChanged += ValueChanged;
            _TemperaturePV.ValChanged += (o) => { NotifyPropertyChanged(nameof(TemperaturePVValue)); };
        }
    }
}
