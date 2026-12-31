using GPCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary>
    /// GUCJ 用CP
    /// </summary>
    public enum GUCControlPoint
    {
        /// <summary> 輸送啟動，保持型：1 運轉、0 停止</summary>
        [PointInfo(Device.M, "UV_ConveyorRun")]
        M630,
        /// <summary> 點燈啟動，保持型：1 點燈、0 熄燈。輸送要先啟動</summary>
        [PointInfo(Device.M, "UV_LampRun")]
        M632,
        ///// <summary> Auto</summary>
        //[PointInfo(Device.M, "Auto")]
        //M8600,
        ///// <summary> LightOn</summary>
        //[PointInfo(Device.M, "LightOn")]
        //M8601,
        ///// <summary> Auto</summary>
        //[PointInfo(Device.M, "Auto")]
        //M8608,
        ///// <summary> PCB Move Start</summary>
        //[PointInfo(Device.M, "PCBMoveStart")]
        //M8609,
        ///// <summary> PCB Move Stop</summary>
        //[PointInfo(Device.M, "PCBMoveStop")]
        //M8610,
    }
}
