using GP_SECS_GEM;
using GPCore;
using GPCore.PLCConnect;
using GPCore.ProcessProgram;
using QSACTIVEXLib;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace GP_GCP_GUC
{
    /// <summary> GUCJPLC</summary>
    public class GUCJPLC : PLCStationBase
    {
        #region "Property Define"
        /// <summary> 全版彈跳視窗繫結</summary>
        public CheckPopUp CheckPopUp
        {
            get;
        }
        /// <summary> 溫控器s</summary>
        public List<TempController> TempControllers
        {
            get;
        }
        /// <summary> UV燈s</summary>
        public List<UVController> UVControllers
        {
            get;
        }
        /// <summary> UV電流表s</summary>
        public List<UVCurrentController> UVCurrentControllers
        {
            get;
        }

        /// <summary> 確認Machine狀態</summary>
        public string MachineStatus
        {
            get
            {
                return GPPLCInfoList.First(o => o.Description.Equals("Auto")).DemoVal;
            }
        }
        /// <summary> 取得搬移開始</summary>
        public GPPLCValueInfo MoventStart
        {
            get
            {
                return GPPLCInfoList.Find(o => o.Description.Equals("PCBMoveStart"));
            }
        }
        /// <summary> 取得搬移停止</summary>
        public GPPLCValueInfo MoventStop
        {
            get
            {
                return GPPLCInfoList.Find(o => o.Description.Equals("PCBMoveStop"));
            }
        }
        ///// <summary> 輸送速度</summary>
        //public GPPLCValueInfo ConveyorSpeed
        //{
        //    get
        //    {
        //        return GPPLCInfoList.Find(o => o.Point.Equals(GUCStatusPoint.D8600.ToString()));
        //    }
        //}
        /// <summary> 實際點燈狀態（D30）的顯示文字代碼，文字在 LanguagesControl。未連線、尚未讀到或未定義的值都視為未知</summary>
        public string LampStateKey
        {
            get
            {
                string val = this[LampStateDescription]?.Val;
                return PLCConnect && LampStates.Contains(val) ? $"LampState{val}" : "LampStateUnknown";
            }
        }
        private const string LampStateDescription = "UV_LampState";
        /// <summary> 0 熄燈、1 點燈中、2 點燈完成、3 熄燈冷卻中</summary>
        private static readonly string[] LampStates = { "0", "1", "2", "3" };

        #endregion "Property Define"
        #region "Initial"
        private static readonly Type DefaultSP = typeof(GUCStatusPoint);
        private static readonly Type DefaultCP = typeof(GUCControlPoint);
        private static readonly Type DefaultAP = typeof(GUCFAlarmPoint);
        /// <summary> GUCJ</summary>
        public GUCJPLC(GPPLCGate gPServiceClient, PLCStation P, int eqpnum, int uvcount, Type SP = null, Type AP = null, Type CP = null) : base(gPServiceClient, P, eqpnum)
        {

            CheckPopUp = Application.Current.FindResource("CheckPopUp") as CheckPopUp;
            PLCConnect = false;
            UVControllers = new List<UVController>();
            InitialPoint(SP ?? DefaultSP);
            InitialLampState();
            //InitAlarmSetting();
            InitAlarmSetting(AP ?? DefaultAP);
            InitControlSetting(CP ?? DefaultCP);
            InitRecipeSetting();
            InitialUVController(uvcount);
            InitialCurrentController();
            InitFrameSetting();
        }
        /// <summary> 初始化生產參數</summary>
        private void InitialPoint(Type TEnum)
        {
            foreach (var recordPoint in Enum.GetValues(TEnum))
            {
                FieldInfo fi = recordPoint.GetType().GetField(recordPoint.ToString());
                PointInfoAttribute[] PointInfoAttribute = (PointInfoAttribute[])fi.GetCustomAttributes(typeof(PointInfoAttribute), false);
                SECSSVAttribute[] SECSAttribute = (SECSSVAttribute[])fi.GetCustomAttributes(typeof(SECSSVAttribute), false);
                if (PointInfoAttribute != null && PointInfoAttribute.Length > 0)
                {
                    var Tmp = new GPPLCValueInfo()
                    {
                        Device = PointInfoAttribute[0].Device,
                        Point = recordPoint.ToString(),
                        Description = PointInfoAttribute[0].Description,
                        Val = "-1",
                        LoggedActionPoint = PointInfoAttribute[0].LoggedActionPoint,
                        Operator = PointInfoAttribute[0].Operator,
                        OperandA = PointInfoAttribute[0].OperatorA,
                        OperandB = PointInfoAttribute[0].OperatorB,
                        InOut = PointInfoAttribute[0].InOut
                    };
                    if (SECSAttribute != null && SECSAttribute.Length > 0)
                    {
                        Tmp.ValChanged += o =>
                        {
                            var tmp = SECSTool.GEM?.GemSVDataUpdateNew(EqpBase.EqpSVViewModel, $"{PLCStation}_{o.Description}", Convert.ToDouble(o.DemoVal));
                            if (tmp != null && !tmp.Equals(0))
                            {
                                Log.Logger.Warning($"ControllerBase UpdateSV Error, Name = {o.Description }, Code = {tmp}");
                            }
                            MachineRecordRecord = true;
                        };
                    }
                    Tmp.ValChanged += o =>
                    {
                        if ((Tmp.LoggedActionPoint ?? string.Empty).Equals("TRUE") && PLCConnect.Equals(true))
                        {
                            MachineRecordRecord = true;
                        }

                        var tmp = SECSTool.GEM?.GemSVDataUpdateNew(EqpBase.EqpSVViewModel, $"{PLCStation}_{o.Description}", Convert.ToDouble(o.DemoVal));
                        if (tmp != null && !tmp.Equals(0))
                        {
                            Log.Logger.Warning($"ControllerBase UpdateSV Error, Name = {o.Description}, Code = {tmp}");
                        }
                        MachineRecordRecord = true;

                        if (Tmp.Description.Equals("LampState"))
                        {
                            SECSTool.GEM.GemSVDataUpdateNew(base.EqpBase.EqpSVViewModel, "GUCJR_LampState", Tmp.DemoVal);
                            switch (Tmp.DemoVal)
                            {
                                case "0":
                                    SECSTool.GEM.AxQGWrapper.EventReportSend(508);//Idel
                                    break;
                                case "1":
                                    SECSTool.GEM.AxQGWrapper.EventReportSend(509);//Lightup
                                    break;
                                case "2":
                                    SECSTool.GEM.AxQGWrapper.EventReportSend(510);//Complete
                                    break;
                                case "3":
                                    SECSTool.GEM.AxQGWrapper.EventReportSend(511);//cool
                                    break;
                            }
                            SECSTool.GEM.AxQGWrapper.EventReportSend(507);
                        }
                    };
                    GPPLCInfoList.Add(Tmp);
                }
            };
        }
        /// <summary> 點位或連線狀態變動時，更新畫面的點燈狀態</summary>
        private void InitialLampState()
        {
            //不用 ValChanged：排在前面的 SV 更新若丟出例外，後面的處理就不會執行
            this[LampStateDescription].PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(GPPLCValueInfo.Val))
                {
                    NotifyPropertyChanged(nameof(LampStateKey));
                    CheckLampWentOut();
                }
            };
            PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(PLCConnect))
                {
                    NotifyPropertyChanged(nameof(LampStateKey));
                    CheckLampWentOut();
                }
            };
        }
        private void InitAlarmSetting(Type TEnum)
        {
            List<string> AlarmArray = new List<string>();
            foreach (GUCFAlarmPoint recordPoint in Enum.GetValues(typeof(GUCFAlarmPoint)))
            {
                FieldInfo fi = recordPoint.GetType().GetField(recordPoint.ToString());
                PointInfoAttribute[] PointInfoAttribute = (PointInfoAttribute[])fi.GetCustomAttributes(typeof(PointInfoAttribute), false);
                if (PointInfoAttribute != null && PointInfoAttribute.Length > 0)
                {
                    var Tmp = new GPPLCValueInfo()
                    {
                        Device = PointInfoAttribute[0].Device,
                        Point = recordPoint.ToString(),
                        Description = PointInfoAttribute[0].Description,
                        Val = "-1",
                    };
                    GPPLCInfoList.Add(Tmp);
                    WatchAlarm(Tmp);
                    //AlarmManager.InsertAlarmData(new EqpAlarmClass() { ID = PointInfoAttribute[0].Description, Down = "0" });
                    //AlarmArray.Add(PointInfoAttribute[0].Description);
                    Tmp.ValChanged += Alarmlamda;
                }
            };
        }

        private void Alarmlamda(GPPLCValueInfo gPPLCValueInfo)
        {
            KccHost.Current?.Alarm(gPPLCValueInfo.Description, gPPLCValueInfo.Val.Equals("1"));
            var Tmp = EqpBase.EqpAlarmViewModel.DataCollection.First(o => o.ID.Equals(gPPLCValueInfo.Description));
            if (!Tmp.Down.Equals(gPPLCValueInfo.Val))
            {
                if (gPPLCValueInfo.Val.Equals("1"))
                {
                    if (int.TryParse(Tmp.ID, out int VID))
                    {
                        //Int32.TryParse(Tmp.CD, out Int32 VCD);
                        var A = SECSTool.GEM?.AxQGWrapper.AlarmReportSend(VID, 128);//發生；等級取自 EqpAlarm.csv 的 ALCD 欄
                    }

                    MongodbConnect.DBConnect.InsertData("GCP_GUC", "AlarmRecord", new AlarmRecord(gPPLCValueInfo.Description, true, "Oven"));
                }
                else
                {
                    if (int.TryParse(Tmp.ID, out int VID))
                    {
                        var A = SECSTool.GEM?.AxQGWrapper.AlarmReportSend(VID, 0);
                    }
                    MongodbConnect.DBConnect.InsertData("GCP_GUC", "AlarmRecord", new AlarmRecord(gPPLCValueInfo.Description, false, "Oven"));
                }
                Tmp.Down = gPPLCValueInfo.Val;
                //AlarmStateChange?.Invoke();
                SECSTool.UpdateEqpbase(EqpBase);
                NotifyPropertyChanged(nameof(AlarmState));
            }
            //if (gPPLCValueInfo.Device.Equals(Device.F))
            //{
            //    var Tmp = AlarmManager.DataCollection.First(o => o.ID.Equals(gPPLCValueInfo.Description));
            //    if (!Tmp.Down.Equals(gPPLCValueInfo.Val))
            //    {
            //        Tmp.Down = gPPLCValueInfo.Val;
            //        DataRecords.AlarmRecord(Tmp.ID, Convert.ToBoolean(Convert.ToInt16(Tmp.Down)), Convert.ToInt32(MachineStatus));
            //        AlarmManager.UpdateAlarmData(Tmp);
            //    }
            //}
            //else if (gPPLCValueInfo.Device.Equals(Device.D))//伺服錯誤
            //{
            //    var Tmp = AlarmManager.DataCollection.First(o => o.ID.Equals(gPPLCValueInfo.Description));
            //    if (!Tmp.Down.Equals(gPPLCValueInfo.Val))
            //    {
            //        if (gPPLCValueInfo.Val.Equals("0"))
            //        {
            //            //DBConnect.InsertData("GCP_GUC", "Alarm", new AlarmRecord(gPPLCValueInfo.Description, false, "Servomechanism"));
            //            DataRecords.ServomechanismLog.Error($"{gPPLCValueInfo.Description}異常結束");
            //        }
            //        else
            //        {
            //            DataRecords.ServomechanismLog.Error($"{gPPLCValueInfo.Description}異常發生,異常代碼{gPPLCValueInfo.Val}");
            //            //DBConnect.InsertData("GCP_GUC", "Alarm", new AlarmRecord(gPPLCValueInfo.Description, true, "Servomechanism", gPPLCValueInfo.Val));
            //        }
            //        Tmp.Down = gPPLCValueInfo.Val;
            //        AlarmManager.UpdateAlarmData(Tmp);
            //    }
            //}
        }
        private void InitControlSetting(Type TEnum)
        {
            foreach (var recordPoint in Enum.GetValues(TEnum))
            {
                FieldInfo fi = recordPoint.GetType().GetField(recordPoint.ToString());
                PointInfoAttribute[] PointInfoAttribute = (PointInfoAttribute[])fi.GetCustomAttributes(typeof(PointInfoAttribute), false);
                if (PointInfoAttribute != null && PointInfoAttribute.Length > 0)
                {
                    var Tmp = new GPPLCValueInfo()
                    {
                        Device = PointInfoAttribute[0].Device,
                        Point = recordPoint.ToString(),
                        Description = PointInfoAttribute[0].Description,
                        Val = "-1",
                        InOut = PointInfoAttribute[0].InOut
                    };
                    Tmp.ValChanged += p =>
                    {
                        if (p.Val.Equals("1"))
                        {
                            try
                            {
                                switch (p.Description)
                                {
                                    case "LightOn":
                                        //NotifyPropertyChanged(nameof(LightOff));
                                        break;
                                    default:
                                        break;
                                }
                            }
                            catch (Exception ee)
                            {
                                ee.ToString();
                            }
                        }
                        if (p.Val.Equals("0"))
                        {
                            switch (p.Description)
                            {
                                case "LightOn":
                                    //NotifyPropertyChanged(nameof(LightOff));
                                    break;
                                default:
                                    break;
                            }
                        }
                    };
                    GPPLCInfoList.Add(Tmp);
                }
            };
        }
        /// <summary> 初始化配方資料</summary>
        private void InitRecipeSetting()
        {
            foreach (GUCRecipePoint recipePoint in Enum.GetValues(typeof(GUCRecipePoint)))
            {
                FieldInfo fi = recipePoint.GetType().GetField(recipePoint.ToString());
                PointInfoAttribute[] PointInfoAttribute = (PointInfoAttribute[])fi.GetCustomAttributes(typeof(PointInfoAttribute), false);
                if (PointInfoAttribute != null && PointInfoAttribute.Length > 0)
                {
                    var Tmp = new GPPLCValueInfo()
                    {
                        Device = PointInfoAttribute[0].Device,
                        Point = recipePoint.ToString(),
                        Description = PointInfoAttribute[0].Description,
                        Operator = PointInfoAttribute[0].Operator,
                        OperandA = PointInfoAttribute[0].OperatorA,
                        Val = "-1",
                    };
                    Tmp.ValChanged += o =>
                    {
                        var tmp = SECSTool.GEM?.GemSVDataUpdateNew(EqpBase.EqpSVViewModel, $"{o.Description}", Convert.ToDouble(o.DemoVal));
                        if (tmp != null && !tmp.Equals(0))
                        {
                            Log.Logger.Warning($"InitRecipeSetting UpdateSV Error, Name = {o.Description}, Code = {tmp}");
                        }
                    };
                    GPPLCInfoList.Add(Tmp);
                }
            };
        }
        /// <summary> 初始化Frame資料</summary>
        private void InitFrameSetting()
        {
        }
        /// <summary> 初始化UV控制器</summary>
        private void InitialUVController(int uvcount)
        {
            //foreach (UVControllers uvController in Enum.GetValues(typeof(UVControllers)))
            for(UVControllers uvController = GP_GCP_GUC.UVControllers.UVController1; uvController <= (UVControllers)uvcount; uvController++)
            {
                GPPLCInfoList.Add(new GPPLCValueInfo()
                {
                    Device = Device.D,
                    Point = OvenDeviceDictionary.DeviceDictionary[$"{uvController}_{UVControllerStatusValue.PowerOn}"],
                    Description = $"{PLCStation}_{uvController}_{UVControllerStatusValue.PowerOn}",
                    Val = "-1",
                    Operator = Operator.DivisionC,
                    OperandA = "1",
                    LoggedActionPoint = "TRUE",
                    ValChanged = o =>
                    {
                        MachineRecordRecord = true;
                    }
                });

                GPPLCInfoList.Add(new GPPLCValueInfo()
                {
                    Device = Device.D,
                    Point = OvenDeviceDictionary.DeviceDictionary[$"{uvController}_{UVControllerStatusValue.UVPower}"],
                    Description = $"{PLCStation}_{uvController}_{UVControllerStatusValue.UVPower}",
                    Val = "-1",
                    Operator = Operator.DivisionC,
                    OperandA = "1",
                    LoggedActionPoint = "TRUE",
                    ValChanged = o =>
                    {
                        MachineRecordRecord = true;
                    }
                });
                UVControllers.Add(new UVController(GPServiceClien, PLCStation, $"{PLCStation}_{uvController}", GPPLCInfoList,base.EqpBase));
            }
        }
        /// <summary> 初始化電流表</summary>
        private void InitialCurrentController()
        {
            foreach (UVCurrentControllers CurrentController in Enum.GetValues(typeof(UVCurrentControllers)))
            {
                GPPLCInfoList.Add(new GPPLCValueInfo()
                {
                    Device = Device.D,
                    Point = OvenDeviceDictionary.DeviceDictionary[$"{CurrentController}_{UVCurrentControllerStatusValue.PV}"],
                    Description = $"{PLCStation}_{CurrentController}_{UVCurrentControllerStatusValue.PV}",
                    Val = "-1",
                    Operator = Operator.DivisionC,
                    OperandA = "100",
                    //ValChanged = o =>
                    //{
                    //    MachineRecordRecord = true;
                    //}
                });
                UVCurrentControllers.Add(new UVCurrentController(GPServiceClien, PLCStation, $"{PLCStation}_{CurrentController}", GPPLCInfoList,base.EqpBase));
            }
        }
        #endregion "Initial"
        #region "委派區域"
        /// <summary> Select PP </summary>
        /// <param name="P"> Process Program</param>
        public Task<bool> PPSelectLamda(PPBase<ProcessProgram> P)
        {
            return Task.Run(() =>
            {
                List<string> PPDefine = new List<string>();
                List<string> Value = new List<string>();
                //for (int i = 0; i <= 9; i++)
                //{
                //    PPDefine.Add("RecipeName" + i);
                //}
                //if (P.ProcessProgramName == null) { P.ProcessProgramName = string.Empty; }
                //foreach (short s in P.ProcessProgramName.PadRight(20, ' ').Substring(0, 20).HTNOASCIItoShorts())
                //{
                //    Value.Add(s.ToString());
                //}
                P.ProcessProgram.ProcessProgramItems.ForEach(
                    Item =>
                    {
                        Item.ProcessProgramItemParameters.ForEach(
                            o =>
                            {
                                if (o.IsPLCValue.Equals(true))
                                {
                                    var Tmp = GPPLCInfoList.Find(p => p.Description.Equals($"{Item.CCode}")); //=> p.Description.Equals($"{Item.CCode}.{o.PParamName}"));
                                    if (Tmp != null)
                                    {
                                        PPDefine.Add($"{Item.CCode}"); //.Add($"{Item.CCode}.{o.PParamName}");
                                        //Value.Add(o.Value.ObjectData.ToString());
                                        if (o.Value.ObjectType.Equals(SECSII_DATA_TYPE.BOOLEAN_TYPE))
                                            Value.Add(Convert.ToInt32(o.Value.ObjectData).ToString());
                                        else
                                        {
                                            if (Tmp.Operator.Equals(Operator.DivisionC))
                                            {
                                                Value.Add((Convert.ToDouble(o.Value.ObjectData.ToString()) * Convert.ToInt32(Tmp.OperandA)).ToString());
                                            }
                                            else
                                            {
                                                Value.Add(o.Value.ObjectData.ToString());
                                            }
                                        }
                                    }
                                    else
                                    {
                                        Tmp = GPPLCInfoList.Find(p => p.Description.Equals($"{o.PParamName}"));
                                        if (Tmp != null)
                                        {
                                            PPDefine.Add($"{o.PParamName}");
                                            if (o.Value.ObjectType.Equals(SECSII_DATA_TYPE.BOOLEAN_TYPE))
                                                Value.Add(Convert.ToInt32(o.Value.ObjectData).ToString());
                                            else
                                            {
                                                if (Tmp.Operator.Equals(Operator.DivisionC))
                                                {
                                                    Value.Add((Convert.ToDouble(o.Value.ObjectData.ToString()) * Convert.ToInt32(Tmp.OperandA)).ToString());
                                                }
                                                else
                                                {
                                                    Value.Add(o.Value.ObjectData.ToString());
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            );
                    }
                    );
                if (PLCConnect.Equals(true))
                {
                    GPServiceClien.GPServiceClient?.SetDeviceByDefine(
                        ((int)PLCStation).ToString(),
                        PPDefine.ToArray(),
                        Value.ToArray()
                                    );
                    //寫入沒有回傳結果，等閘道回報點位後比對
                    Task.Delay(TimeSpan.FromSeconds(5)).Wait();
                    for (int i = 0; i < PPDefine.Count; i++)
                    {
                        string actual = GPPLCInfoList.First(p => p.Description.Equals(PPDefine[i])).Val;
                        if (!IsWritten(actual, Value[i]))
                        {
                            Log.Logger.Warning($"UV 配方 {P.ProcessProgramName} 的 {PPDefine[i]} 寫入 {Value[i]}，回讀為 {actual}");
                            return false;
                        }
                    }
                    return true;
                }
                else
                {
                    return false;
                }
            }
            );
        }
        #region "輸送與點燈"
        private const string ConveyorRunDescription = "UV_ConveyorRun";
        private const string LampRunDescription = "UV_LampRun";
        /// <summary> 等 PLC 回報寫入結果的時間</summary>
        private static readonly TimeSpan WriteTimeout = TimeSpan.FromSeconds(5);
        /// <summary> 輸送啟動後，等多久才點燈。PLC 沒有「輸送已運轉」的點位，只能等固定時間</summary>
        private static readonly TimeSpan ConveyorStartDelay = TimeSpan.FromSeconds(5);
        /// <summary> 點燈、熄燈後，等 D30 改變的時間</summary>
        private static readonly TimeSpan LampTimeout = TimeSpan.FromSeconds(10);
        /// <summary> 保護 M630、M632 的寫入順序，熄燈後不可再被點燈流程寫回 1</summary>
        private readonly object LampLock = new object();
        /// <summary> 點燈流程進行中時不為 null，熄燈時用來取消</summary>
        private CancellationTokenSource LampStarting;
        /// <summary> 正在等待熄燈結果的次數。D30 還沒更新時，不可把舊值當成已點燈</summary>
        private int LampStopping;
        /// <summary> 上次讀到 D30 時燈是亮的</summary>
        private bool LampSeenOn;
        /// <summary> 最近一次寫入輸送啟動的時間</summary>
        private DateTime ConveyorStartTime;
        /// <summary> 會使輸送停止的警報：緊急停止、變頻器異常、輸送馬達過載。M630 是命令，這時仍可能是 1</summary>
        private static readonly string[] ConveyorAlarms = { "4147", "4160", "4163" };
        private const string ConveyorKept = "\n輸送啟動命令仍保持，輸送可能正在運轉或在警報排除後運轉 / Conveyor command kept, conveyor may be running or may restart after alarm reset";
        /// <summary> 等 M632 讀回的時間。D30 可能比 M632 先更新</summary>
        private static readonly TimeSpan LampWentOutDelay = TimeSpan.FromSeconds(2);
        private const string PLCNotConnected = "UV 機 PLC 未連線 / UV PLC not connected";
        private const string LampOnCancelled = "點燈已被熄燈命令取消 / Lamp on cancelled by lamp off";
        private const string LampMayBeOn = "無法確認已熄燈，燈可能還亮著，請在機台確認 / Lamp may still be on, check the machine";
        /// <summary> 不是由 PC 熄燈，燈卻熄了，而且點燈命令仍為 1</summary>
        public event Action LampWentOut;
        /// <summary> D30 為點燈中或點燈完成</summary>
        public bool IsLampOn => this[LampStateDescription].Val == "1" || this[LampStateDescription].Val == "2";
        private bool IsLampOff => this[LampRunDescription].Val == "0" && (this[LampStateDescription].Val == "0" || this[LampStateDescription].Val == "3");
        /// <summary> 先啟動輸送，再點燈。會等待 PLC 反應，不可在畫面執行緒呼叫</summary>
        /// <param name="blocked"> 等待輸送後再檢查一次的條件，回傳不能點燈的原因，可以點燈時為 null</param>
        /// <returns> 失敗原因，成功時為 null</returns>
        public string LampOn(Func<string> blocked)
        {
            CancellationTokenSource starting = new CancellationTokenSource();
            lock (LampLock)
            {
                if (LampStopping > 0)
                    return "正在熄燈，請稍候 / Lamp is being turned off";
                if (LampStarting != null)
                    return "正在點燈，請稍候 / Lamp is already being turned on";
                if (PLCConnect && IsLampOn)
                    return this[LampRunDescription].Val == "1" ? null : "燈還亮著，但點燈命令已是 0，可能正在熄燈。請等熄燈完成再點燈 / Lamp is still on but its command is off, wait until it is off";
                string reason = LampOnBlocked();
                if (reason != null)
                    return reason;
                LampStarting = starting;
            }
            try
            {
                lock (LampLock)
                {
                    if (starting.IsCancellationRequested)
                        return LampOnCancelled;
                    if (this[ConveyorRunDescription].Val != "1")
                    {
                        ConveyorStartTime = DateTime.UtcNow;
                        WritePoint(ConveyorRunDescription, "1");
                    }
                }
                if (!WaitFor(() => this[ConveyorRunDescription].Val == "1", WriteTimeout, starting.Token))
                    return starting.IsCancellationRequested ? LampOnCancelled + ConveyorKept : "無法確認輸送已啟動，未點燈。輸送可能正在運轉，請在機台確認 / Conveyor start not confirmed, lamp not turned on. Conveyor may be running, check the machine";
                TimeSpan remaining = ConveyorStartTime + ConveyorStartDelay - DateTime.UtcNow;
                if (remaining > TimeSpan.Zero)
                    starting.Token.WaitHandle.WaitOne(remaining < ConveyorStartDelay ? remaining : ConveyorStartDelay);
                string changed = blocked();
                if (changed != null)
                    return changed + ConveyorKept;
                lock (LampLock)
                {
                    if (starting.IsCancellationRequested)
                        return LampOnCancelled + ConveyorKept;
                    changed = LampOnBlocked();//等待期間狀態可能已改變
                    if (changed != null)
                        return changed + ConveyorKept;
                    if (this[ConveyorRunDescription].Val != "1")
                        return "輸送啟動命令已被清除，未點燈 / Conveyor command was cleared, lamp not turned on";
                    WritePoint(LampRunDescription, "1");
                }
                if (WaitFor(() => IsLampOn, LampTimeout, starting.Token))
                    return null;
                //保持型，不清除的話之後可能在沒有人操作時點亮
                try
                {
                    lock (LampLock)
                    {
                        WritePoint(LampRunDescription, "0");
                    }
                }
                catch (Exception e)
                {
                    Log.Logger.Error(e, "取消點燈");
                    return LampMayBeOn + ConveyorKept;
                }
                if (!WaitFor(() => IsLampOff, LampTimeout, CancellationToken.None))//寫入沒有回傳結果，斷線時可能沒有寫到
                    return LampMayBeOn + ConveyorKept;
                return (starting.IsCancellationRequested ? LampOnCancelled : "燈沒有點亮，已取消點燈。請查看 UV 機警報 / Lamp did not light, command cancelled. Check UV alarms") + ConveyorKept;
            }
            finally
            {
                lock (LampLock)
                {
                    LampStarting = null;
                    starting.Dispose();
                }
            }
        }
        /// <summary> 不能點燈的原因，可以點燈時為 null</summary>
        private string LampOnBlocked()
        {
            if (!PLCConnect)
                return PLCNotConnected;
            string state = this[LampStateDescription].Val;
            if (state == "3")
                return "燈正在冷卻，冷卻完成後才能點燈 / Lamp is cooling down, try again later";
            if (state != "0")
                return "點燈狀態不是熄燈或讀不到，不能點燈 / Lamp state is not off or unknown";
            if (ConveyorAlarms.Any(o => this[o].Val == "1"))
                return "UV 機緊急停止或輸送異常，請先排除警報 / UV emergency stop or conveyor alarm, clear it first";
            if (UVControllers.All(o => o.PowerOn != "ON"))
                return "沒有選用任何一支燈，請先選配方 / No lamp is selected, select a recipe first";
            return null;
        }
        /// <summary> 熄燈，輸送不停。會等待 PLC 反應，不可在畫面執行緒呼叫</summary>
        /// <returns> 失敗原因，成功時為 null</returns>
        public string LampOff()
        {
            lock (LampLock)
            {
                LampStarting?.Cancel();//點燈命令若已送出，點燈流程也會自行寫 0
                if (!PLCConnect)
                    return PLCNotConnected;
                WritePoint(LampRunDescription, "0");
                LampStopping++;
            }
            try
            {
                return WaitFor(() => IsLampOff, LampTimeout, CancellationToken.None) ? null : LampMayBeOn;
            }
            finally
            {
                lock (LampLock)
                {
                    LampStopping--;
                }
            }
        }
        /// <summary> 燈自行熄滅時通知操作員。只通知，不自動改寫 M632</summary>
        private void CheckLampWentOut()
        {
            lock (LampLock)
            {
                if (!PLCConnect)
                    return;
                if (IsLampOn)
                {
                    LampSeenOn = true;
                    return;
                }
                if (!LampSeenOn)
                    return;
                LampSeenOn = false;
            }
            Task.Run(async () =>
            {
                await Task.Delay(LampWentOutDelay);
                lock (LampLock)
                {
                    if (!PLCConnect)
                    {
                        LampSeenOn = true;//重新連線後再判斷
                        return;
                    }
                    if (IsLampOn || LampStarting != null || this[LampRunDescription].Val != "1")
                        return;
                }
                LampWentOut?.Invoke();
            });
        }
        private void WritePoint(string description, string value)
        {
            GPServiceClien.GPServiceClient.SetDeviceByDefine(((int)PLCStation).ToString(), new[] { description }, new[] { value });
        }
        /// <summary> 等條件成立。逾時、取消或斷線時回 false</summary>
        private bool WaitFor(Func<bool> condition, TimeSpan timeout, CancellationToken cancel)
        {
            for (DateTime end = DateTime.UtcNow + timeout; DateTime.UtcNow < end && PLCConnect;)
            {
                if (condition())
                    return true;
                if (cancel.WaitHandle.WaitOne(100))
                    return false;
            }
            return PLCConnect && !cancel.IsCancellationRequested && condition();
        }
        #endregion "輸送與點燈"
        /// <summary> 回讀值是否與寫入值相同。PLC 只存整數，寫入值有小數時差距會小於 1</summary>
        private static bool IsWritten(string actual, string expected)
        {
            return actual == expected || (double.TryParse(actual, out double a) && double.TryParse(expected, out double b) && Math.Abs(a - b) < 1);
        }
        /// <summary>
        /// 指定參數寫入方法
        /// </summary>
        /// <param name="point"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public Task SetValue(Tuple<string, string> Setinfo)
        {
            try
            {
                return GPServiceClien.GPServiceClient.SetDeviceAsync(((int)(base.PLCStation)).ToString(), new string[] { Setinfo.Item1 }, new string[] { Setinfo.Item2 });
            }
            catch (Exception e)
            {
                Log.Logger.Error(e, "GUCJPLC.SetValue");
            }
            return CheckPopUp.Show("PLC Link Error", false);
        }
        #endregion "委派區域"  
        #region "RelayCommand"
        #endregion "RelayCommand"
        #region WCFcallback
        /// <summary> 關於資料蒐集的Ack</summary>
        public override Task StationSearchACT(MeasuringPoint Point, string Value)
        {
            return base.Factory.StartNew(() =>
            {
                try
                {
                    if (Point.Description != null && Point.Description != string.Empty)
                    {
                        GPPLCValueInfo Tmp = GPPLCInfoList.First(o => o.Description == Point.Description);
                        Tmp.Val = Value;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error($"{ex.Message} {Point.Point} {Point.Description}");
                }
            });
        }

        #endregion callback部分
    }
}
