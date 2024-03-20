using GP_SECS_GEM;
using GPCore;
using GPCore.PLCConnect;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 一種基礎的UV電流器沒有其他想法只有監控功能</summary>
    public class UVCurrentController : ControllerBase
    {
        private GPPLCValueInfo _PV;
        /// <summary> 取得目前溫度值</summary>
        public String PV
        {
            get { return _PV.DemoVal; }
        }

        /// <summary> 溫度控制器</summary>
        public UVCurrentController(GPPLCGate link, PLCStation pLCStation, String Name, List<GPPLCValueInfo> GPPLCInfoList, EqpBase eqpBase) : base(link, pLCStation, Name, eqpBase)
        {
            IEnumerable<GPPLCValueInfo> Tmp = GPPLCInfoList.Where(o => o.Description.StartsWith(ControllerName));
            _PV = Tmp.First(o => o.Description.Contains($"{UVCurrentControllerStatusValue.PV}"));
            _PV.ValChanged = ValueChanged;
            _PV.ValChanged += (o) => { NotifyPropertyChanged(nameof(PV)); };
        }
    }
}
