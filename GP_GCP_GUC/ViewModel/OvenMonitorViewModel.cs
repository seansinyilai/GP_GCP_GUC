using GPCore;
using Serilog;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Data;
using System.Windows.Threading;

namespace GP_GCP_GUC
{
    /// <summary>
    /// 設備監控頁與主頁隧道爐圖卡的資料，只讀取 PLC、不寫入。須在畫面執行緒建立。
    /// PLC 未連線時所有數值顯示「—」，格位回到未知
    /// </summary>
    public class OvenMonitorViewModel : NotifyObject
    {
        /// <summary> 可設定的爐內格數上限</summary>
        private const int MaxCapacity = 3000;

        private readonly Dispatcher Dispatcher = Dispatcher.CurrentDispatcher;
        private readonly string CapacityFile;
        private readonly Func<StaffInfo> CurrentUser;
        private readonly EventLogStore EventLog;

        /// <summary> 隧道爐 PLC</summary>
        public GCPPLC PLC { get; }
        /// <summary> 運行模式</summary>
        public LivePoint Mode { get; }
        /// <summary> 主頁圖卡的重點數值</summary>
        public IReadOnlyList<LivePoint> KeyValues { get; }
        /// <summary> 運轉狀態</summary>
        public IReadOnlyList<LivePoint> OperatingSignals { get; }
        /// <summary> 其他訊號</summary>
        public IReadOnlyList<LivePoint> OtherSignals { get; }
        /// <summary> 數值分組</summary>
        public IReadOnlyList<LivePointGroup> Groups { get; }
        /// <summary> 各段</summary>
        public IReadOnlyList<OvenZoneMonitor> Zones { get; }

        public OvenMonitorViewModel(GCPPLC plc, string capacityFile, Func<StaffInfo> currentUser, EventLogStore eventLog)
        {
            PLC = plc;
            CapacityFile = capacityFile;
            CurrentUser = currentUser;
            EventLog = eventLog;

            LivePoint word(string description, string unit = "", double scale = 1, string format = "0") =>
                new LivePoint(plc, description) { Unit = unit, Scale = scale, Format = format };
            LivePoint bit(string description, bool caution = false) => new LivePoint(plc, description) { IsCaution = caution };

            Mode = word("Oven_Mode");
            Mode.TextKeys = new[] { "OvenModeManual", "OvenModeAuto" };
            LivePoint heater = word("Oven_HeaterState");
            heater.TextKeys = new[] { "OvenHeater0", "OvenHeater1", "OvenHeater2", "OvenHeater3", "OvenHeater4" };
            LivePoint inside = word("Oven_Inside");
            LivePoint today = word("Oven_Today");
            LivePoint total = word("Oven_Total");
            LivePoint step = bit("Oven_Step");
            LivePoint stepTime = word("GCP_StepTime", "s", 1, "0.0");//點位已換算
            stepTime.NameKey = "OvenStepTime";
            LivePoint bakeTime = word("Oven_BakeTime", "min", 0.1, "0.0");
            LivePoint current = word("Oven_CurrentL1", "A", 0.001, "0.0");
            LivePoint energy = word("Oven_Energy", "kWh", 0.1, "0.0");

            KeyValues = new[] { inside, today, total, bakeTime, current, energy };
            OperatingSignals = new[]
            {
                bit("Oven_Alive"), bit("Oven_MoveStart"), bit("Oven_MoveStop"), bit("Oven_HeaterStarted"), bit("Oven_HeaterStopped"),
                step, bit("Oven_Upstream"), bit("Oven_Downstream"), bit("Oven_ReadyReceive"), bit("Oven_ReadySend"),
            };
            OtherSignals = new[]
            {
                bit("Oven_RemoteMode"), bit("Oven_RemoteRecipe"),
                bit("Oven_LoadServoPick"), bit("Oven_LoadClipPick"), bit("Oven_LoadServoPut"),
                bit("Oven_UnloadArmPick"), bit("Oven_UnloadClipPut"), bit("Oven_UnloadArmPut"),
                bit("Oven_MonthMaintain", true), bit("Oven_SeasonMaintain", true), bit("Oven_YearMaintain", true),
            };
            Groups = new[]
            {
                new LivePointGroup("OvenGroupProduction", inside, today, total,
                    word("Oven_RackTotal"), word("Oven_RackLoading"), word("Oven_RackUnloading")),
                new LivePointGroup("OvenGroupRecipe", word("Oven_RecipeNo"), stepTime, bakeTime,
                    word("Oven_BoardLength", "mm", 0.1, "0.0"), word("Oven_BoardWidth", "mm", 0.1, "0.0"), word("Oven_BoardThickness", "mm", 0.1, "0.0")),
                new LivePointGroup("OvenGroupPower", heater, current, word("Oven_CurrentL2", "A", 0.001, "0.0"),
                    word("Oven_Voltage", "V", 0.1, "0.0"), word("Oven_Frequency", "Hz", 0.1, "0.0"), word("Oven_PowerFactor", "", 0.001, "0.000"), energy),
                new LivePointGroup("OvenGroupMaintain", word("Oven_MonthDays", "day"), word("Oven_SeasonDays", "day"), word("Oven_YearDays", "day")),
            };
            Zones = Enumerable.Range(1, plc.TempControllers.Count).Select(o => new OvenZoneMonitor(plc, o)).ToArray();

            AlarmRows = Enum.GetValues(typeof(AlarmPoint)).Cast<AlarmPoint>()
                .Select(o => (PointInfoAttribute)Attribute.GetCustomAttribute(typeof(AlarmPoint).GetField(o.ToString()), typeof(PointInfoAttribute)))
                .Where(o => o != null).Select(o => new LivePoint(plc, o.Description)).ToList();
            Alarms = new ListCollectionView(new List<LivePoint>(AlarmRows));
            plc.AlarmChanged += (id, active) => SortAlarms();
            plc.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(PLCStationBase.PLCConnect))
                    SortAlarms();
            };
            SortAlarms();

