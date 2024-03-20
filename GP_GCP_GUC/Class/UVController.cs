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
    /// <summary> 一種基礎的UV控制器沒有其他想法只有監控功能</summary>
    public class UVController : ControllerBase
    {
        private readonly GPPLCValueInfo _PowerOn;
        private readonly GPPLCValueInfo _EnergeSV;
        private readonly GPPLCValueInfo _EnergePV;
        /// <summary> 取得目前是否開燈</summary>
        public String PowerOn
        {
            get
            {
                if (_PowerOn.DemoVal.Equals("1"))
                {
                    return "ON";
                }
                else
                {
                    return "OFF";
                }
            }
        }
        /// <summary> 取得目標溫度設定值</summary>
        public string EnergeSV
        {
            get { return _EnergeSV.DemoVal; }
        }
        /// <summary> 取得目前溫度值</summary>
        public String EnergePV
        {
            get { return _EnergePV.DemoVal; }
        }

        /// <summary> 溫度控制器</summary>
        public UVController(GPPLCGate link, PLCStation pLCStation, String Name, List<GPPLCValueInfo> GPPLCInfoList, EqpBase eqpBase) : base(link, pLCStation, Name, eqpBase)
        {
            IEnumerable<GPPLCValueInfo> Tmp = GPPLCInfoList.Where(o => o.Description.StartsWith(ControllerName));
            _PowerOn = Tmp.First(o => o.Description.Contains($"{UVControllerStatusValue.PowerOn}"));
            _PowerOn.ValChanged += ValueChanged;
            _PowerOn.ValChanged += (o) => { NotifyPropertyChanged(nameof(PowerOn)); };
            _EnergeSV = Tmp.First(o => o.Description.Contains($"{UVControllerStatusValue.UVPower}"));
            _EnergeSV.ValChanged += ValueChanged;
            _EnergeSV.ValChanged += (o) => { NotifyPropertyChanged(nameof(EnergeSV)); };
        }
    }
}
