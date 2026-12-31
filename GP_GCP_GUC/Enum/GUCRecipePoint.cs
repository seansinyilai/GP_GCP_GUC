using GPCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 配方功能用到的點</summary>
    public enum GUCRecipePoint
    {
        ///// <summary> 輸送速度</summary>
        //[PointInfo(Device.D, "Speed")]
        //[PPAttribute("Speed", "30", Min = "30", Max = "150")]
        //D600,

        [PointInfo(Device.D, "GUCF_ConveyorSpeed", Operator = Operator.DivisionC, OperatorA = "10")]
        D290,
        //[PointInfo(Device.D, "GUC.UVController1.UVPower")]
        //D310,
        //[PointInfo(Device.D, "GUC.UVController2.UVPower")]
        //D311,
        //[PointInfo(Device.D, "GUC.UVController3.UVPower")]
        //D312,
        //[PointInfo(Device.D, "GUC.UVController4.UVPower")]
        //D313,
        //[PointInfo(Device.M, "GUC.UV1Use.IsUse")]
        //M395,
        //[PointInfo(Device.M, "GUC.UV2Use.IsUse")]
        //M396,
        //[PointInfo(Device.M, "GUC.UV3Use.IsUse")]
        //M397,
        //[PointInfo(Device.M, "GUC.UV4Use.IsUse")]
        //M398,
    }
}
