using GPCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 配方功能用到的點</summary>
    public enum RecipePoint
    {
        ///// <summary> 輸送速度</summary>
        //[PointInfo(Device.D, "Speed")]
        //[PPAttribute("Speed", "30", Min = "30", Max = "150")]
        //D600,
        //[PointInfo(Device.D, "PPName1")]
        //D8800,
        //[PointInfo(Device.D, "PPName2")]
        //D8801,
        //[PointInfo(Device.D, "PPName3")]
        //D8802,
        //[PointInfo(Device.D, "PPName4")]
        //D8803,
        //[PointInfo(Device.D, "PPName5")]
        //D8804,
        //[PointInfo(Device.D, "PPName6")]
        //D8805,
        //[PointInfo(Device.D, "PPName7")]
        //D8806,
        //[PointInfo(Device.D, "PPName8")]
        //D8807,
        //[PointInfo(Device.D, "PPName9")]
        //D8808,
        //[PointInfo(Device.D, "PPName10")]
        //D8809,
        //[PointInfo(Device.D, "GCP.BakeTime.BakeTime")]
        //D820,
        /// <summary> 步進時間，PLC 目前採用的值（唯讀）</summary>
        [PointInfo(Device.D, "GCP_StepTime", Operator = Operator.DivisionC, OperatorA = "10")]
        D9190,
        //以下為寫入用的位址，名稱是 Write_ 加上對應的讀取點位名稱
        [PointInfo(Device.D, "Write_GCP_StepTime", Operator = Operator.DivisionC, OperatorA = "10")]
        D9690,
        [PointInfo(Device.D, "Write_GCP_TempController1_SV", Operator = Operator.DivisionC, OperatorA = "10")]
        D9650,
        [PointInfo(Device.D, "Write_GCP_TempController2_SV", Operator = Operator.DivisionC, OperatorA = "10")]
        D9651,
        [PointInfo(Device.D, "Write_GCP_TempController3_SV", Operator = Operator.DivisionC, OperatorA = "10")]
        D9652,
        [PointInfo(Device.D, "Write_GCP_TempController4_SV", Operator = Operator.DivisionC, OperatorA = "10")]
        D9653,
        [PointInfo(Device.D, "Write_GCP_TempController5_SV", Operator = Operator.DivisionC, OperatorA = "10")]
        D9654,
        [PointInfo(Device.D, "Write_GCP_TempController6_SV", Operator = Operator.DivisionC, OperatorA = "10")]
        D9655,
        [PointInfo(Device.D, "Write_GCP_TempController7_SV", Operator = Operator.DivisionC, OperatorA = "10")]
        D9656,
        [PointInfo(Device.D, "Write_GCP_TempController8_SV", Operator = Operator.DivisionC, OperatorA = "10")]
        D9657,
        [PointInfo(Device.D, "Write_GCP_TempController9_SV", Operator = Operator.DivisionC, OperatorA = "10")]
        D9658,
        [PointInfo(Device.D, "Write_GCP_TempController10_SV", Operator = Operator.DivisionC, OperatorA = "10")]
        D9659,
        [PointInfo(Device.D, "Write_GCP_TempController11_SV", Operator = Operator.DivisionC, OperatorA = "10")]
        D9660,
        [PointInfo(Device.D, "Write_GCP_TempController12_SV", Operator = Operator.DivisionC, OperatorA = "10")]
        D9661,
        //[PointInfo(Device.D, "GCP.TempController1.SV", Operator = Operator.DivisionC, OperatorA = "10")]
        //D800,
        //[PointInfo(Device.D, "GCP.TempController2.SV", Operator = Operator.DivisionC, OperatorA = "10")]
        //D801,
        //[PointInfo(Device.D, "GCP.TempController3.SV", Operator = Operator.DivisionC, OperatorA = "10")]
        //D802,
        //[PointInfo(Device.D, "GCP.TempController4.SV", Operator = Operator.DivisionC, OperatorA = "10")]
        //D803,
        //[PointInfo(Device.D, "GCP.TempController5.SV", Operator = Operator.DivisionC, OperatorA = "10")]
        //D804,
        //[PointInfo(Device.D, "GCP.TempController6.SV", Operator = Operator.DivisionC, OperatorA = "10")]
        //D805,
        //[PointInfo(Device.D, "GCP.TempController7.SV", Operator = Operator.DivisionC, OperatorA = "10")]
        //D806,
        //[PointInfo(Device.D, "GCP.TempController8.SV", Operator = Operator.DivisionC, OperatorA = "10")]
        //D807,
        //[PointInfo(Device.D, "GCP.TempController9.SV", Operator = Operator.DivisionC, OperatorA = "10")]
        //D808,
        //[PointInfo(Device.D, "GCP.TempController10.SV", Operator = Operator.DivisionC, OperatorA = "10")]
        //D809,
        //[PointInfo(Device.D, "GCP.TempController11.SV", Operator = Operator.DivisionC, OperatorA = "10")]
        //D810,
    }
}
