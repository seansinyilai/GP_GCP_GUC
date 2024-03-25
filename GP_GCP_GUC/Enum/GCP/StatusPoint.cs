using GPCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary>蒐集資料位置</summary>
    public enum StatusPoint
    {
        //[PointInfo(Device.D, "SubstrateLength", LoggedActionPoint = "TRUE", Operator = Operator.DivisionC, OperatorA = "10")]
        //D8600,
        //[PointInfo(Device.D, "SubstrateWidth", LoggedActionPoint = "TRUE", Operator = Operator.DivisionC, OperatorA = "10")]
        //D8601,
        //[PointInfo(Device.D, "SubstrateThickness", LoggedActionPoint = "TRUE", Operator = Operator.DivisionC, OperatorA = "10")]
        //D8602,
        //[PointInfo(Device.D, "OvenTime", LoggedActionPoint = "TRUE")]
        //D8603,
        //[PointInfo(Device.D, "WarmUpState")]
        //D8608,
        //[PointInfo(Device.D, "ProcessState")]
        //D8609,
        [PointInfo(Device.D, "ProcessState")]
        D740,
        /// <summary> LotManagementEnabled</summary>
        [PointInfo(Device.M, "LotManagementEnabled")]
        M5010,
    }
}
