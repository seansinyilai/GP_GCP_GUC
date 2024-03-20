using GPCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    public enum ControlPoint
    {
        /// <summary> PCLink</summary>
        [PointInfo(Device.M, "PCLink")]
        M130,
        /// <summary> LotManagementEnabled</summary>
        [PointInfo(Device.M, "LotManagementEnabled")]
        M5010,
        ///// <summary> FrameUp</summary>
        //[PointInfo(Device.M, "FrameUp")]
        //M8600,
        /////// <summary> ClampSubstrate</summary>
        ////[PointInfo(Device.M, "SubstrateIn")]
        ////M8601,
        ///// <summary> ClampSubstrate</summary>
        //[PointInfo(Device.M, "ClampSubstrate")]
        //M8601,
        ///// <summary> FrameUp</summary>
        //[PointInfo(Device.M, "FrameUp2")]
        //M8602,
        ///// <summary> FrameIn (入烤箱)</summary>
        //[PointInfo(Device.M, "FrameIn")]
        //M8603,
        ///// <summary> FrameOut (出烤箱)</summary>
        //[PointInfo(Device.M, "FrameOut")]
        //M8604,
        ///// <summary> FrameOut (出烤箱)</summary>
        //[PointInfo(Device.M, "FrameOutPlatform")]
        //M8605,
        ///// <summary> ClampSubstrate</summary>
        //[PointInfo(Device.M, "UnClampSubstrate")]
        //M8606,
        ///// <summary> FrameRecycle</summary>
        //[PointInfo(Device.M, "FrameRecycle")]
        //M8607,
        ///// <summary> Oven One Cycle</summary>
        //[PointInfo(Device.M, "OvenOneCycle")]
        //M8608,
        ///// <summary> PCB Move Start</summary>
        //[PointInfo(Device.M, "PCBMoveStart")]
        //M8609,
        ///// <summary> PCB Move Stop</summary>
        //[PointInfo(Device.M, "PCBMoveStop")]
        //M8610,
        ///// <summary> HeaterOn</summary>
        //[PointInfo(Device.M, "HeaterOn")]
        //M8611,
        ///// <summary> HeaterOff</summary>
        //[PointInfo(Device.M, "HeaterOff")]
        //M8612,
        ///// <summary> PLC->PC進板</summary>
        //[PointInfo(Device.M, "LoadReadID")]
        //M8615,
        ///// <summary> PLC->PC出板</summary>
        //[PointInfo(Device.M, "UnLoadReadID")]
        //M8616,
    }
}