            _Capacity = LoadCapacity();
            CapacityInput = HasCapacity ? _Capacity.ToString(CultureInfo.InvariantCulture) : string.Empty;
            SaveCapacityCommand = new RelayCommand(o => SaveCapacity(), o => true);
            Map = new OvenMapViewModel(new OvenPositionTracker(Math.Max(1, _Capacity)));
            Feed(step, (value, time) => Map.Tracker.SampleStep(value.HasValue ? value == 1 : (bool?)null, time));
            Feed(inside, (value, time) => Map.Tracker.SampleCount((int?)value, time));
            Feed(total, (value, time) => Map.Tracker.SampleTotal((long?)value, time));
        }

        #region "警報"
        /// <summary> 所有警報，依點位表的順序</summary>
        private readonly List<LivePoint> AlarmRows;
        private int SortPending;
        /// <summary> 警報清單，發生中的排在最上面</summary>
        public ListCollectionView Alarms { get; }

        /// <summary> 重新排列警報。連線時會連續通知很多次，合併成一次</summary>
        private void SortAlarms()
        {
            if (System.Threading.Interlocked.Exchange(ref SortPending, 1) == 1)
                return;
            Dispatcher.BeginInvoke(DispatcherPriority.DataBind, new Action(() =>
            {
                System.Threading.Interlocked.Exchange(ref SortPending, 0);
                var rows = (List<LivePoint>)Alarms.SourceCollection;
                rows.Clear();
                rows.AddRange(AlarmRows.OrderBy(o => o.IsOn ? 0 : 1));
                Alarms.Refresh();
            }));
        }
        #endregion

        #region "格位圖"
        /// <summary> 格位圖</summary>
        public OvenMapViewModel Map { get; }

        /// <summary> 把點位的變化依收到的順序送到畫面執行緒。值在收到當下讀取，短暫的步進訊號才不會漏掉</summary>
        private void Feed(LivePoint point, Action<double?, DateTime> sample)
        {
            void send()
            {
                double? value = point.Value;
                DateTime time = DateTime.Now;
                Dispatcher.BeginInvoke(DispatcherPriority.DataBind, new Action(() => sample(value, time)));
            }
            point.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(LivePoint.Display))
                    send();
            };
            send();
        }

        private int _Capacity;
        /// <summary> 已設定爐內格數。沒有設定時無法推算格位，不顯示格位圖</summary>
        public bool HasCapacity => _Capacity > 0;
        private string _CapacityInput;
        /// <summary> 輸入中的爐內格數</summary>
        public string CapacityInput
        {
            get => _CapacityInput;
            set
            {
                _CapacityInput = value;
                Notify();
            }
        }
        /// <summary> 儲存結果的文字名稱，沒有時為 null</summary>
        public string CapacityMessageKey { get; private set; }
        /// <summary> 儲存爐內格數，只有系統管理員可以</summary>
        public RelayCommand SaveCapacityCommand { get; }

        private static bool IsValidCapacity(string text, out int capacity)
        {
            return int.TryParse(text?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out capacity) && capacity >= 1 && capacity <= MaxCapacity;
        }

        private int LoadCapacity()
        {
            try
            {
                if (File.Exists(CapacityFile) && IsValidCapacity(File.ReadAllText(CapacityFile), out int capacity))
                    return capacity;
            }
            catch (Exception e)
            {
                Log.Logger.Error(e, "爐內格數讀取失敗");
            }
            return 0;
        }

        private void SaveCapacity()
        {
            StaffInfo user = CurrentUser();
            if (user == null || user.Priority < SysPriority.Administrator)
                CapacityMessageKey = "OvenCapacityDenied";
            else if (!IsValidCapacity(CapacityInput, out int capacity))
                CapacityMessageKey = "OvenCapacityInvalid";
            else if (capacity == _Capacity)//沒有變更就不重設格位
                CapacityMessageKey = null;
            else
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(CapacityFile));
                    File.WriteAllText(CapacityFile, capacity.ToString(CultureInfo.InvariantCulture));
                    EventLog.Write(EventCategory.Operation, "EventOvenCapacity", $"{_Capacity} → {capacity}", user.Op_Id);
                    _Capacity = capacity;
                    Map.Tracker.Resize(capacity);
                    CapacityMessageKey = null;
                    Notify(nameof(HasCapacity));
                }
                catch (Exception e)
                {
                    Log.Logger.Error(e, "爐內格數存檔失敗");
                    CapacityMessageKey = "OvenCapacityFailed";
                }
            Notify(nameof(CapacityMessageKey));
        }
        #endregion
    }

    /// <summary> 隧道爐的一段</summary>
    public class OvenZoneMonitor : NotifyObject
    {
        /// <summary> 實際與設定溫度相差超過多少 °C 時標示，與 GSPC-6-GCP-75A 相同</summary>
        private const double DeviationLimit = 10;

        /// <summary> 第幾段</summary>
        public int Number { get; }
        public LivePoint SV { get; }
        public LivePoint PV { get; }
        /// <summary> 電熱電流</summary>
        public LivePoint HeaterCurrent { get; }
        /// <summary> 風車電流</summary>
        public LivePoint BlowerCurrent { get; }
        /// <summary> 排風壓差</summary>
        public LivePoint Exhaust { get; }
        /// <summary> HEPA 壓差</summary>
        public LivePoint Hepa { get; }
        /// <summary> 風門</summary>
        public LivePoint Damper { get; }

        public OvenZoneMonitor(PLCStationBase plc, int number)
        {
            Number = number;
            LivePoint temperature(TempControllerStatusValue kind) =>
                new LivePoint(plc, $"{plc.PLCStation}_TempController{number}_{kind}") { Unit = "°C", Format = "0.0" };//點位已換算
            SV = temperature(TempControllerStatusValue.SV);
            PV = temperature(TempControllerStatusValue.PV);
            HeaterCurrent = new LivePoint(plc, $"Oven_HeaterCurrent{number}") { Unit = "A", Scale = 0.1, Format = "0.0" };
            BlowerCurrent = new LivePoint(plc, $"Oven_BlowerCurrent{number}") { Unit = "A", Scale = 0.1, Format = "0.0" };
            Exhaust = new LivePoint(plc, $"Oven_Exhaust{number}") { Unit = "m/s", Scale = 0.01, Format = "0.00" };
            Hepa = new LivePoint(plc, $"Oven_Hepa{number}") { Unit = "Pa", Scale = 0.1, Format = "0.0" };
            Damper = new LivePoint(plc, $"Oven_Damper{number}") { Unit = "%" };
            foreach (LivePoint point in new[] { SV, PV })
                point.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName != nameof(LivePoint.Display))
                        return;
                    Notify(nameof(DeviationText));
                    Notify(nameof(IsDeviating));
                };
        }

        private double? Deviation => PV.Value - SV.Value;
        /// <summary> 實際溫度減設定溫度</summary>
        public string DeviationText => Deviation?.ToString("+0.0;-0.0;0.0", CultureInfo.InvariantCulture) ?? LivePoint.NoValue;
        /// <summary> 溫差超過門檻</summary>
        public bool IsDeviating => Deviation is double value && Math.Abs(Math.Round(value, 3)) > DeviationLimit;
    }
}
