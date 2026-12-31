using GP_GCP_GUC;
using GP_SECS_GEM;
using GP_SECS_GEM.E116;
using GPCore;
using GPCore.Alarm;
using GPCore.Helpers;
using GPCore.PLCConnect;
using GPCore.ProcessProgram;
using MongodbConnect;
using QSACTIVEXLib;
using Serilog;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace GP_GCP_GUC
{
    /// <summary> GCFPLC</summary>
    public class GCPPLC : PLCStationBase
    {
        #region "Property Define"

        /// <summary> 確認UV狀態</summary>
        public GCPGUCProcessState _GCFGUCJProcessState;
        /// <summary> 確認UV狀態</summary>
        public GCPGUCProcessState GCFGUCJProcessState
        {
            get { return _GCFGUCJProcessState; }
            private set
            {
                SECSTool.GEM.AxQGWrapper.UpdateSV(14, _GCFGUCJProcessState);
                SECSTool.GEM.AxQGWrapper.UpdateSV(15, value);
                _GCFGUCJProcessState = value;
                NotifyPropertyChanged();
                //_EqpProcessStateChange();
                KccHost.Current?.ProcessState(value);
                //SECSTool.GEM?.GemSVDataUpdateNew(EqpBase.EqpSVViewModel, $"{PLCStation}_State", ((int)value).ToString());
                //SECSTool.GEM?.AxQGWrapper.EventReportSend(Convert.ToInt32(EqpBase.EqpEventViewModel.DataCollection.First(o => o.Name.Equals($"{PLCStation}_State_Changed")).ID));
            }
        }
        /// <summary> 機台狀態的顯示文字代碼，文字在 LanguagesControl。未連線或尚未讀到時視為未知</summary>
        public string StateKey => PLCConnect && Enum.IsDefined(typeof(GCPGUCProcessState), GCFGUCJProcessState) ? $"State_{GCFGUCJProcessState}" : "StateUnknown";
        /// <summary> 機台狀態或連線狀態變動時，更新畫面的機台狀態</summary>
        private void InitialStateKey()
        {
            PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(GCFGUCJProcessState) || e.PropertyName == nameof(PLCConnect))
                    NotifyPropertyChanged(nameof(StateKey));
            };
        }
        private void _EqpProcessStateChange()
        {
            if (GCFGUCJProcessState.Equals(GCPGUCProcessState.ERROR))
            {
                EqpProcessStateChange(EPTState.Blocked, EPTTaskType.NoTask, "", EPTBlockedReason.SafetyThreshold, "");
            }
            else if (GCFGUCJProcessState.Equals(GCPGUCProcessState.IDLE))
            {
                EqpProcessStateChange(EPTState.Idle, EPTTaskType.NoTask, "", EPTBlockedReason.NotBlocked, "");
            }
            else if (GCFGUCJProcessState.Equals(GCPGUCProcessState.READY))
            {
                EqpProcessStateChange(EPTState.Idle, EPTTaskType.NoTask, "", EPTBlockedReason.NotBlocked, "");
            }
            else if (GCFGUCJProcessState.Equals(GCPGUCProcessState.EXECUTING))
            {
                EqpProcessStateChange(EPTState.Busy, EPTTaskType.Process, "", EPTBlockedReason.NotBlocked, "");
            }
            else if (GCFGUCJProcessState.Equals(GCPGUCProcessState.MAINTENANCE))
            {
                EqpProcessStateChange(EPTState.Blocked, EPTTaskType.NoTask, "", EPTBlockedReason.SafetyThreshold, "");
            }
        }
        ///// <summary> 加熱狀態</summary>
        //public GPPLCValueInfo WarmUpState
        //{
        //    get
        //    {
        //        return GPPLCInfoList.Find(o => o.Point.Equals(StatusPoint.D8608.ToString()));
        //    }
        //}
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
        ///// <summary> 確認Machine狀態</summary>
        //public string MachineStatus
        //{
        //    get
        //    {
        //        return GPPLCInfoList.First(o => o.Description.Equals("Auto")).DemoVal;
        //    }
        //}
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
        /// <summary> 加熱器啟動</summary>
        public GPPLCValueInfo HeaterOn
        {
            get
            {
                return GPPLCInfoList.Find(o => o.Description.Equals("HeaterOn"));
            }
        }
        /// <summary> 加熱器關閉</summary>
        public GPPLCValueInfo HeaterOff
        {
            get
            {
                return GPPLCInfoList.Find(o => o.Description.Equals("HeaterOff"));
            }
        }
        /// <summary> 確認PC可控</summary>
        public bool PCLink
        {
            get
            {
                bool result = false;
                try
                {
                    //var Tmp = GPPLCInfoList.Find(o => o.Description.Equals("PCLink"));
                    if (this["PCLink"]?.Val.Equals("0") ?? false)
                        result = true;
                    else
                    {
                        result = false;
                        StartCommand = false;//需要重下
                    }
                }
                catch (Exception e)
                {
                    Log.Logger.Error("PCLink Flag Cannot been found.", e);
                    result = false;
                }
                //result = true;
                return result;
            }
        }
        private bool _StartCommand = false;
        /// <summary> 是否接受啟動命令</summary>
        public bool StartCommand
        {
            get => _StartCommand;
            set
            {
                _StartCommand = value;
                NotifyPropertyChanged();
            }
        }
        #endregion "Property Define"
        #region "Initial"
        /// <summary> GCF</summary>
        public GCPPLC(GPPLCGate gPServiceClient, PLCStation P, int eqpnum) : base(gPServiceClient, P, eqpnum)
        {
            CheckPopUp = Application.Current.FindResource("CheckPopUp") as CheckPopUp;
            PLCConnect = false;
            TempControllers = new List<TempController>();
            InitialPoint();
            InitialStateKey();
            InitAlarmSetting();
            InitControlSetting();
            InitRecipeSetting();
            InitialTemperatureController();
            InitMonitorPoint();
        }
        /// <summary> 各段的監視點位名稱與第 1 段的位址，後面各段連號</summary>
        private static readonly Dictionary<string, int> ZoneMonitorPoints = new Dictionary<string, int>()
        {
            { "Oven_Exhaust", 9250 },
            { "Oven_HeaterCurrent", 9300 },
            { "Oven_BlowerCurrent", 9350 },
            { "Oven_Hepa", 9400 },
            { "Oven_Damper", 9450 },
        };
        /// <summary> 初始化設備監視的點位。只供畫面顯示，不上報 SV</summary>
        private void InitMonitorPoint()
        {
            void add(Device device, string point, string description)
            {
                GPPLCInfoList.Add(new GPPLCValueInfo()
                {
                    Device = device,
                    Point = point,
                    Description = description,
                    Val = "-1",
                });
            }
            foreach (OvenMonitorPoint point in Enum.GetValues(typeof(OvenMonitorPoint)))
            {
                PointInfoAttribute info = typeof(OvenMonitorPoint).GetField(point.ToString()).GetCustomAttribute<PointInfoAttribute>();
                add(info.Device, point.ToString(), info.Description);
            }
            foreach (var zone in ZoneMonitorPoints)
                for (int i = 0; i < TempControllers.Count; i++)
                    add(Device.D, $"D{zone.Value + i}", $"{zone.Key}{i + 1}");
        }
        /// <summary> 初始化生產參數</summary>
        private void InitialPoint()
        {
            foreach (StatusPoint recordPoint in Enum.GetValues(typeof(StatusPoint)))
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
                        LoggedActionPoint = PointInfoAttribute[0].LoggedActionPoint,
                        Operator = PointInfoAttribute[0].Operator,
                        OperandA = PointInfoAttribute[0].OperatorA,
                        OperandB = PointInfoAttribute[0].OperatorB,
                        InOut = PointInfoAttribute[0].InOut
                    };
                    Tmp.ValChanged += o =>
                    {
                        var ii = SECSTool.GEM?.GemSVDataUpdateNew(EqpBase.EqpSVViewModel, o.Description, Convert.ToDouble(o.DemoVal));
                        if (ii != null && !ii.Equals(0))
                        {
                            Log.Logger.Warning($"ControllerBase UpdateSV Error, Name = {o.Description}, Code = {ii}");
                        }

                        if ((Tmp.LoggedActionPoint ?? string.Empty).Equals("TRUE") && PLCConnect.Equals(true))
                        {
                            MachineRecordRecord = true;
                        }
                        if (Tmp.Description.Equals("WarmUpState"))
                        {
                            var i = SECSTool.GEM.GemSVDataUpdateNew(base.EqpBase.EqpSVViewModel, "GCF_WarmUpState", Tmp.DemoVal);
                            switch (Tmp.DemoVal)
                            {
                                case "0":
                                    SECSTool.GEM.AxQGWrapper.EventReportSend(503);//Idel
                                    break;
                                case "1":
                                    SECSTool.GEM.AxQGWrapper.EventReportSend(504);//Warmup
                                    break;
                                case "2":
                                    SECSTool.GEM.AxQGWrapper.EventReportSend(505);//Complete
                                    break;
                                case "3":
                                    SECSTool.GEM.AxQGWrapper.EventReportSend(506);//cool
                                    break;
                            }
                            SECSTool.GEM.AxQGWrapper.EventReportSend(502);

                        }
                        else if (o.Description.Equals("SubstrateThickness") || o.Description.Equals("SubstrateLength") || o.Description.Equals("SubstrateWidth"))
                        {
                            var tmp = SECSTool.GEM?.GemSVDataUpdateNew(EqpBase.EqpSVViewModel, $"{base.PLCStation}_{o.Description}", Convert.ToDouble(o.DemoVal));
                            if (tmp != null && !tmp.Equals(0))
                            {
                                Log.Logger.Warning($"StatusPoint UpdateSV Error, Name = {o.Description}, Code = {tmp}");
                            }
                        }
                        else if (o.Description.Equals("ProcessState"))
                        {
                            GCPGUCProcessState? state = StateOf(o.Val);
                            if (state.HasValue)
                            {
                                GCFGUCJProcessState = state.Value;
                            }
                        }
                    };
                    GPPLCInfoList.Add(Tmp);
                }
            };
        }
        /// <summary> PLC 的機台狀態碼轉為製程狀態；未定義的值為 null，維持原狀態。PLC 沒有保養的狀態碼</summary>
        private static GCPGUCProcessState? StateOf(string status)
        {
            switch (status)
            {
                case "0"://停止
                    return GCPGUCProcessState.INIT;
                case "1"://運轉
                    return GCPGUCProcessState.EXECUTING;
                case "2"://閒置
                    return GCPGUCProcessState.IDLE;
                case "3"://故障
                    return GCPGUCProcessState.ERROR;
                default:
                    return null;
            }
        }
        private void InitAlarmSetting()
        {
            List<string> AlarmArray = new List<string>();
            foreach (AlarmPoint recordPoint in Enum.GetValues(typeof(AlarmPoint)))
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
                    if (Int32.TryParse(Tmp.ID, out Int32 VID))
                    {
                        //Int32.TryParse(Tmp.CD, out Int32 VCD);
                        var A = SECSTool.GEM?.AxQGWrapper.AlarmReportSend(VID, 128);//發生；等級取自 EqpAlarm.csv 的 ALCD 欄
                    }

                    MongodbConnect.DBConnect.InsertData("GCP_GUC", "AlarmRecord", new AlarmRecord(gPPLCValueInfo.Description, true, "Oven"));
                }
                else
                {
                    if (Int32.TryParse(Tmp.ID, out Int32 VID))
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
        }
        //18750 ~18755 ,18760~18765
        private void InitControlSetting()
        {
            foreach (ControlPoint recordPoint in Enum.GetValues(typeof(ControlPoint)))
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
                    Tmp.ValChanged += p =>
                    {
                        if (p.Val.Equals("1"))
                        {
                            switch (p.Description)
                            {
                                case "FrameUp":
                                    FrameUpAction?.Invoke();
                                    break;
                                case "FrameUp2":
                                    FrameUp2Action?.Invoke();
                                    break;
                                case "SubstrateIn":
                                    SubstrateInAction?.Invoke();
                                    break;
                                case "ClampSubstrate":
                                    ClampSubstrateAction?.Invoke();
                                    break;
                                case "FrameIn":
                                    FrameInAction?.Invoke();
                                    break;
                                case "FrameOut":
                                    FrameOutAction?.Invoke();
                                    break;
                                case "FrameOutPlatform":
                                    FrameOutPlatformAction?.Invoke();
                                    break;
                                case "UnClampSubstrate":
                                    UnClampSubstrateAction?.Invoke();
                                    break;
                                case "FrameRecycle":
                                    FrameRecycleAction?.Invoke();
                                    break;
                                case "OvenOneCycle":

                                    break;
                                case "PCBMoveStart":

                                    break;
                                case "PCBMoveStop":

                                    break;
                                case "Heater Start Finish":

                                    break;
                                case "Heater Stop Finish":

                                    break;
                                case "LoadReadID":
                                    LoadReadIDAction?.Invoke();
                                    break;
                                case "UnLoadReadID":
                                    UnLoadReadIDAction?.Invoke();
                                    break;
                            }
                        }
                        else
                        {
                            switch (p.Description)
                            {
                                case "PCLink":
                                    //GPServiceClien.GPServiceClient.SetDevice(((int)PLCStation.GCP).ToString(), new string[1] { "M8700" }, new string[1] { "0" });
                                    NotifyPropertyChanged(nameof(PCLink));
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
            foreach (RecipePoint recipePoint in Enum.GetValues(typeof(RecipePoint)))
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
                    };
                    GPPLCInfoList.Add(Tmp);
                }
            };
        }
        /// <summary> 初始化溫度控制器</summary>
        private void InitialTemperatureController()
        {
            //foreach (TempControllers tempController in Enum.GetValues(typeof(TempControllers)))
            for (TempControllers tempController = GP_GCP_GUC.TempControllers.TempController1; tempController <= GP_GCP_GUC.TempControllers.TempController12; tempController++)
            {
                var Tmp = new GPPLCValueInfo()
                {
                    Device = Device.D,
                    Point = OvenDeviceDictionary.DeviceDictionary[$"{tempController}_{TempControllerStatusValue.SV}"],
                    Description = $"{PLCStation}_{tempController}_{TempControllerStatusValue.SV}",
                    Val = "-1",
                    LoggedActionPoint = "TRUE",
                    Operator = Operator.DivisionC,
                    OperandA = "10"
                };
                Tmp.ValChanged += o =>
                 {
                     if ((Tmp.LoggedActionPoint ?? string.Empty).Equals("TRUE"))
                     {
                         MachineRecordRecord = true;
                     }
                 };
                GPPLCInfoList.Add(Tmp);

                GPPLCInfoList.Add(new GPPLCValueInfo()
                {
                    Device = Device.D,
                    Point = OvenDeviceDictionary.DeviceDictionary[$"{tempController}_{TempControllerStatusValue.PV}"],
                    Description = $"{PLCStation}_{tempController}_{TempControllerStatusValue.PV}",
                    Val = "-1",
                    Operator = Operator.DivisionC,
                    OperandA = "10"
                });
                TempControllers.Add(new TempController(GPServiceClien, PLCStation, $"{PLCStation}_{tempController}", GPPLCInfoList, base.EqpBase));
            }
        }
        #endregion "Initial"
        #region "Action"
        /// <summary> panel in</summary>
        public Action SubstrateInAction;
        /// <summary> 舉框</summary>
        public Action FrameUpAction;
        /// <summary> 進爐內之前</summary>
        public Action FrameUp2Action;
        /// <summary> 保留</summary>
        public Action ClampSubstrateAction;
        /// <summary> FrameIn</summary>
        public Action FrameInAction;
        /// <summary> FrameOut</summary>
        public Action FrameOutAction;
        /// <summary> FrameOutPlatform</summary>
        public Action FrameOutPlatformAction;
        /// <summary> M8054</summary>
        public Action UnClampSubstrateAction;
        /// <summary> M8055</summary>
        public Action FrameRecycleAction;
        /// <summary> M8056</summary>
        public Action OvenOneCycleAction;
        /// <summary> LoadReadID</summary>
        public Action LoadReadIDAction;
        /// <summary> UnLoadReadID</summary>
        public Action UnLoadReadIDAction;

        #endregion "Action"
        #region "委派區域"
        /// <summary> Select PP </summary>
        /// <param name="P"> Process Program</param>
        public Task<bool> PPSelectLamda(PPBase<ProcessProgram> P)
        {
            return Task.Run(() =>
            {
                var PPDefine = new List<string>();
                var Value = new List<string>();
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
                                        PPDefine.Add($"{Item.CCode}"); //Add($"{Item.CCode}.{o.PParamName}");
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
                List<string> L = new List<string>();
                List<string> L2 = new List<string>();
                //刷新使用次數資料

                foreach (short s in P.ProcessProgramName.PadRight(20, ' ').Substring(0, 20).ASCIItoShorts())
                {
                    L.Add(s.ToString());
                }
                for (int i = 1; i < 11; i++)
                {
                    L2.Add("PPName" + i);
                }

                if (PLCConnect.Equals(true))
                {
                    GPServiceClien.GPServiceClient?.SetDeviceByDefine(
                        ((int)PLCStation).ToString(),
                        PPDefine.Select(WritePointOf).ToArray(),
                        Value.ToArray()
                                    );
                    //GPServiceClien.GPServiceClient.SetDeviceByDefine(((int)PLCStation).ToString(), L2.ToArray(), L.ToArray());
                    //比對的是 PLC 目前採用的值，不是剛寫入的位址；PLC 沒有採用時視為失敗
                    Task.Delay(TimeSpan.FromSeconds(5)).Wait();
                    bool check = true;
                    for (int i = 0; i < PPDefine.Count(); i++)
                    {
                        string actual = GPPLCInfoList.First(p => p.Description.Equals(PPDefine[i])).Val;
                        if (!actual.Equals(Value[i]))
                        {
                            Log.Logger.Warning($"烤箱配方 {P.ProcessProgramName} 的 {PPDefine[i]} 寫入 {Value[i]}，PLC 採用的是 {actual}");
                            check = false;
                        }
                    }
                    if (!check)
                    {
                        return false;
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
        /// <summary> 寫入用的點位名稱。讀寫不同位址的點位，寫入的名稱加上 Write_；沒有時讀寫同一點</summary>
        private string WritePointOf(string description)
        {
            string write = $"Write_{description}";
            return this[write] == null ? description : write;
        }
        #endregion "委派區域"
        #region "RelayCommand"

        #endregion "RelayCommand"
        #region WCFcallback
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
                Log.Logger.Error(e, "GCFPLC.SetValue");
            }
            return CheckPopUp.Show("PLC Link Error", false);
        }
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
                    ex.ToString();
                }
            });
        }

        #endregion callback部分
    }
}
