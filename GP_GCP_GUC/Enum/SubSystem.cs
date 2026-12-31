using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 對應子系統</summary>
    public enum SubSystem
    {
        Main,
        ProductionHistory,
        AlarmHistory,
        ParameterSet,
        GEMConfig,
        PPManager,
        StaffManager,
        TemperatureHistory,
        /// <summary> 設備監控（隧道爐）</summary>
        UnitMonitor
    }
}
