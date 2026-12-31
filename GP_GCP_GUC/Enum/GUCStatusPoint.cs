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
        /// <summary> 0 熄燈、1 點燈中、2 點燈完成、3 熄燈冷卻中 </summary>
        [PointInfo(Device.D, "UV_LampState")]
        D30,
        //M630 是「輸送啟動」命令，不是機台狀態，不可當狀態使用，見 GUCControlPoint。這台 PLC 沒有機台狀態點位

        /// <summary> 燈1使用時數 </summary>
        [PointInfo(Device.CAL, "Lamp1UsedHoursO", Operator = Operator.Composite, OperatorA = "D180", OperatorB = "D181")]
        Lamp1UsedHoursO,
        /// <summary> 燈1使用時數 </summary>
        [PointInfo(Device.CAL, "Lamp1UsedHours", Operator = Operator.DivisionN ,OperatorA ="Lamp1UsedHoursO",OperatorB = "10")]
        Lamp1UsedHours,
        /// <summary> 燈1使用時數 </summary>
        [PointInfo(Device.D, "Lamp1UsedHours1")]
        D180,
        /// <summary> 燈1使用時數 </summary>
        [PointInfo(Device.D, "Lamp1UsedHours2")]
        D181,

        /// <summary> 燈2使用時數 </summary>
        [PointInfo(Device.CAL, "Lamp2UsedHoursO", Operator = Operator.Composite, OperatorA = "D184", OperatorB = "D185")]
        Lamp2UsedHoursO,
        /// <summary> 燈2使用時數 </summary>
        [PointInfo(Device.CAL, "Lamp2UsedHours", Operator = Operator.DivisionN ,OperatorA ="Lamp2UsedHoursO",OperatorB = "10")]
        Lamp2UsedHours,
        /// <summary> 燈2使用時數 </summary>
        [PointInfo(Device.D, "Lamp2UsedHours1")]
        D184,
        /// <summary> 燈2使用時數 </summary>
        [PointInfo(Device.D, "Lamp2UsedHours2")]
        D185,

        /// <summary> 燈3使用時數 </summary>
        [PointInfo(Device.CAL, "Lamp3UsedHoursO", Operator = Operator.Composite, OperatorA = "D280", OperatorB = "D281")]
        Lamp3UsedHoursO,
        /// <summary> 燈3使用時數 </summary>
        [PointInfo(Device.CAL, "Lamp3UsedHours", Operator = Operator.DivisionN ,OperatorA ="Lamp3UsedHoursO",OperatorB = "10")]
        Lamp3UsedHours,
        /// <summary> 燈3使用時數 </summary>
        [PointInfo(Device.D, "Lamp3UsedHours1")]
        D280,
        /// <summary> 燈3使用時數 </summary>
        [PointInfo(Device.D, "Lamp3UsedHours2")]
        D281,

        /// <summary> 燈4使用時數 </summary>
        [PointInfo(Device.CAL, "Lamp4UsedHoursO", Operator = Operator.Composite, OperatorA = "D284", OperatorB = "D285")]
        Lamp4UsedHoursO,
        /// <summary> 燈4使用時數 </summary>
        [PointInfo(Device.CAL, "Lamp4UsedHours", Operator = Operator.DivisionN ,OperatorA ="Lamp4UsedHoursO",OperatorB = "10")]
        Lamp4UsedHours,
        /// <summary> 燈4使用時數 </summary>
        [PointInfo(Device.D, "Lamp4UsedHours1")]
        D284,
        /// <summary> 燈4使用時數 </summary>
        [PointInfo(Device.D, "Lamp4UsedHours2")]
        D285,

        /// <summary> 燈1總使用時數 </summary>
        [PointInfo(Device.CAL, "Lamp1TotalUsedHoursO", Operator = Operator.Composite, OperatorA = "D182", OperatorB = "D183")]
        Lamp1TotalUsedHoursO,
        /// <summary> 燈1總使用時數 </summary>
        [PointInfo(Device.CAL, "Lamp1TotalUsedHours", Operator = Operator.DivisionN ,OperatorA ="Lamp1TotalUsedHoursO",OperatorB = "1")]
        Lamp1TotalUsedHours,
        /// <summary> 燈1總使用時數 </summary>
        [PointInfo(Device.D, "Lamp1TotalUsedHours1")]
        D182,
        /// <summary> 燈1總使用時數 </summary>
        [PointInfo(Device.D, "Lamp1TotalUsedHours2")]
        D183,

        /// <summary> 燈1總使用時數 </summary>
        [PointInfo(Device.CAL, "Lamp2TotalUsedHoursO", Operator = Operator.Composite, OperatorA = "D186", OperatorB = "D187")]
        Lamp2TotalUsedHoursO,
        /// <summary> 燈1總使用時數 </summary>
        [PointInfo(Device.CAL, "Lamp2TotalUsedHours", Operator = Operator.DivisionN ,OperatorA ="Lamp2TotalUsedHoursO",OperatorB = "1")]
        Lamp2TotalUsedHours,
        /// <summary> 燈1總使用時數 </summary>
        [PointInfo(Device.D, "Lamp2TotalUsedHours1")]
        D186,
        /// <summary> 燈1總使用時數 </summary>
        [PointInfo(Device.D, "Lamp2TotalUsedHours2")]
        D187,

        /// <summary> 燈1總使用時數 </summary>
        [PointInfo(Device.CAL, "Lamp3TotalUsedHoursO", Operator = Operator.Composite, OperatorA = "D282", OperatorB = "D283")]
        Lamp3TotalUsedHoursO,
        /// <summary> 燈1總使用時數 </summary>
        [PointInfo(Device.CAL, "Lamp3TotalUsedHours", Operator = Operator.DivisionN ,OperatorA ="Lamp3TotalUsedHoursO",OperatorB = "1")]
        Lamp3TotalUsedHours,
        /// <summary> 燈1總使用時數 </summary>
        [PointInfo(Device.D, "Lamp3TotalUsedHours1")]
        D282,
        /// <summary> 燈1總使用時數 </summary>
        [PointInfo(Device.D, "Lamp3TotalUsedHours2")]
        D283,

        /// <summary> 燈1總使用時數 </summary>
        [PointInfo(Device.CAL, "Lamp4TotalUsedHoursO", Operator = Operator.Composite, OperatorA = "D286", OperatorB = "D287")]
        Lamp4TotalUsedHoursO,
        /// <summary> 燈1總使用時數 </summary>
        [PointInfo(Device.CAL, "Lamp4TotalUsedHours", Operator = Operator.DivisionN ,OperatorA ="Lamp4TotalUsedHoursO",OperatorB = "1")]
        Lamp4TotalUsedHours,
        /// <summary> 燈1總使用時數 </summary>
        [PointInfo(Device.D, "Lamp4TotalUsedHours1")]
        D286,
        /// <summary> 燈1總使用時數 </summary>
        [PointInfo(Device.D, "Lamp4TotalUsedHours2")]
        D287,
    }
}
