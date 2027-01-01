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
        /// <summary> 機台狀態：0 停止、1 運轉、2 閒置、3 故障</summary>
        [PointInfo(Device.D, "ProcessState")]
        D9031,
        /// <summary> LotManagementEnabled</summary>
        [PointInfo(Device.M, "LotManagementEnabled")]
        M5010,
        /// <summary> 搬移啟動</summary>
        //[PointInfo(Device.M, "Oven_MoveStart")]
        //M9001,
        /// <summary> 搬移停止</summary>
        //[PointInfo(Device.M, "Oven_MoveStop")]
        //M9002,
        /// <summary> 加熱系統啟動完成</summary>
        //[PointInfo(Device.M, "Oven_HeaterStarted")]
        //M9003,
        /// <summary> 加熱系統停止完成</summary>
        //[PointInfo(Device.M, "Oven_HeaterStopped")]
        //M9004,
        /// <summary> 前機連線運轉／中斷</summary>
        //[PointInfo(Device.M, "Oven_Upstream")]
        //M9005,
        /// <summary> 後機連線運轉／中斷</summary>
        //[PointInfo(Device.M, "Oven_Downstream")]
        //M9006,
        /// <summary> 本地／遠端模式</summary>
        //[PointInfo(Device.M, "Oven_RemoteMode")]
        //M9009,
        /// <summary> 本地／遠端配方</summary>
        //[PointInfo(Device.M, "Oven_RemoteRecipe")]
        //M9010,
        /// <summary> 設備心跳</summary>
        //[PointInfo(Device.M, "Oven_Alive")]
        //M9011,
        /// <summary> 準備接收面板</summary>
        //[PointInfo(Device.M, "Oven_ReadyReceive")]
        //M9020,
        /// <summary> 準備發送面板</summary>
        //[PointInfo(Device.M, "Oven_ReadySend")]
        //M9021,
        /// <summary> 年保養通知</summary>
        //[PointInfo(Device.M, "Oven_YearMaintain")]
        //M9022,
        /// <summary> 季保養通知</summary>
        //[PointInfo(Device.M, "Oven_SeasonMaintain")]
        //M9023,
        /// <summary> 月保養通知</summary>
        //[PointInfo(Device.M, "Oven_MonthMaintain")]
        //M9024,
        /// <summary> 主傳動步進訊號</summary>
        //[PointInfo(Device.M, "Oven_Step")]
        //M9030,
        /// <summary> 進料伺服取板訊號</summary>
        //[PointInfo(Device.M, "Oven_LoadServoPick")]
        //M9031,
        /// <summary> 進料夾爪夾板訊號</summary>
        //[PointInfo(Device.M, "Oven_LoadClipPick")]
        //M9032,
        /// <summary> 進料伺服放板訊號</summary>
        //[PointInfo(Device.M, "Oven_LoadServoPut")]
        //M9033,
        /// <summary> 出料旋臂夾板訊號</summary>
        //[PointInfo(Device.M, "Oven_UnloadArmPick")]
        //M9034,
        /// <summary> 出料夾爪放板訊號</summary>
        //[PointInfo(Device.M, "Oven_UnloadClipPut")]
        //M9035,
        /// <summary> 出料旋臂放板訊號</summary>
        //[PointInfo(Device.M, "Oven_UnloadArmPut")]
        //M9036,
        /// <summary> 運行模式：0 手動、1 自動</summary>
        [PointInfo(Device.D, "Oven_Mode")]
        D9030,
        /// <summary> 電熱狀態：0 關閉、1 加熱、2 到溫、3 冷卻、4 節能</summary>
        [PointInfo(Device.D, "Oven_HeaterState")]
        D9032,
        /// <summary> 總生產數量，兩個字組，低位在前（D9036 為高位）</summary>
        [PointInfo(Device.D, "Oven_Total")]
        D9035,
        /// <summary> 總生產數量（高位）</summary>
        [PointInfo(Device.D, "Oven_Total_H")]
        D9036,
        /// <summary> 今日產能</summary>
        [PointInfo(Device.D, "Oven_Today")]
        D9037,
        /// <summary> 爐內件數</summary>
        [PointInfo(Device.D, "Oven_Inside")]
        D9039,
        /// <summary> 年保養累積天數</summary>
        [PointInfo(Device.D, "Oven_YearDays")]
        D9046,
        /// <summary> 季保養累積天數</summary>
        [PointInfo(Device.D, "Oven_SeasonDays")]
        D9047,
        /// <summary> 月保養累積天數</summary>
        [PointInfo(Device.D, "Oven_MonthDays")]
        D9048,
        /// <summary> 電力表 L1 電流，0.001A，兩個字組</summary>
        [PointInfo(Device.D, "Oven_CurrentL1")]
        D9050,
        /// <summary> 電力表 L1 電流（高位）</summary>
        [PointInfo(Device.D, "Oven_CurrentL1_H")]
        D9051,
        /// <summary> 電力表 L2 電流，0.001A，兩個字組</summary>
        [PointInfo(Device.D, "Oven_CurrentL2")]
        D9052,
        /// <summary> 電力表 L2 電流（高位）</summary>
        [PointInfo(Device.D, "Oven_CurrentL2_H")]
        D9053,
        /// <summary> 電力表電壓，0.1V，兩個字組</summary>
        [PointInfo(Device.D, "Oven_Voltage")]
        D9054,
        /// <summary> 電力表電壓（高位）</summary>
        [PointInfo(Device.D, "Oven_Voltage_H")]
        D9055,
        /// <summary> 電力表用電量，0.1kWh，兩個字組</summary>
        [PointInfo(Device.D, "Oven_Energy")]
        D9056,
        /// <summary> 電力表用電量（高位）</summary>
        [PointInfo(Device.D, "Oven_Energy_H")]
        D9057,
        /// <summary> 電力表頻率，0.1Hz</summary>
        [PointInfo(Device.D, "Oven_Frequency", Operator = Operator.DivisionC, OperatorA = "10")]
        D9058,
        /// <summary> 電力表功率因數，0.001</summary>
        [PointInfo(Device.D, "Oven_PowerFactor", Operator = Operator.DivisionC, OperatorA = "1000")]
        D9059,
        /// <summary> 總板架數量</summary>
        [PointInfo(Device.D, "Oven_RackTotal")]
        D9060,
        /// <summary> 進料板架號</summary>
        [PointInfo(Device.D, "Oven_RackLoading")]
        D9061,
        /// <summary> 出料板架號</summary>
        [PointInfo(Device.D, "Oven_RackUnloading")]
        D9062,
        /// <summary> 配方號</summary>
        [PointInfo(Device.D, "Oven_RecipeNo")]
        D9100,
        /// <summary> 總烘烤時間，0.1 分</summary>
        [PointInfo(Device.D, "Oven_BakeTime", Operator = Operator.DivisionC, OperatorA = "10")]
        D9192,
        /// <summary> 板長，0.1mm</summary>
        [PointInfo(Device.D, "Oven_BoardLength", Operator = Operator.DivisionC, OperatorA = "10")]
        D9194,
        /// <summary> 板寬，0.1mm</summary>
        [PointInfo(Device.D, "Oven_BoardWidth", Operator = Operator.DivisionC, OperatorA = "10")]
        D9196,
        /// <summary> 板厚，0.1mm</summary>
        [PointInfo(Device.D, "Oven_BoardThickness", Operator = Operator.DivisionC, OperatorA = "10")]
        D9198,
        /// <summary> 第 1 段排風壓差，0.01m/s</summary>
        [PointInfo(Device.D, "Oven_Exhaust1", Operator = Operator.DivisionC, OperatorA = "100")]
        D9250,
        /// <summary> 第 2 段排風壓差，0.01m/s</summary>
        [PointInfo(Device.D, "Oven_Exhaust2", Operator = Operator.DivisionC, OperatorA = "100")]
        D9251,
        /// <summary> 第 3 段排風壓差，0.01m/s</summary>
        [PointInfo(Device.D, "Oven_Exhaust3", Operator = Operator.DivisionC, OperatorA = "100")]
        D9252,
        /// <summary> 第 4 段排風壓差，0.01m/s</summary>
        [PointInfo(Device.D, "Oven_Exhaust4", Operator = Operator.DivisionC, OperatorA = "100")]
        D9253,
        /// <summary> 第 5 段排風壓差，0.01m/s</summary>
        [PointInfo(Device.D, "Oven_Exhaust5", Operator = Operator.DivisionC, OperatorA = "100")]
        D9254,
        /// <summary> 第 6 段排風壓差，0.01m/s</summary>
        [PointInfo(Device.D, "Oven_Exhaust6", Operator = Operator.DivisionC, OperatorA = "100")]
        D9255,
        /// <summary> 第 7 段排風壓差，0.01m/s</summary>
        [PointInfo(Device.D, "Oven_Exhaust7", Operator = Operator.DivisionC, OperatorA = "100")]
        D9256,
        /// <summary> 第 8 段排風壓差，0.01m/s</summary>
        [PointInfo(Device.D, "Oven_Exhaust8", Operator = Operator.DivisionC, OperatorA = "100")]
        D9257,
        /// <summary> 第 9 段排風壓差，0.01m/s</summary>
        [PointInfo(Device.D, "Oven_Exhaust9", Operator = Operator.DivisionC, OperatorA = "100")]
        D9258,
        /// <summary> 第 10 段排風壓差，0.01m/s</summary>
        [PointInfo(Device.D, "Oven_Exhaust10", Operator = Operator.DivisionC, OperatorA = "100")]
        D9259,
        /// <summary> 第 11 段排風壓差，0.01m/s</summary>
        [PointInfo(Device.D, "Oven_Exhaust11", Operator = Operator.DivisionC, OperatorA = "100")]
        D9260,
        /// <summary> 第 12 段排風壓差，0.01m/s</summary>
        [PointInfo(Device.D, "Oven_Exhaust12", Operator = Operator.DivisionC, OperatorA = "100")]
        D9261,
        /// <summary> 第 1 段電熱電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_HeaterCurrent1", Operator = Operator.DivisionC, OperatorA = "10")]
        D9300,
        /// <summary> 第 2 段電熱電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_HeaterCurrent2", Operator = Operator.DivisionC, OperatorA = "10")]
        D9301,
        /// <summary> 第 3 段電熱電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_HeaterCurrent3", Operator = Operator.DivisionC, OperatorA = "10")]
        D9302,
        /// <summary> 第 4 段電熱電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_HeaterCurrent4", Operator = Operator.DivisionC, OperatorA = "10")]
        D9303,
        /// <summary> 第 5 段電熱電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_HeaterCurrent5", Operator = Operator.DivisionC, OperatorA = "10")]
        D9304,
        /// <summary> 第 6 段電熱電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_HeaterCurrent6", Operator = Operator.DivisionC, OperatorA = "10")]
        D9305,
        /// <summary> 第 7 段電熱電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_HeaterCurrent7", Operator = Operator.DivisionC, OperatorA = "10")]
        D9306,
        /// <summary> 第 8 段電熱電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_HeaterCurrent8", Operator = Operator.DivisionC, OperatorA = "10")]
        D9307,
        /// <summary> 第 9 段電熱電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_HeaterCurrent9", Operator = Operator.DivisionC, OperatorA = "10")]
        D9308,
        /// <summary> 第 10 段電熱電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_HeaterCurrent10", Operator = Operator.DivisionC, OperatorA = "10")]
        D9309,
        /// <summary> 第 11 段電熱電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_HeaterCurrent11", Operator = Operator.DivisionC, OperatorA = "10")]
        D9310,
        /// <summary> 第 12 段電熱電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_HeaterCurrent12", Operator = Operator.DivisionC, OperatorA = "10")]
        D9311,
        /// <summary> 第 1 段風車電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_BlowerCurrent1", Operator = Operator.DivisionC, OperatorA = "10")]
        D9350,
        /// <summary> 第 2 段風車電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_BlowerCurrent2", Operator = Operator.DivisionC, OperatorA = "10")]
        D9351,
        /// <summary> 第 3 段風車電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_BlowerCurrent3", Operator = Operator.DivisionC, OperatorA = "10")]
        D9352,
        /// <summary> 第 4 段風車電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_BlowerCurrent4", Operator = Operator.DivisionC, OperatorA = "10")]
        D9353,
        /// <summary> 第 5 段風車電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_BlowerCurrent5", Operator = Operator.DivisionC, OperatorA = "10")]
        D9354,
        /// <summary> 第 6 段風車電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_BlowerCurrent6", Operator = Operator.DivisionC, OperatorA = "10")]
        D9355,
        /// <summary> 第 7 段風車電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_BlowerCurrent7", Operator = Operator.DivisionC, OperatorA = "10")]
        D9356,
        /// <summary> 第 8 段風車電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_BlowerCurrent8", Operator = Operator.DivisionC, OperatorA = "10")]
        D9357,
        /// <summary> 第 9 段風車電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_BlowerCurrent9", Operator = Operator.DivisionC, OperatorA = "10")]
        D9358,
        /// <summary> 第 10 段風車電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_BlowerCurrent10", Operator = Operator.DivisionC, OperatorA = "10")]
        D9359,
        /// <summary> 第 11 段風車電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_BlowerCurrent11", Operator = Operator.DivisionC, OperatorA = "10")]
        D9360,
        /// <summary> 第 12 段風車電流，0.1A</summary>
        [PointInfo(Device.D, "Oven_BlowerCurrent12", Operator = Operator.DivisionC, OperatorA = "10")]
        D9361,
        /// <summary> 第 1 段HEPA 壓差，0.1Pa</summary>
        [PointInfo(Device.D, "Oven_Hepa1", Operator = Operator.DivisionC, OperatorA = "10")]
        D9400,
        /// <summary> 第 2 段HEPA 壓差，0.1Pa</summary>
        [PointInfo(Device.D, "Oven_Hepa2", Operator = Operator.DivisionC, OperatorA = "10")]
        D9401,
        /// <summary> 第 3 段HEPA 壓差，0.1Pa</summary>
        [PointInfo(Device.D, "Oven_Hepa3", Operator = Operator.DivisionC, OperatorA = "10")]
        D9402,
        /// <summary> 第 4 段HEPA 壓差，0.1Pa</summary>
        [PointInfo(Device.D, "Oven_Hepa4", Operator = Operator.DivisionC, OperatorA = "10")]
        D9403,
        /// <summary> 第 5 段HEPA 壓差，0.1Pa</summary>
        [PointInfo(Device.D, "Oven_Hepa5", Operator = Operator.DivisionC, OperatorA = "10")]
        D9404,
        /// <summary> 第 6 段HEPA 壓差，0.1Pa</summary>
        [PointInfo(Device.D, "Oven_Hepa6", Operator = Operator.DivisionC, OperatorA = "10")]
        D9405,
        /// <summary> 第 7 段HEPA 壓差，0.1Pa</summary>
        [PointInfo(Device.D, "Oven_Hepa7", Operator = Operator.DivisionC, OperatorA = "10")]
        D9406,
        /// <summary> 第 8 段HEPA 壓差，0.1Pa</summary>
        [PointInfo(Device.D, "Oven_Hepa8", Operator = Operator.DivisionC, OperatorA = "10")]
        D9407,
        /// <summary> 第 9 段HEPA 壓差，0.1Pa</summary>
        [PointInfo(Device.D, "Oven_Hepa9", Operator = Operator.DivisionC, OperatorA = "10")]
        D9408,
        /// <summary> 第 10 段HEPA 壓差，0.1Pa</summary>
        [PointInfo(Device.D, "Oven_Hepa10", Operator = Operator.DivisionC, OperatorA = "10")]
        D9409,
        /// <summary> 第 11 段HEPA 壓差，0.1Pa</summary>
        [PointInfo(Device.D, "Oven_Hepa11", Operator = Operator.DivisionC, OperatorA = "10")]
        D9410,
        /// <summary> 第 12 段HEPA 壓差，0.1Pa</summary>
        [PointInfo(Device.D, "Oven_Hepa12", Operator = Operator.DivisionC, OperatorA = "10")]
        D9411,
        /// <summary> 第 1 段風門，%</summary>
        [PointInfo(Device.D, "Oven_Damper1")]
        D9450,
        /// <summary> 第 2 段風門，%</summary>
        [PointInfo(Device.D, "Oven_Damper2")]
        D9451,
        /// <summary> 第 3 段風門，%</summary>
        [PointInfo(Device.D, "Oven_Damper3")]
        D9452,
        /// <summary> 第 4 段風門，%</summary>
        [PointInfo(Device.D, "Oven_Damper4")]
        D9453,
        /// <summary> 第 5 段風門，%</summary>
        [PointInfo(Device.D, "Oven_Damper5")]
        D9454,
        /// <summary> 第 6 段風門，%</summary>
        [PointInfo(Device.D, "Oven_Damper6")]
        D9455,
        /// <summary> 第 7 段風門，%</summary>
        [PointInfo(Device.D, "Oven_Damper7")]
        D9456,
        /// <summary> 第 8 段風門，%</summary>
        [PointInfo(Device.D, "Oven_Damper8")]
        D9457,
        /// <summary> 第 9 段風門，%</summary>
        [PointInfo(Device.D, "Oven_Damper9")]
        D9458,
        /// <summary> 第 10 段風門，%</summary>
        [PointInfo(Device.D, "Oven_Damper10")]
        D9459,
        /// <summary> 第 11 段風門，%</summary>
        [PointInfo(Device.D, "Oven_Damper11")]
        D9460,
        /// <summary> 第 12 段風門，%</summary>
        [PointInfo(Device.D, "Oven_Damper12")]
        D9461,
    }
}
