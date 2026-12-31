using GPCore;

namespace GP_GCP_GUC
{
    /// <summary>
    /// 只供「設備監視」顯示的烤箱點位，依點位表 GCP-712A_2606033 MES.xlsx，全部只讀取、不上報 SV。
    /// 各段的排風、電流、HEPA 與風門由 GCPPLC.InitMonitorPoint 依段數產生
    /// </summary>
    public enum OvenMonitorPoint
    {
        #region "狀態位元"
        /// <summary> 搬移啟動</summary>
        [PointInfo(Device.M, "Oven_MoveStart")]
        M9001,
        /// <summary> 搬移停止</summary>
        [PointInfo(Device.M, "Oven_MoveStop")]
        M9002,
        /// <summary> 加熱系統啟動完成</summary>
        [PointInfo(Device.M, "Oven_HeaterStarted")]
        M9003,
        /// <summary> 加熱系統停止完成</summary>
        [PointInfo(Device.M, "Oven_HeaterStopped")]
        M9004,
        /// <summary> 前機連線運轉／中斷</summary>
        [PointInfo(Device.M, "Oven_Upstream")]
        M9005,
        /// <summary> 後機連線運轉／中斷</summary>
        [PointInfo(Device.M, "Oven_Downstream")]
        M9006,
        /// <summary> 本地／遠端模式</summary>
        [PointInfo(Device.M, "Oven_RemoteMode")]
        M9009,
        /// <summary> 本地／遠端配方</summary>
        [PointInfo(Device.M, "Oven_RemoteRecipe")]
        M9010,
        /// <summary> 設備心跳</summary>
        [PointInfo(Device.M, "Oven_Alive")]
        M9011,
        /// <summary> 準備接收面板</summary>
        [PointInfo(Device.M, "Oven_ReadyReceive")]
        M9020,
        /// <summary> 準備發送面板</summary>
        [PointInfo(Device.M, "Oven_ReadySend")]
        M9021,
        /// <summary> 年保養通知</summary>
        [PointInfo(Device.M, "Oven_YearMaintain")]
        M9022,
        /// <summary> 季保養通知</summary>
        [PointInfo(Device.M, "Oven_SeasonMaintain")]
        M9023,
        /// <summary> 月保養通知</summary>
        [PointInfo(Device.M, "Oven_MonthMaintain")]
        M9024,
        /// <summary> 主傳動步進訊號</summary>
        [PointInfo(Device.M, "Oven_Step")]
        M9030,
        /// <summary> 進料伺服取板訊號</summary>
        [PointInfo(Device.M, "Oven_LoadServoPick")]
        M9031,
        /// <summary> 進料夾爪夾板訊號</summary>
        [PointInfo(Device.M, "Oven_LoadClipPick")]
        M9032,
        /// <summary> 進料伺服放板訊號</summary>
        [PointInfo(Device.M, "Oven_LoadServoPut")]
        M9033,
        /// <summary> 出料旋臂夾板訊號</summary>
        [PointInfo(Device.M, "Oven_UnloadArmPick")]
        M9034,
        /// <summary> 出料夾爪放板訊號</summary>
        [PointInfo(Device.M, "Oven_UnloadClipPut")]
        M9035,
        /// <summary> 出料旋臂放板訊號</summary>
        [PointInfo(Device.M, "Oven_UnloadArmPut")]
        M9036,
        #endregion
        #region "數值"
        /// <summary> 運行模式：0 手動、1 自動</summary>
        [PointInfo(Device.D, "Oven_Mode")]
        D9030,
        /// <summary> 電熱狀態：0 關閉、1 加熱、2 到溫、3 冷卻、4 節能</summary>
        [PointInfo(Device.D, "Oven_HeaterState")]
        D9032,
        /// <summary> 總生產數量，兩個字組，低位在前（D9036 為高位）</summary>
        [PointInfo(Device.D, "Oven_Total")]
        D9035,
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
        [PointInfo(Device.D, "Oven_CurrentL1_H")]
        D9051,
        /// <summary> 電力表 L2 電流，0.001A，兩個字組</summary>
        [PointInfo(Device.D, "Oven_CurrentL2")]
        D9052,
        [PointInfo(Device.D, "Oven_CurrentL2_H")]
        D9053,
        /// <summary> 電力表電壓，0.1V，兩個字組</summary>
        [PointInfo(Device.D, "Oven_Voltage")]
        D9054,
        [PointInfo(Device.D, "Oven_Voltage_H")]
        D9055,
        /// <summary> 電力表用電量，0.1kWh，兩個字組</summary>
        [PointInfo(Device.D, "Oven_Energy")]
        D9056,
        [PointInfo(Device.D, "Oven_Energy_H")]
        D9057,
        /// <summary> 電力表頻率，0.1Hz</summary>
        [PointInfo(Device.D, "Oven_Frequency")]
        D9058,
        /// <summary> 電力表功率因數，0.001</summary>
        [PointInfo(Device.D, "Oven_PowerFactor")]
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
        [PointInfo(Device.D, "Oven_BakeTime")]
        D9192,
        /// <summary> 板長，0.1mm</summary>
        [PointInfo(Device.D, "Oven_BoardLength")]
        D9194,
        /// <summary> 板寬，0.1mm</summary>
        [PointInfo(Device.D, "Oven_BoardWidth")]
        D9196,
        /// <summary> 板厚，0.1mm</summary>
        [PointInfo(Device.D, "Oven_BoardThickness")]
        D9198,
        #endregion
    }
}
