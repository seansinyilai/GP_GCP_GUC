using GPCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    public enum GUCStatusPoint
    {
        //[PointInfo(Device.D, "UVConveyorSpeedSV", LoggedActionPoint = "TRUE", Operator = Operator.DivisionC, OperatorA = "100")]
        //[SECSSV]
        //D8600,
        //[PointInfo(Device.D, "LampState")]
        //D8601,
        [PointInfo(Device.D, "UV_LampState")]
        M530,
        [PointInfo(Device.D, "UV_MachineState")]
        M630,
    }
}
