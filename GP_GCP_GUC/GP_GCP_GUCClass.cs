using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using GPCore;
using System.Threading;
using System.Windows.Data;
using System.Windows.Input;
using MongodbConnect;
using System.Windows;
using System.Reflection;
using Serilog;
using Newtonsoft.Json;
using GP_SECS_GEM;
using Serilog.Core;
using GPCore.ProcessProgram;
using GPCore.GPPLCServices;
using GPCore.PLCConnect;
using System.Diagnostics;
using GPCore.Helpers;
using GPCore.AbandonClass;

namespace GP_GCP_GUC
{
    /// <summary> 
    /// GCP連結資料
    /// https://wunmao.pkgs.visualstudio.com/_packaging/WunmaoWork/nuget/v3/index.json
    /// </summary>
    public class GCPGUCClass : INotifyPropertyChanged
    {
        #region "主要Property區域"
        /// <summary> 主視窗名稱</summary>
        public string MainWindowTitle
        {
            get
            {
                var v = Assembly.GetExecutingAssembly().GetName().Version;
                return $"群翊工業  {v.Major}.{v.Minor}.{v.Build}.{v.Revision}";
            }
        }
        /// <summary> 目前時間</summary>
        public string CurrentDateTime
        {
            get
            {
                return DateTime.Now.ToString("yyyy/MM/dd\n    HH:mm:ss");
                //return "2019/10/03\n    00:00:00";
            }
        }
        /// <summary> 系統組態</summary>
        private SubSystem _SystemValue;

        /// <summary> 系統組態</summary>
        public SubSystem SystemValue
        {
            get { return _SystemValue; }
            set
            {
                _SystemValue = value;
                NotifyPropertyChanged();
            }
        }

        /// <summary> OP目前輸入資料</summary>
        private OPInputData _CurrentOPInputData;
        /// <summary> OP目前輸入資料</summary>
        public OPInputData CurrentOPInputData
        {
            get
            {
                return _CurrentOPInputData;
            }
            private set
            {
                _CurrentOPInputData = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 目前日期 </summary>
        private DateTime CurrentDate = DateTime.Now.Date;
        /// <summary> 目前批號生產數量</summary>
        public int CurrentProductedCount = 0;
        /// <summary> OP輸入資料視窗</summary>
        public OPInputViewModel OPInputViewModel
        {
            get;
        }
        /// <summary> 目前進料</summary>
        private Substrate _SubstrateInSubstrate;
        /// <summary> 目前進料</summary>
        public Substrate SubstrateInSubstrate
        {
            private set
            {
                _SubstrateInSubstrate = value;
                NotifyPropertyChanged();
            }
            get
            {
                return _SubstrateInSubstrate;
            }
        }
        /// <summary> 目前進料框架</summary>
        private FrameViewModel _InputFrameViewModel;
        /// <summary> 目前進料框架</summary>
        public FrameViewModel InputFrameViewModel
        {
            private set
            {
                _InputFrameViewModel = value;
                NotifyPropertyChanged();
            }
            get
            {
                return _InputFrameViewModel;
            }
        }
        /// <summary> 目前要進烤箱框架</summary>
        private FrameViewModel _InputOvenFrameViewModel;
        /// <summary> 目前要進烤箱框架</summary>
        public FrameViewModel InputOvenFrameViewModel
        {
            private set
            {
                _InputOvenFrameViewModel = value;
                NotifyPropertyChanged();
            }
            get
            {
                return _InputOvenFrameViewModel;
            }
        }

        /// <summary> 目前在烤箱框架列表</summary>
        public ObservableQueue<FrameViewModel> FrameViewModelInOvenList
        {
            get;
        }
        /// <summary> 目前出料框架</summary>
        private FrameViewModel _OutputFrameViewModel;
        /// <summary> 目前出料框架</summary>
        public FrameViewModel OutputFrameViewModel
        {
            private set
            {
                _OutputFrameViewModel = value;
                NotifyPropertyChanged();
            }
            get
            {
                return _OutputFrameViewModel;
            }
        }
        /// <summary> 目前出料平台框架</summary>
        private FrameViewModel _OutputPlatformFrameViewModel;
        /// <summary> 目前出料平台框架</summary>
        public FrameViewModel OutputPlatformFrameViewModel
        {
            private set
            {
                _OutputPlatformFrameViewModel = value;
                NotifyPropertyChanged();
            }
            get
            {
                return _OutputPlatformFrameViewModel;
            }
        }

        /// <summary> 確認與WCF連線狀態</summary>
        private Timer Checker;

        /// <summary> 確認與WCF連線狀態</summary>
        private bool _WCFConnect = false;

        /// <summary> 確認與WCF連線狀態</summary>
        public bool WCFConnect
        {
            get { return _WCFConnect; }
            set
            {
                _WCFConnect = value;
                //同步文懋程式做法
                if (value == false)
                    foreach (PLCStationBase IndependentPLC in IndependentPLCList)
                        IndependentPLC.PLCConnect = false;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 全版彈跳視窗繫結</summary>
        public CheckPopUp CheckPopUp
        {
            get;
        }
        /// <summary> 登入彈跳視窗繫結</summary>
        public StaffLogIn StaffLogIn
        {
            get;
        }
        /// <summary> S10F1Terminal視窗繫結</summary>
        public TerminalReplyViewModel TerminalReplyViewModel
        {
            get;
        }
        /// <summary> Host訊息視窗繫結</summary>
        public HostMessageViewModel HostMessageViewModel
        {
            get;
        }
        /// <summary> 各PLC獨立資訊</summary>
        public List<PLCStationBase> IndependentPLCList
        {
            get;
            private set;
        }
        /// <summary> 指向指定LoadUnLoad PLC</summary>
        public GCPPLC LoadUnLoadPLC
        {
            get
            {
                return IndependentPLCList.Find(x => x.PLCStation.Equals(PLCStation.GCP)) as GCPPLC;
            }
        }
        /// <summary> 指向指定後UV PLC</summary>
        public GUCJPLC GUCJRPLC
        {
            get
            {
                return IndependentPLCList.Find(x => x.PLCStation.Equals(PLCStation.GUCF)) as GUCJPLC;
            }
        }
        /// <summary> 指向指定夾框爐 PLC</summary>
        public GCPPLC GCFPLC
        {
            get
            {
                return IndependentPLCList.Find(x => x.PLCStation.Equals(PLCStation.GCP)) as GCPPLC;
            }
        }

        /// <summary> 人員管理</summary>
        public StaffManager StaffManager
        {
            private set;
            get;
        }

        /// <summary> PP控制清單的ViewModel</summary>
        public PPManager PPManager
        {
            private set;
            get;
        }
        /// <summary> 生產歷史</summary>
        public ProductHistory ProductHistory
        {
            private set;
            get;
        }
        /// <summary> Alarm歷史</summary>
        public AlarmHistory AlarmHistory
        {
            private set;
            get;
        }

        /// <summary> TemperatureHistory</summary>
        public TemperatureHistory TemperatureHistory
        {
            private set;
            get;
        }
        /// <summary> 當前使用者</summary>
        private StaffInfo _CurrentUser;

        /// <summary> 當前使用者</summary>
        public StaffInfo CurrentUser
        {
            get { return _CurrentUser; }
            set
            {
                _CurrentUser = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> GPSECS服務設定檔案</summary>
        public SECSParameterSet SECSParameterSet
        {
            get;
            private set;
        }
        /// <summary>
        /// SECS可轉發的清單列表
        /// </summary>
        private EqpBase EqpBase;
        /// <summary> GPSECS服務</summary>
        private GUCJSECS _SECS_GEM;
        /// <summary> GPSECS服務</summary>
        public GUCJSECS SECS_GEM
        {
            private set { _SECS_GEM = value; }
            get
            {
                return _SECS_GEM;
            }
        }
        /// <summary> 事件紀錄</summary>
        private readonly EventLogStore EventLog;
        /// <summary> 主頁的今日事件</summary>
        public EventLogViewModel TodayEvents
        {
            get;
        }
        /// <summary> 隧道爐的設備監控</summary>
        public OvenMonitorViewModel OvenMonitor
        {
            get;
        }
        private Logger RemoteCommandLog;
        /// <summary> 資料蒐集用Timer</summary>
        private Timer DataRecordTimer;
        /// <summary> 溫度資料蒐集用Timer</summary>
        private Timer TempDataRecordTimer;

        /// <summary> 目前Lot Queue 資料，用Collection以利刪除</summary>
        public ObservableCollection<Lot> LotQueue
        {
            get;
        }
        /// <summary> 目前材料列表</summary>
        public ObservableQueue<Substrate> SubstrateQueue
        {
            get;
        }
        PPSelectViewModel PPSelectViewModel { get; }
        ADDLOTViewModel ADDLOTViewModel { get; }
        REMOVELOTViewModel REMOVELOTViewModel { get; }

        private Logger OPCommandLog;
        private Logger PLCSighnLog;

        //const string LoadSubstBarcodeDevice = "D7300";
        const string LoadFrameBarcodeDevice = "D8750";
        //const string UnLoadSubstBarcodeDevice = "D7500";
        const string UnLoadFrameBarcodeDevice = "D8760";
        const int BarcodeLength = 6;//10個chrARK_6322_Q0A2E

        /// <summary> 上料Frame Barcode</summary>
        public string LoadFrameBarcode
        {
            get
            {
                short[] Tmp = new short[BarcodeLength];//預計讀出的字串
                //short[] Tmp2 = "Temp".PadRight(20).ASCIItoShorts();//預計寫入的字串轉成short
                string[] strbegin = new string[] { LoadFrameBarcodeDevice };//預計讀出(寫入)的位置
                //寫入位置方法
                //base.GPServiceClien.GPServiceClient.SetDeviceBlockShort(((int)base.PLCStation).ToString(), strbegin, Tmp2);
                //讀出資料方法
                Tmp = GPPLCGate.GPServiceClient.GetDeviceBlockShort(((int)PLCStation.GCP).ToString(), strbegin, Tmp);
                return Tmp.ASCIIfromShorts().Trim();//將讀出的資料轉回ASCII
            }
        }
        /// <summary> 下料Frame Barcode</summary>
        public string UnLoadFrameBarcode
        {
            get
            {
                short[] Tmp = new short[BarcodeLength];//預計讀出的字串
                //short[] Tmp2 = "Temp".PadRight(20).ASCIItoShorts();//預計寫入的字串轉成short
                string[] strbegin = new string[] { UnLoadFrameBarcodeDevice };//預計讀出(寫入)的位置
                //寫入位置方法
                //base.GPServiceClien.GPServiceClient.SetDeviceBlockShort(((int)base.PLCStation).ToString(), strbegin, Tmp2);
                //讀出資料方法
                Tmp = GPPLCGate.GPServiceClient.GetDeviceBlockShort(((int)PLCStation.GCP).ToString(), strbegin, Tmp);
                return Tmp.ASCIIfromShorts().Trim();//將讀出的資料轉回ASCII
                //return base.GPPLCInfoList.Where(o => o.Description.Contains("LoadBarcode")).Select(o => Convert.ToInt16(o.DemoVal)).ToArray().ASCIIfromShorts();
            }
        }
        #endregion "主要Property區域"
        #region "初始化相關區域"
        /// <summary> GCF連結資料</summary>
        public GCPGUCClass()
        {
            EventLog = new EventLogStore(@"C:\GP\Events");
            TodayEvents = new EventLogViewModel(EventLog);
            OPCommandLog = new LoggerConfiguration().WriteTo.File($@"C:\GP\OPCommand\OPCommandLog.txt", rollingInterval: RollingInterval.Day, shared: true, encoding: System.Text.Encoding.UTF8)
                .WriteTo.Sink(new EventLogSink(o => EventLog.Write(EventCategory.Operation, "EventOperation", o, CurrentUser?.Op_Id))).MinimumLevel.Debug().CreateLogger();
            RemoteCommandLog = new LoggerConfiguration().WriteTo.File($@"C:\GP\RemoteCommand\RemoteCommandLog.txt", rollingInterval: RollingInterval.Day, shared: true, encoding: System.Text.Encoding.UTF8)
                .WriteTo.Sink(new EventLogSink(o => EventLog.Write(EventCategory.Host, "EventHostCommand", o))).MinimumLevel.Debug().CreateLogger();
            PLCSighnLog = new LoggerConfiguration().WriteTo.File($@"C:\GP\PLCSighn\PLCSighnLog.txt", rollingInterval: RollingInterval.Day, shared: true, encoding: System.Text.Encoding.UTF8).MinimumLevel.Debug().CreateLogger();
            try
            {
                DBSets.OriginalSets();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }

            //初始為首頁
            HostMessageViewModel = Application.Current.FindResource("HostMessageViewModel") as HostMessageViewModel;
            GPPLCGate = new GPPLCGate();
            GPPLCGate.SearchACT +=  SearchACT;
            GPPLCGate.StatusBack += StatusBack;

            ///建立各PLC基本資料
            InitialIndependentPLC();
            SECSParameterSet = new SECSParameterSet();
            EqpBase = SECSTool.GetEqpbase("Main");
            SECSParameterSet.SECSParameter.FilePath = "C:\\ITRIinit";
            SECSParameterSet.SECSParameter.MDLN = "GP_GUC";//KCC 規定最長 6 字
            var v = Assembly.GetExecutingAssembly().GetName().Version;
            SECSParameterSet.SECSParameter.SOFTREV = $"{v.Major}.{v.Minor}.{v.Build}.{v.Revision}";
            KccDefinitions.Merge("C:\\ITRIinit\\EqpInitData");
            SECS_GEM = new GUCJSECS(SECSParameterSet.SECSParameter);
            SECS_GEM.Kcc.OperatorCall = HostOperatorCall;
            SECS_GEM.Kcc.LotReceived = HostLotReceived;
            SECS_GEM.Kcc.LotCommand = HostLotCommand;
            SECS_GEM.Kcc.Notify = o => HostMessageViewModel.Receive("Host", o, false);
            PPManager.RecipeModified += RecipeModified;
            SECS_GEM.InsertPPEvent += InsertPPCommand;
            SECS_GEM.DeletePPEvent += DeletePPCommand;
            SECS_GEM.SelectPPCommand += rm =>
            {
                try
                {
                    if (GCFPLC.PCLink)
                    {
                        PPManager PM = new PPManager();
                        string ProcessProgramName = rm.RemoteCommandParameter.FirstOrDefault(t => t.CPNAME.ObjectData.ToString().ToUpper().Equals("PPID")).CPVAL.ObjectData.ToString();
                        PPBase<ProcessProgram> P = PM.DataCollection.First(p => p.ProcessProgramName.Equals(ProcessProgramName));
                        if (P != null)
                        {
                            if (PPSelect(P).Equals(HCACKValule.Acknowledge))
                            {
                                RemoteCommandLog.Debug($"SelectPP:{HCACKValule.Acknowledge} {ProcessProgramName}");
                                return new RemoteCommandResponse(HCACKValule.Acknowledge);
                            }
                            else
                            {
                                RemoteCommandLog.Debug($"SelectPP:{HCACKValule.CantPerform}");
                                return new RemoteCommandResponse(HCACKValule.CantPerform);
                            }
                        }
                        else
                        {
                            RemoteCommandLog.Debug($"SelectPP:{HCACKValule.ParameterInvalid} -1");
                            return new RemoteCommandResponse(HCACKValule.ParameterInvalid);
                        }
                    }
                    else
                    {
                        RemoteCommandLog.Debug($"SelectPP:{HCACKValule.CantPerform} -1");
                        return new RemoteCommandResponse(HCACKValule.CantPerform);
                    }
                }
                catch (Exception)
                {
                    RemoteCommandLog.Debug($"SelectPP:{HCACKValule.ParameterInvalid}");
                    return new RemoteCommandResponse(HCACKValule.ParameterInvalid);
                }
            };
            SECS_GEM.StartCommand += rm =>
            {
                var HCAck = HCACKValule.CantPerform;
                try
                {
                    HCAck = Start();
                }
                catch (Exception e)//沒有回覆會讓 Host 逾時
                {
                    Log.Logger.Error(e, "SECS StartCommand");
                }
                RemoteCommandLog.Debug($"START:{HCAck}");
                return new RemoteCommandResponse(HCAck);
            };
            SECS_GEM.StopCommand += rm =>
            {
                var HCAck = HCACKValule.CantPerform;
                try
                {
                    //PLC未連線時無法停止進板，不可回覆成功
                    if (LoadUnLoadPLC?.PLCConnect ?? false)
                        HCAck = Stop();
                }
                catch (Exception e)
                {
                    Log.Logger.Error(e, "SECS StopCommand");
                }
                RemoteCommandLog.Debug($"STOP:{HCAck}");
                return new RemoteCommandResponse(HCAck);
            };
            SECS_GEM.WarmUpCommand += rm =>
            {
                //var Tmp = IndependentPLCList.Find(o => o.PLCStation.Equals(PLCStation.GUCJ)) as GUCJPLC;
                //var HCAck = Tmp.Light_On().Result;
                var HCAck = HCACKValule.Acknowledge;
                RemoteCommandLog.Debug($"WarmUpCommand:{HCAck}");
                return new RemoteCommandResponse(HCAck);
            };
            SECS_GEM.LightONCommand += rm => HostLamp("LIGHT_ON", Light_On);
            SECS_GEM.LightOFFCommand += rm => HostLamp("LIGHT_OFF", () => Light_Off(o => ReportHostLamp("LIGHT_OFF", HCACKValule.Acknowledge, o)));
            SECS_GEM.ADDLOTCommand += rm =>
            {
                string lotid = string.Empty;
                int quality = 0;
                //var Tmp = IndependentPLCList.Find(o => o.PLCStation.Equals(PLCStation.GUCJ)) as GUCJPLC;
                try
                {
                    lotid = rm.RemoteCommandParameter.FirstOrDefault(t => t.CPNAME.ObjectData.ToString().ToUpper().Equals("LOTID")).CPVAL.ObjectData.ToString();
                    int[] COUNT = rm.RemoteCommandParameter.FirstOrDefault(t => t.CPNAME.ObjectData.ToString().ToUpper().Equals("COUNT")).CPVAL.ObjectData as int[];
                    quality = COUNT[0];
                }
                catch (Exception e)
                {
                    e.ToString();
                    return new RemoteCommandResponse(HCACKValule.ParameterInvalid);
                }
                var HCAck = ADDLOT(lotid, quality);
                RemoteCommandLog.Debug($"ADDLOT:{HCAck} {lotid} {quality}");
                return new RemoteCommandResponse(HCAck);
            };
            SECS_GEM.REMOVELOTCommand += rm =>
            {
                string lotid = string.Empty;
                //var Tmp = IndependentPLCList.Find(o => o.PLCStation.Equals(PLCStation.GUCJ)) as GUCJPLC;
                try
                {
                    lotid = rm.RemoteCommandParameter.FirstOrDefault(t => t.CPNAME.ObjectData.ToString().ToUpper().Equals("LOTID")).CPVAL.ObjectData.ToString();
                }
                catch (Exception)
                {
                    return new RemoteCommandResponse(HCACKValule.ParameterInvalid);
                }
                var HCAck = HCACKValule.CantPerform;
                try
                {
                    HCAck = REMOVELOT(lotid);
                }
                catch (Exception e)//無法停止進板時批號仍保留在佇列
                {
                    Log.Logger.Error(e, "SECS REMOVELOTCommand");
                }
                RemoteCommandLog.Debug($"REMOVELOT:{HCAck} {lotid}");
                return new RemoteCommandResponse(HCAck);
            };
            SECS_GEM.TerminalMessageEvent += TerminalRecive;
            SECSTool.GEM = SECS_GEM;
            //初始化PLC Alarm清單
            //建立提示共用物件
            CheckPopUp = Application.Current.FindResource("CheckPopUp") as CheckPopUp;
            StaffLogIn = Application.Current.FindResource("StaffLogIn") as StaffLogIn;
            OPInputViewModel = Application.Current.FindResource("OPInputViewModel") as OPInputViewModel;
            CheckPopUp = Application.Current.FindResource("CheckPopUp") as CheckPopUp;
            PPSelectViewModel = Application.Current.FindResource("PPSelectViewModel") as PPSelectViewModel;
            ADDLOTViewModel = Application.Current.FindResource("ADDLOTViewModel") as ADDLOTViewModel;
            REMOVELOTViewModel = Application.Current.FindResource("REMOVELOTViewModel") as REMOVELOTViewModel;
            TerminalReplyViewModel = Application.Current.FindResource("TerminalReplyViewModel") as TerminalReplyViewModel;
            FrameViewModelInOvenList = new ObservableQueue<FrameViewModel>();
            BindingOperations.EnableCollectionSynchronization(FrameViewModelInOvenList, new Object());
            SubstrateQueue = new ObservableQueue<Substrate>();
            BindingOperations.EnableCollectionSynchronization(SubstrateQueue, new Object());
            SubstrateQueue.CollectionChanged += (e, s) =>
            {
                SECSTool.GEM?.GemSVDataUpdateNew(EqpBase.EqpSVViewModel, "PanelList", SubstrateQueue.Count);
                var i = 0;
                foreach (var Panelid in SubstrateQueue)
                {
                    var tmp = SECSTool.GEM?.GemSVDataUpdateNew(EqpBase.EqpSVViewModel, $"PanelID{i++}", Panelid.Barcode);
                    if (tmp != null && !tmp.Equals(0))
                    {
                        Log.Logger.Warning($"ControllerBase UpdateSV Error, Name = {"LotID"}{i}, Code = {tmp}");
                    }
                }
            };
            LotQueue = new ObservableCollection<Lot>();
            BindingOperations.EnableCollectionSynchronization(LotQueue, LotLock);
            LotQueue.CollectionChanged += (e, s) =>
            {
                var a = SECSTool.GEM?.GemSVDataUpdateNew(EqpBase.EqpSVViewModel, "LotIDList", LotQueue.Count);
                var i = 0;
                foreach (var lotid in LotQueue)
                {
                    var tmp = SECSTool.GEM?.GemSVDataUpdateNew(EqpBase.EqpSVViewModel, $"LotID{i++}", lotid.LotID);
                    if (tmp != null && !tmp.Equals(0))
                    {
                        Log.Logger.Warning($"ControllerBase UpdateSV Error, Name = {"LotID"}{i}, Code = {tmp}");
                    }
                }
            };
            var Max = DBConnect.FindData<ProductRecord>("GCP_GUC", "ProductData", o => o.LotId.StartsWith(DateTime.Now.ToString("yyyyMMdd"))).Max(o => o.SubstrateId);
            if (Max == null || Max.Equals(string.Empty))
            {
                CurrentProductedCount = 0;
            }
            else
            {
                if (int.TryParse(Max.Substring(8), out int max))
                    CurrentProductedCount = max;
                else
                    CurrentProductedCount = 0;
            }

            StaffManager = new StaffManager();
            PPManager = new PPManager();
            AlarmHistory = new AlarmHistory();
            ProductHistory = new ProductHistory();
            TemperatureHistory = new TemperatureHistory();
            CurrentUser = new StaffInfo() { Op_Id = "Passenger", Priority = SysPriority.Passenger };
            InitialOverview();
            OvenMonitor = new OvenMonitorViewModel(GCFPLC, @"C:\GP\OvenCapacity.txt", () => CurrentUser, EventLog);
            WatchSecs();
            //建立動作
            InitialCommand();
            //建立資料蒐集的容器
            SystemValue = SubSystem.Main;
            InitialServiceClient();
            InitialDataRecordTimer();
        }
        #region "主頁總覽"
        /// <summary> GEM 通訊中</summary>
        public bool SecsCommunicating { get; private set; }
        /// <summary> 兩台設備發生中的警報總數。沒有警報但有 PLC 未連線時，無法確定是 0</summary>
        public string ActiveAlarmText
        {
            get
            {
                int count = IndependentPLCList.Sum(o => o.ActiveAlarmCount);
                return count > 0 || IndependentPLCList.All(o => o.PLCConnect) ? count.ToString() : "—";
            }
        }
        /// <summary> 有警報發生中</summary>
        public bool HasActiveAlarm => IndependentPLCList.Any(o => o.HasActiveAlarm);
        /// <summary> 生產中的批號，沒有時為 null。進板中的優先，其次是已全部進板、等待出板的</summary>
        public Lot CurrentLot { get; private set; }
        /// <summary> 主頁顯示的配方：已寫入兩台 PLC、寫入中或沒有寫完的配方名稱，都沒有時為 null</summary>
        public string RecipeName => SelectingRecipe ?? UnfinishedRecipe ?? LoadedRecipe;
        /// <summary> 配方狀態的顯示文字代碼，文字在 LanguagesControl</summary>
        public string RecipeStateKey => SelectingRecipe != null ? "RecipeWriting" : UnfinishedRecipe != null ? "RecipeUnfinished" : LoadedRecipe != null ? "RecipeLoaded" : "RecipeNone";
        private void NotifyRecipe()
        {
            NotifyPropertyChanged(nameof(RecipeName));
            NotifyPropertyChanged(nameof(RecipeStateKey));
        }
        /// <summary> 更新主頁總覽，並把狀態變化列入事件紀錄。只讀取狀態，不影響生產流程</summary>
        private void InitialOverview()
        {
            EventLog.Write(EventCategory.System, "EventAppStart");
            Application.Current.Exit += (s, e) => EventLog.Flush();
            bool wcf = WCFConnect;
            PropertyChanged += (s, e) =>
            {
                if (e.PropertyName != nameof(WCFConnect) || wcf == WCFConnect)
                    return;
                wcf = WCFConnect;
                EventLog.Write(EventCategory.Connection, wcf ? "EventGateOn" : "EventGateOff");
            };
            foreach (PLCStationBase plc in IndependentPLCList)
            {
                string source = plc.PLCStation.ToString();
                bool connected = plc.PLCConnect;
                plc.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(PLCStationBase.ActiveAlarmText))
                    {
                        NotifyPropertyChanged(nameof(ActiveAlarmText));
                        NotifyPropertyChanged(nameof(HasActiveAlarm));
                    }
                    else if (e.PropertyName == nameof(PLCStationBase.PLCConnect) && connected != plc.PLCConnect)
                    {
                        connected = plc.PLCConnect;
                        EventLog.Write(EventCategory.Connection, connected ? "EventPLCOn" : "EventPLCOff", null, source);
                    }
                };
                plc.AlarmChanged += (id, active) => EventLog.Write(EventCategory.Alarm, active ? "EventAlarmOn" : "EventAlarmOff", id, source);
            }
            WatchState(GCFPLC, nameof(GCPPLC.StateKey), () => GCFPLC.StateKey, "EventMachineState");
            WatchState(GUCJRPLC, nameof(GUCJPLC.LampStateKey), () => GUCJRPLC.LampStateKey, "EventLampState");
            LotQueue.CollectionChanged += (s, e) =>
            {
                foreach (Lot lot in e.OldItems?.OfType<Lot>() ?? Enumerable.Empty<Lot>())
                {
                    lot.PropertyChanged -= LotChanged;
                    EventLog.Write(EventCategory.Production, "EventLotRemove", lot.LotID);
                }
                foreach (Lot lot in e.NewItems?.OfType<Lot>() ?? Enumerable.Empty<Lot>())
                {
                    lot.PropertyChanged += LotChanged;
                    EventLog.Write(EventCategory.Production, "EventLotAdd", $"{lot.LotID} × {lot.Amount}");
                }
                UpdateCurrentLot();
            };
            HostMessageViewModel.Pending.CollectionChanged += (s, e) =>
            {
                foreach (HostMessage message in e.NewItems?.OfType<HostMessage>() ?? Enumerable.Empty<HostMessage>())
                {
                    bool host = new[] { "Host", "OPCALL", "Terminal" }.Any(message.Source.StartsWith);
                    EventLog.Write(host ? EventCategory.Host : EventCategory.System, "EventMessage", message.Text, message.Source);
                }
            };
        }
        /// <summary> 監看 SECS 通訊狀態</summary>
        private void WatchSecs()
        {
            SECSCommunicationControlViewModel secs = SECS_GEM.SECSCommunicationControlViewModel;
            void update()
            {
                bool now = secs.CommunicatioinState == (int)QGACTIVEXLib.COMM_STATE.COMMUNICATING;
                if (now == SecsCommunicating)
                    return;
                SecsCommunicating = now;
                NotifyPropertyChanged(nameof(SecsCommunicating));
                EventLog.Write(EventCategory.Connection, now ? "EventSecsOn" : "EventSecsOff");
            }
            secs.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(secs.CommunicatioinState))
                    update();
            };
            update();
        }
        /// <summary> 狀態改變時列入事件紀錄。未知（未連線）不記錄，重新連線後相同的狀態也不重複記錄</summary>
        private void WatchState(PLCStationBase plc, string property, Func<string> stateKey, string eventKey)
        {
            string last = null;
            plc.PropertyChanged += (s, e) =>
            {
                string now;
                if (e.PropertyName != property || (now = stateKey()).EndsWith("Unknown") || now == last)
                    return;
                last = now;
                EventLog.Write(EventCategory.Unit, eventKey, now, plc.PLCStation.ToString());
            };
        }
        private void LotChanged(object sender, PropertyChangedEventArgs e)
        {
            var lot = (Lot)sender;
            string key = null;
            if (e.PropertyName == nameof(Lot.LotState))
                key = lot.LotState == LotState.IN_ACCESS ? "EventLotStart" : lot.LotState == LotState.COMPLETE ? "EventLotComplete" : null;
            else if (e.PropertyName == nameof(Lot.IsPaused))
                key = lot.IsPaused ? "EventLotPause" : "EventLotResume";
            if (key != null)
                EventLog.Write(EventCategory.Production, key, lot.LotID);
            UpdateCurrentLot();
        }
        private void UpdateCurrentLot()
        {
            lock (LotLock)
            {
                Lot lot = FeedingLot ?? LotQueue.FirstOrDefault(o => o.LotState.Equals(LotState.IN_ACCESS));
                if (lot == CurrentLot)
                    return;
                CurrentLot = lot;
            }
            NotifyPropertyChanged(nameof(CurrentLot));
        }
        #endregion "主頁總覽"
        /// <summary> 初始化資料蒐集用Timer</summary>
        private void InitialDataRecordTimer()
        {
            DataRecordTimer = new Timer(async o =>
            {
                foreach (PLCStationBase i in IndependentPLCList)
                {
                    if (i.MachineRecordRecord.Equals(true))
                    {
                        await Task.Delay(3000);
                        i.MachineRecordRecord = false;
                        if (i.PLCConnect.Equals(true))
                        {
                            i.CurrentMachineRecord = DataRecords.MachineDataRecord(i, i.CurrentMachineRecord);
                        }
                    }
                }
                DataRecordTimer.Change(1000, Timeout.Infinite);
            }, null, 0, Timeout.Infinite);
            TempDataRecordTimer = new Timer(o =>
            {
                foreach (PLCStationBase i in IndependentPLCList)
                {
                    if (i.PLCConnect.Equals(true))
                        DataRecords.RecordTemperature(i);
                    //MachineTemperatureChartViewArray.First(s => s.PLCStation.Equals(i.PLCStation)).UpdateGraph(DataRecords.RecordTemperature(i));
                }
                TempDataRecordTimer.Change(30000, Timeout.Infinite);
            }, null, 0, Timeout.Infinite);
        }
        /// <summary> 初始化PLC資料</summary>
        private void InitialIndependentPLC()
        {
            IndependentPLCList = new List<PLCStationBase>();
            foreach (PLCStation pLCStation in Enum.GetValues(typeof(PLCStation)))
            {
                FieldInfo fi = pLCStation.GetType().GetField(pLCStation.ToString());
                PLCTypeAttribute[] PLCTypeAttribute = (PLCTypeAttribute[])fi.GetCustomAttributes(typeof(PLCTypeAttribute), false);
                if (PLCTypeAttribute != null && PLCTypeAttribute.Length > 0)
                {
                    if (PLCTypeAttribute[0].PLCType == PLCTypeEnum.GUCPLC)
                    {
                        if (pLCStation.Equals(PLCStation.GUCF))
                        {
                            var Ap = typeof(GUCFAlarmPoint);
                            GUCJPLC Tmp = new GUCJPLC(GPPLCGate, pLCStation, (int)pLCStation, 4, null, Ap);
                            Tmp.LampWentOut += () => HostMessageViewModel.Receive("UV", "UV 燈已熄滅，但點燈命令仍為 1，警報排除後可能自動點亮。不使用時請按 UV OFF / UV lamp went out but its command is still on and it may light again. Press UV OFF if not needed", true);
                            IndependentPLCList.Add(Tmp);
                        }
                        //else if (pLCStation.Equals(PLCStation.GUCJR))
                        //{
                        //    var Ap = typeof(GUCJRAlarmPoint);
                        //    GUCJPLC Tmp = new GUCJPLC(GPPLCGate, pLCStation, (int)pLCStation, 6, null, Ap);
                        //    IndependentPLCList.Add(Tmp);
                        //}

                    }
                    else if (PLCTypeAttribute[0].PLCType == PLCTypeEnum.GCPPLC)
                    {
                        GCPPLC Tmp = new GCPPLC(GPPLCGate, pLCStation, (int)pLCStation);
                        Tmp.FrameUpAction += () =>
                        {
                            if (InputFrameViewModel != null)
                            {
                                Log.Warning($"InputFrameViewModel is not empty");
                            }
                            InputFrameViewModel = new FrameViewModel(PLCStation.GCP);
                        };
                        Tmp.LoadReadIDAction += () =>
                        {
                            if (InputFrameViewModel == null)
                            {
                                InputFrameViewModel = new FrameViewModel(PLCStation.GCP);
                                Log.Warning($"InputFrameViewModel is empty - LoadReadIDAction");
                            }
                            var A = LoadFrameBarcode;
                            PLCSighnLog.Debug($"LoadReadIDAction, LoadFrameBarcode = {A}");
                            InputFrameViewModel.FrameID = A;
                        };
                        Tmp.FrameUp2Action += () =>
                        {
                            if (InputOvenFrameViewModel != null)
                            {
                                Log.Warning($"InputOvenFrameViewModel is not empty");
                            }
                            if (InputFrameViewModel != null)
                            {
                                InputOvenFrameViewModel = InputFrameViewModel;
                            }
                            else
                            {
                                Log.Warning($"InputFrameViewModel is empty");
                                InputOvenFrameViewModel = new FrameViewModel(PLCStation.GCP);
                            }
                            InputFrameViewModel = null;
                        };
                        Tmp.SubstrateInAction += () =>
                        {
                            // SubstrateInSubstrate = new Substrate()
                            //{
                            //    PartId = CurrentDate.ToString("yyyyMMdd"),
                            //    LotId = CurrentDate.ToString("yyyyMMdd"),
                            //    Barcode = /*CurrentDate.ToString("yyyyMMdd") + "_" + */string.Empty + ++CurrentProductedCount
                            //};
                            //PanelIn(SubstrateInSubstrate);
                            //Log.Debug($"SubstrateIn - SubstrateId = {SubstrateInSubstrate.Barcode}");
                        };
                        Tmp.ClampSubstrateAction += () =>
                        {
                            /* ↓↓↓這個版本多的↓↓↓*/
                            Substrate P = new Substrate()
                            {
                                PartId = CurrentDate.ToString("yyyyMMdd"),
                                LotId = CurrentDate.ToString("yyyyMMdd"),
                                Barcode = /*CurrentDate.ToString("yyyyMMdd") + "_" + */string.Empty + ++CurrentProductedCount
                            };
                            PanelIn(P);
                            Log.Debug($"ClampSubstrate - SubstrateId = {P.Barcode}");
                            if (InputFrameViewModel == null)
                            {
                                Log.Warning($"InputFrameViewModel is empty");
                                InputFrameViewModel = new FrameViewModel(PLCStation.GCP);
                            }
                            if (InputFrameViewModel.ProductRecord != null)
                            {
                                Log.Warning($"InputFrameViewModel.ProductRecord is not empty");
                            }
                            InputFrameViewModel?.PutProductRecord(P);
                        };
                        Tmp.FrameInAction += () =>
                        {
                            InputOvenFrameViewModel?.ProductRecord?.StartProduct();
                            if (InputOvenFrameViewModel != null)
                            {
                                FrameViewModelInOvenList.Enqueue(InputOvenFrameViewModel);
                            }
                            else
                            {
                                Log.Warning($"InputOvenFrameViewModel is empty");
                                FrameViewModelInOvenList.Enqueue(new FrameViewModel(PLCStation.GCP));
                            }
                            InputOvenFrameViewModel = null;
                        };
                        Tmp.FrameOutAction += () =>
                        {
                            //OutputFrameViewModel = FrameViewModelInOvenList.Dequeue();
                            //OutputFrameViewModel?.ProductRecord?.EndProduct();
                        };
                        Tmp.FrameOutPlatformAction += () =>
                        {
                            //OutputPlatformFrameViewModel = OutputFrameViewModel;
                            //OutputFrameViewModel = null;
                        };
                        Tmp.UnLoadReadIDAction += () =>
                        {
                            //新增片段
                            string UnLoadFrameBarcodeTmp = UnLoadFrameBarcode;
                            StringBuilder S = new StringBuilder();
                            S.Append($"- M8650 - UnLoadReadID - UnLoadFrameBarcode = {UnLoadFrameBarcodeTmp}");
                            S.Append(Environment.NewLine);
                            if (FrameViewModelInOvenList.Where(f => f.FrameID.Equals(UnLoadFrameBarcodeTmp)).Count() > 0)
                            {
                                while (FrameViewModelInOvenList.Count > 0 && !UnLoadFrameBarcodeTmp.Equals(FrameViewModelInOvenList.Peek().FrameID))
                                {
                                    OutputPlatformFrameViewModel = FrameViewModelInOvenList.Dequeue();
                                    PanelOut(OutputPlatformFrameViewModel?.ProductRecord);
                                    S.Append($" Skip UnLoadReadID = {OutputPlatformFrameViewModel.FrameID}");
                                    S.Append(Environment.NewLine);
                                    OutputPlatformFrameViewModel = null;
                                }
                                if (FrameViewModelInOvenList.Count > 0)
                                {
                                    var A = FrameViewModelInOvenList.Peek();
                                    if (UnLoadFrameBarcodeTmp.Equals(FrameViewModelInOvenList.Peek().FrameID))
                                    {

                                        OutputPlatformFrameViewModel = FrameViewModelInOvenList.Dequeue();
                                        S.Append($" UnLoadReadID = {OutputPlatformFrameViewModel.FrameID} -1");
                                        PanelOut(OutputPlatformFrameViewModel?.ProductRecord);
                                        S.Append($" UnLoadReadID = {OutputPlatformFrameViewModel.FrameID} -2");
                                    }
                                }
                            }
                            OutputPlatformFrameViewModel = null;
                            PLCSighnLog.Debug(S.ToString());
                        };
                        Tmp.UnClampSubstrateAction += () =>
                        {
                            //var ProductTmp = OutputPlatformFrameViewModel?.GetProductRecord();
                            //DataRecords.ProductDataRecord(Tmp.PLCStation, ProductTmp);
                            //PanelOut(ProductTmp);
                        };
                        Tmp.FrameRecycleAction += () =>
                        {
                            OutputPlatformFrameViewModel = null;
                        };
                        IndependentPLCList.Add(Tmp);
                    }
                }
            };
        }

        /// <summary> 設定Command</summary>
        private void InitialCommand()
        {
            ButtonSubSystem = new RelayCommand(ButtonSubSystemConnect, param => true);
            ClosingCommand = new RelayCommand(ClosingConnect, param => true);
            Application.Current.SessionEnding += (s, e) => CloseConfirmed = true;//Windows 關機或登出時不詢問，否則會擋住關機
            ButtonStaffLogIn = new RelayCommand(ButtonStaffLogInConnect, parm => true);
            ButtonStaffLogOut = new RelayCommand(ButtonStaffLogOutConnect, parm => true);
            ButtonOPInput = new RelayCommand(ButtonOPInputConnect);
            ButtonClearOPInput = new RelayCommand(ButtonClearOPInputConnect);
            ButtonSelectPP = OperatorCommand("選擇配方 / Select recipe", () =>
            {
                var Tmp = PPSelectViewModel.Show().Result;
                if (Tmp.Item1.Equals(true))
                {
                    //選擇畫面開著時配方可能已被更新，以資料庫目前的內容為準
                    var recipe = Tmp.Item2 == null ? null : new PPManager().DataCollection.FirstOrDefault(p => p.ProcessProgramName.Equals(Tmp.Item2.ProcessProgramName));
                    if (recipe != null && !PPSelect(recipe).Equals(HCACKValule.Acknowledge))
                    {
                        HostMessageViewModel.Receive("Recipe", $"配方 {recipe.ProcessProgramName} 沒有選成。請確認兩台 PLC 已連線、沒有批號在生產中 / Recipe {recipe.ProcessProgramName} not selected. Check both PLCs and that no lot is in process", false);
                    }
                }
            });
            //ButtonConveyorStart = new GPPLCButton(GPPLCInfoList.First(o => o.Point.Equals(ControlPoint.M610.ToString())));
            //ButtonConveyorStart.PLCValueSet += SetValue;
            //ButtonConveyorStop = new GPPLCButton(GPPLCInfoList.First(o => o.Point.Equals(ControlPoint.M611.ToString())));
            //ButtonConveyorStop.PLCValueSet += SetValue;
            //ButtonUVON = new GPPLCButton(GPPLCInfoList.First(o => o.Point.Equals(ControlPoint.M612.ToString())));
            //ButtonUVON.PLCValueSet += SetValue;
            //ButtonUVOFF = new GPPLCButton(GPPLCInfoList.First(o => o.Point.Equals(ControlPoint.M613.ToString())));
            //ButtonUVOFF.PLCValueSet += SetValue;
            ButtonStart = OperatorCommand("開始 / Start", () =>
            {
                Start();
                OPCommandLog.Debug($"START");
            });
            ButtonStop = OperatorCommand("停止 / Stop", () =>
            {
                Stop();
                OPCommandLog.Debug($"STOP");
            });
            ButtonLIGHT_ON = OperatorCommand("點燈 / UV ON", () => ReportLamp("UV ON", Light_On()));
            ButtonLIGHT_OFF = OperatorCommand("熄燈 / UV OFF", () => ReportLamp("UV OFF", Light_Off(o => ReportLamp("UV OFF", o))));
            ButtonADDLOT = OperatorCommand("新增批號 / Add lot", () =>
            {
                var Tmp = ADDLOTViewModel.Show().Result;
                if (Tmp.Item1.Equals(true))
                {
                    if (Tmp.Item2.Amount > 0 && Tmp.Item2.lotid != string.Empty)
                    {
                        ADDLOT(Tmp.Item2.lotid, Tmp.Item2.Amount);
                        OPCommandLog.Debug($"ADDLOT{Tmp.Item2.lotid}{Tmp.Item2.Amount}");
                    }
                }
            });
            ButtonREMOVELOT = OperatorCommand("移除批號 / Remove lot", () =>
            {
                var Tmp = REMOVELOTViewModel.Show().Result;
                if (Tmp.Item1.Equals(true))
                {
                    if (Tmp.Item2 != string.Empty)
                    {
                        REMOVELOT(Tmp.Item2);
                        OPCommandLog.Debug($"REMOVELOT{Tmp.Item2}");
                    }
                }
            });
            ButtonTerminalReply = new RelayCommand(ButtonTerminalReplyConnect, parm => true);
        }
        /// <summary> 在背景執行操作員的命令。例外不可傳回畫面執行緒，否則程式會終止</summary>
        private RelayCommand OperatorCommand(string name, Action action)
        {
            return new RelayCommand(async o =>
            {
                await Task.Factory.StartNew(() =>
                {
                    try
                    {
                        action();
                    }
                    catch (Exception e)
                    {
                        Log.Logger.Error(e, name);
                        HostMessageViewModel.Receive("PLC", $"{name}：執行失敗，請確認 PLC 連線 / failed, check PLC connection", true);
                    }
                }, TaskCreationOptions.LongRunning);
            }, parm => true);
        }
        #region "PP"
        /// <summary>
        /// 收到S7F23 Formatted Proess Program Send
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="InsertPPCommand"></param>
        public bool InsertPPCommand(object sender, InsertPPCommandArgs InsertPPCommand)
        {
            return PPManager.InsertData(InsertPPCommand.ProcessProgram);
        }
        /// <summary>
        /// 收到S7F17 Delete Proess Program Send
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="DeletePPCommand"></param>
        public void DeletePPCommand(object sender, DeletePPCommandArgs DeletePPCommand)
        {
            PPManager.DeletePP(DeletePPCommand.ProcessProgram);

        }
        #endregion "PP"
        /// <summary> 選擇配方，寫入兩台 PLC </summary>
        public HCACKValule PPSelect(PPBase<ProcessProgram> P)
        {
            lock (LotLock)
            {
                if (SelectingRecipe != null || !PLCReady)
                    return HCACKValule.CantPerform;
                //生產中（含暫停）連同名配方也不可重寫，內容可能已改，會使同一批的製程參數不同
                if (LotQueue.Any(o => o.LotState.Equals(LotState.IN_ACCESS)))
                    return HCACKValule.CantPerform;
                //佇列中有批號時不可換配方，除非下一批是 Host 指定使用這個配方，或是重試上次沒有寫完的配方
                bool allowed = CurrentRecipe == P.ProcessProgramName || UnfinishedRecipe == P.ProcessProgramName || LotQueue.FirstOrDefault()?.HostData?.Recipe == P.ProcessProgramName;
                if (LotQueue.Count != 0 && !allowed)
                    return HCACKValule.CantPerform;
                SelectingRecipe = P.ProcessProgramName;
                UnfinishedRecipe = P.ProcessProgramName;
                SelectingRecipeModified = false;
                LoadedRecipe = null;//寫入途中或失敗時，兩台 PLC 的內容可能不一致
            }
            NotifyRecipe();
            //寫入要十幾秒，不可佔住鎖，否則 Host 命令會逾時
            try
            {
                if (GCFPLC.PPSelectLamda(P).Result.Equals(true)
                               && GUCJRPLC.PPSelectLamda(P).Result.Equals(true))
                {
                    GPPLCGate.GPServiceClient.SetDevice(((int)PLCStation.GCP).ToString(), new string[1] { "M8701" }, new string[1] { "1" });
                    Task.Delay(TimeSpan.FromSeconds(2)).Wait();
                    GPPLCGate.GPServiceClient.SetDevice(((int)PLCStation.GCP).ToString(), new string[1] {
                                "M8701" }, new string[1] { "0" });
                    SECS_GEM.AxQGWrapper.UpdateSV(42, P.ProcessProgramName);//兩台都寫入後才更新配方名稱
                    lock (LotLock)
                    {
                        UnfinishedRecipe = null;
                        if (!SelectingRecipeModified)
                            LoadedRecipe = P.ProcessProgramName;
                    }
                    SECS_GEM.Kcc.RecipeSelected(P.ProcessProgramName);
                    return HCACKValule.Acknowledge;
                }
            }
            catch (Exception e)
            {
                Log.Logger.Error(e, $"配方 {P.ProcessProgramName} 寫入失敗");
            }
            finally
            {
                lock (LotLock)
                {
                    SelectingRecipe = null;
                }
                NotifyRecipe();
            }
            return HCACKValule.CantPerform;
        }
        /// <summary> 已完整寫入兩台 PLC 的配方；寫入失敗，或之後配方內容被修改時為 null，要重新選擇</summary>
        private string LoadedRecipe;
        /// <summary> 寫入中或寫入失敗的配方。不為 null 時兩台 PLC 的參數可能不一致，不可進板，要重新選擇配方</summary>
        private string UnfinishedRecipe;
        /// <summary> 正在寫入 PLC 的配方</summary>
        private string SelectingRecipe;
        /// <summary> 寫入 PLC 期間配方內容又被修改</summary>
        private bool SelectingRecipeModified;
        /// <summary> 配方內容被 Host 或操作員修改，PLC 內的已不是最新內容</summary>
        private void RecipeModified(string name)
        {
            lock (LotLock)
            {
                if (LoadedRecipe == name)
                    LoadedRecipe = null;
                if (SelectingRecipe == name)
                    SelectingRecipeModified = true;
            }
            NotifyRecipe();
        }
        /// <summary> 最近選擇的配方名稱（SV 42）。只能用來判斷名稱，不代表兩台 PLC 都已寫入，見 LoadedRecipe</summary>
        private string CurrentRecipe
        {
            get
            {
                SECS_GEM.AxQGWrapper.GetSV(42, out _, out var name);//取得當前配方名稱
                return name?.ToString().Trim() ?? string.Empty;
            }
        }
        /// <summary> 兩台 PLC 都已連線</summary>
        private bool PLCReady => (LoadUnLoadPLC?.PLCConnect ?? false) && (GUCJRPLC?.PLCConnect ?? false);
        /// <summary> 開放進板前的檢查，所有開始與恢復進板的路徑都要通過</summary>
        private bool CanFeed()
        {
            string reason;
            if (!PLCReady)
                reason = "PLC 未連線，不能進板 / PLC not connected, feeding not allowed";
            else if (SelectingRecipe != null)
                reason = $"正在寫入配方 {SelectingRecipe}，請稍後再開始 / Recipe {SelectingRecipe} is being written, start later";
            else if (UnfinishedRecipe != null)
                reason = $"配方 {UnfinishedRecipe} 沒有完整寫入，請重新選擇配方 / Recipe {UnfinishedRecipe} was not fully written, select a recipe again";
            else
                return true;
            HostMessageViewModel.Receive("Lot", reason, false);
            return false;
        }
        /// <summary>Start </summary>
        public HCACKValule Start()
        {
            lock (LotLock)
            {
                if (!(LoadUnLoadPLC?.PCLink.Equals(true) ?? false))
                {
                    return HCACKValule.CantPerform;
                }
                Lot feeding = FeedingLot;
                if (feeding != null)//原有正在生產的情況
                {
                    if (LoadUnLoadPLC.StartCommand.Equals(false))
                    {
                        if (!CanFeed())
                        {
                            return HCACKValule.CantPerform;
                        }
                        OpenFeeding();
                        if (feeding.IsPaused)
                        {
                            feeding.IsPaused = false;
                            SECS_GEM.Kcc.ReportLot(KccHost.LotResume, feeding);
                        }
                    }
                    return HCACKValule.Acknowledge;
                }
                if (!CanFeed())
                {
                    return HCACKValule.CantPerform;
                }
                Lot next = LotQueue.FirstOrDefault(o => o.LotState.Equals(LotState.NOT_ACCESSED));
                if (next == null)//等待新增批號
                {
                    LoadUnLoadPLC.StartCommand = true;
                    return HCACKValule.Acknowledge;
                }
                if (!IsRecipeReady(next))
                {
                    return HCACKValule.CantPerform;
                }
                BeginLot(next);
                return HCACKValule.Acknowledge;
            }
        }
        /// <summary>Stop </summary>
        public HCACKValule Stop()
        {
            lock (LotLock)
            {
                //PCLink中斷或程式重啟時StartCommand會是false，但M8700可能仍為1，故一律先停止進板
                StopProduct();
                List<Lot> paused = LotQueue.Where(o => o.LotState.Equals(LotState.IN_ACCESS) && o.RemainingAmount > 0 && !o.IsPaused).ToList();
                bool stopped = LoadUnLoadPLC.StartCommand || paused.Count > 0;
                LoadUnLoadPLC.StartCommand = false;
                foreach (Lot lot in paused)
                {
                    lot.IsPaused = true;
                    SECS_GEM.Kcc.ReportLot(KccHost.LotPause, lot);
                }
                return stopped ? HCACKValule.Acknowledge : HCACKValule.Already;
            }
        }
        /// <summary> 啟動 UV 機輸送並點燈</summary>
        /// <returns> 失敗原因，成功時為 null</returns>
        private string Light_On()
        {
            string blocked()
            {
                lock (LotLock)
                {
                    return SelectingRecipe == null ? null : "正在寫入配方，請稍後再點燈 / Recipe is being written, try again later";
                }
            }
            //燈已亮時不需要寫入，由 LampOn 判斷
            return (GUCJRPLC.IsLampOn ? null : blocked()) ?? GUCJRPLC.LampOn(blocked);
        }
        /// <summary> 熄滅 UV 燈，輸送不停。進板中不可熄燈。程式不知道機內是否還有板子，要由操作員確認</summary>
        /// <param name="notify"> 燈已熄滅，但有事項要提醒操作員時呼叫</param>
        /// <returns> 失敗原因，成功時為 null</returns>
        private string Light_Off(Action<string> notify)
        {
            //燈還沒亮時不擋，讓操作員隨時可以取消點燈
            //烤箱斷線時無法確認是否停止進板，按過 Stop 後仍可熄燈，但要提醒操作員
            bool connected = LoadUnLoadPLC.PLCConnect;
            if (GUCJRPLC.IsLampOn && (LoadUnLoadPLC.StartCommand || (connected && !FeedStopped)))
                return "可能正在進板，請先按 Stop，並確認機內板子都已出板，再熄燈 / May be feeding, press Stop and make sure all panels are out before turning the lamp off";
            string failure = GUCJRPLC.LampOff();
            if (failure == null && !connected)
                notify("燈已熄滅。烤箱 PLC 未連線，無法確認已停止進板，請在機台確認 / Lamp is off. Oven PLC not connected, check on the machine that feeding has stopped");
            return failure;
        }
        /// <summary> 執行 Host 的燈控命令，等到有結果才回覆，點燈最長約 30 秒。Host 命令各自在背景執行，等待時不影響其他命令</summary>
        private RemoteCommandResponse HostLamp(string command, Func<string> action)
        {
            string failure;
            try
            {
                failure = action();
            }
            catch (Exception e)//沒有回覆會讓 Host 逾時
            {
                Log.Logger.Error(e, $"SECS {command}");
                failure = "執行失敗，請確認 PLC 連線 / failed, check PLC connection";
            }
            var HCAck = failure == null ? HCACKValule.Acknowledge : HCACKValule.CantPerform;
            ReportHostLamp(command, HCAck, failure);
            return new RemoteCommandResponse(HCAck);
        }
        /// <summary> 記錄 Host 燈控命令的結果。回覆碼不含原因，有訊息時在畫面告知操作員</summary>
        private void ReportHostLamp(string command, HCACKValule HCAck, string message)
        {
            RemoteCommandLog.Debug($"{command}:{HCAck} {message}");
            if (message != null)
                HostMessageViewModel.Receive($"Host {command}", message, false);
        }
        /// <summary> 記錄操作員按鈕的結果，有訊息時顯示在畫面</summary>
        private void ReportLamp(string command, string message)
        {
            OPCommandLog.Debug($"{command}:{message ?? "OK"}");
            if (message != null)
                HostMessageViewModel.Receive(command, message, false);
        }

        /// <summary>
        /// 關於收到 Terminal需要採取的行動
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="Message"></param>
        public void TerminalRecive(object sender, TerminalMessageArgs Message)
        {
            HostMessageViewModel.Receive("Terminal", Message.Message, false);
        }
        /// <summary> Host 呼叫操作員。等級 2 以上要停止進板並蜂鳴；程式只能停止進板，無法讓整機立即停止</summary>
        private HCACKValule HostOperatorCall(int level, string id, string message)
        {
            HostMessageViewModel.Receive($"OPCALL {level} {id}", message, level >= 2);
            RemoteCommandLog.Debug($"OPCALL:{level} {id} {message}");
            if (level < 2)
                return HCACKValule.Acknowledge;
            if (!(LoadUnLoadPLC?.PLCConnect ?? false))
                return HCACKValule.CantPerform;
            Stop();//原本就未進板也視為成功
            return HCACKValule.Acknowledge;
        }
        #endregion "初始化相關區域"
        #region "WCF連線固定摺疊區域"
        /// <summary> 與PLC程式溝通</summary>
        private readonly GPPLCGate GPPLCGate;

        /// <summary> 初始化服務</summary>
        private void InitialServiceClient()
        {

            Checker = new Timer(o =>
            {
                if (CloseConfirmed)
                    return;
                if (WCFConnect == false)
                {
                    if (Connect())
                    {
                        Initial();
                        WCFConnect = true;
                    }
                }
                else if (!Check())
                {
                    WCFConnect = false;
                }
                else
                {
                    SendHeartbeat();
                }
                NotifyPropertyChanged(nameof(CurrentDateTime));
                Checker.Change(1000, Timeout.Infinite);
            }, null, 0, Timeout.Infinite);
        }

        /// <summary> 目前送出的心跳值</summary>
        private bool HeartbeatOn;
        /// <summary> 心跳計次</summary>
        private int HeartbeatCount;
        /// <summary> PC 心跳。烤箱 PLC 要求 10 秒內要有一個脈波，每 2 秒切換一次 ON、OFF（每秒呼叫一次）</summary>
        private void SendHeartbeat()
        {
            if (!(LoadUnLoadPLC?.PLCConnect ?? false) || HeartbeatCount++ % 2 != 0)
                return;
            HeartbeatOn = !HeartbeatOn;
            try
            {
                GPPLCGate.GPServiceClient.SetDevice(((int)PLCStation.GCP).ToString(), new string[1] { "M9111" }, new string[1] { HeartbeatOn ? "1" : "0" });
            }
            catch (Exception e)//計時器內的例外會讓程式關閉
            {
                Log.Logger.Warning(e, "PC 心跳寫入失敗");
            }
        }

        /// <summary> 確認WCF連線狀態</summary>
        private bool Check()
        {
            try
            {
                if (GPPLCGate.State == CommunicationState.Opened)
                {
                    GPPLCGate.CheckSignal();

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary> 重置與WCF的通訊</summary>
        private void Initial()
        {
            try
            {
                if (GPPLCGate.State == CommunicationState.Opened)
                {
                    GPPLCGate.GPServiceClient.Initial();

                    //系統自我檢查
                    IndependentPLCList.ForEach(async plc =>
                    {
                        //檢查是否有重複的Description
                        var mutiDescription
                            = plc.GPPLCInfoList
                            .Where(o => o.Description != null && o.Description != string.Empty)
                            .GroupBy(o => o.Description)
                            .Where(o => o.Count() > 1);
                        if (mutiDescription.Count() < 1)
                        {
                            //檢查是否有重複的Point
                            var mutiPoint
                                = plc.GPPLCInfoList
                                .GroupBy(o => o.Point)
                                .Where(o => o.Count() > 1);
                            if (mutiPoint.Count() < 1)
                            {
                                var CompositePointError
                                = plc.GPPLCInfoList.Where(o => o.Device.Equals(Device.CAL) && o.Operator.Equals(Operator.Composite)
                                    && (plc.GPPLCInfoList.Where(t => t.Point.Equals(o.OperandA) && t.Description.Equals(string.Empty)).Count() > 0
                                    || plc.GPPLCInfoList.Where(t => t.Point.Equals(o.OperandB) && t.Description.Equals(string.Empty)).Count() > 0)
                                );
                                if (CompositePointError.Count() < 1)
                                {
                                    await GPPLCGate.GPServiceClient.Initial2_2Async(Provider.Mitsubishi, "", ((int)plc.PLCStation).ToString(), plc.GPPLCInfoList.Where(o => o.Description != null && o.Description != string.Empty).ToArray());
                                }
                                else
                                {
                                    Debug.WriteLine("↓↓↓↓↓↓請檢查複合點位資料↓↓↓↓↓↓");
                                    foreach (var CompositePoint in CompositePointError)
                                    {
                                        Debug.WriteLine(CompositePoint.Description);
                                    }
                                    Debug.WriteLine("↑↑↑↑↑↑請檢查複合點位資料↑↑↑↑↑↑");
                                }
                            }
                            else
                            {
                                Debug.WriteLine("↓↓↓↓↓↓請檢查重複的點位資料↓↓↓↓↓↓");
                                foreach (var mutiPointPoint in mutiPoint)
                                {
                                    Debug.WriteLine(mutiPointPoint.Key);
                                }
                                Debug.WriteLine("↑↑↑↑↑↑請檢查重複的點位資料↑↑↑↑↑↑");
                            }
                        }
                        else
                        {
                            Debug.WriteLine("↓↓↓↓↓↓請檢查重複的描述資料↓↓↓↓↓↓");
                            foreach (var mutiDescriptionPoint in mutiDescription)
                            {
                                Debug.WriteLine(mutiDescriptionPoint.Key);
                            }
                            Debug.WriteLine("↑↑↑↑↑↑請檢查重複的描述資料↑↑↑↑↑↑");
                        }
                        //系統自我檢查
                        //string[] INIDevice = { "D140", "M6500", "M6501", "M6502", "M6503", "M6504", "M6505", "M6506", "M6507", "M6510", "M6517" };
                        //string[] INIValue = { "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0" };
                        //GPServiceClient.SetDevice("1", INIDevice, INIValue);
                    });
                }
            }
            catch (Exception)
            {
            }
        }

        /// <summary> 連線服務</summary>
        public bool Connect()
        {
            try
            {
                GPPLCGate.Open();
                return GPPLCGate.State == CommunicationState.Opened;
            }
            catch (Exception ex)
            {
                GPPLCGate.Abort();
                ex.ToString();
                return false;
            }
        }
        #endregion "WCF連線固定摺疊區域"
        #region "Command摺疊區域"
        /// <summary> 子系統切換(供繫結使用)</summary>
        private ICommand _ButtonSubSystem;
        /// <summary> 子系統切換(供繫結使用)</summary>
        public ICommand ButtonSubSystem
        {
            get { return _ButtonSubSystem; }
            private set { _ButtonSubSystem = value; }
        }

        /// <summary> 子系統切換</summary>
        private void ButtonSubSystemConnect(Object e)
        {

            switch ((SubSystem)e)
            {
                //case SubSystem.ParameterSet:
                //    await Task.Factory.StartNew(() =>
                //    {
                //        var StaffInfo = StaffLogIn.Show(string.Empty, true);
                //        if (StaffInfo.Result.Item1 == true)
                //        {
                //            SystemValue = (SubSystem)e;
                //        }
                //    }, TaskCreationOptions.LongRunning);
                //    break;
                case SubSystem.AlarmHistory:
                    SystemValue = (SubSystem)e;
                    break;
                case SubSystem.PPManager:
                    PPManager.InitialData();
                    SystemValue = (SubSystem)e;
                    break;
                case SubSystem.StaffManager:
                    StaffManager.InitialData();
                    SystemValue = (SubSystem)e;
                    break;
                default:
                    SystemValue = (SubSystem)e;
                    break;
            }
        }
        /// <summary> 使用者登入(供繫結使用)</summary>
        private ICommand _ButtonStaffLogIn;
        /// <summary> 使用者登入(供繫結使用)</summary>
        public ICommand ButtonStaffLogIn
        {
            get { return _ButtonStaffLogIn; }
            private set { _ButtonStaffLogIn = value; }
        }

        /// <summary> 登入視窗使用中，登入與關閉程式不可同時使用</summary>
        private bool Verifying;
        /// <summary> 使用者登入</summary>
        private async void ButtonStaffLogInConnect(Object e)
        {
            if (Verifying)
                return;
            Verifying = true;
            SystemValue = SubSystem.Main;
            try
            {
                await Task.Factory.StartNew(() =>
                {
                    var StaffInfo = StaffLogIn.Show(string.Empty, true);
                    if (StaffInfo.Result.Item1 == true)
                    {
                        CurrentUser = new StaffInfo() { Op_Id = StaffInfo.Result.Item2, Priority = StaffInfo.Result.Item3 };
                        SECS_GEM.Kcc.Login(CurrentUser.Op_Id);
                        EventLog.Write(EventCategory.Operation, "EventLogin", null, CurrentUser.Op_Id);
                    }
                }, TaskCreationOptions.LongRunning);
            }
            finally
            {
                Verifying = false;
            }
        }
        /// <summary> 已確認關閉程式</summary>
        private volatile bool CloseConfirmed;
        /// <summary> 主畫面關閉前的確認(供繫結使用)，參數為 CancelEventArgs</summary>
        public ICommand ClosingCommand { get; private set; }
        /// <summary> 關閉程式前先詢問，再驗證人員（操作員以上），都通過才結束</summary>
        private async void ClosingConnect(Object e)
        {
            //Shutdown 會再次觸發 Closing，已確認過就放行
            if (CloseConfirmed || !(e is CancelEventArgs closing))
                return;
            closing.Cancel = true;
            if (Verifying)
                return;
            Verifying = true;
            try
            {
                if (!View.PromptWindow.Confirm("CloseConfirm", MainWindowTitle))
                    return;
                Tuple<bool, string, SysPriority> staff = await StaffLogIn.Show("CloseSignIn", true);
                if (!staff.Item1 || staff.Item3 < SysPriority.Operator)
                    return;
                if (!await BackgroundSave.WaitAsync(TimeSpan.FromSeconds(5)) && !View.PromptWindow.Confirm("CloseNotSaved", MainWindowTitle))
                    return;
                Log.Logger.Information($"程式由 {staff.Item2} 關閉");
                EventLog.Write(EventCategory.System, "EventAppClose", null, staff.Item2);
                CloseConfirmed = true;
                GPPLCGate?.Abort();
                Application.Current.Shutdown();
            }
            finally
            {
                Verifying = false;
            }
        }
        /// <summary> 使用者登出(供繫結使用)</summary>
        private ICommand _ButtonStaffLogOut;
        /// <summary> 使用者登出(供繫結使用)</summary>
        public ICommand ButtonStaffLogOut
        {
            get { return _ButtonStaffLogOut; }
            private set { _ButtonStaffLogOut = value; }
        }

        /// <summary> 使用者登出</summary>
        private void ButtonStaffLogOutConnect(Object e)
        {
            //int A = SECSTool.GEM.AxQGWrapper.AlarmReportSend(3000,0);
            SystemValue = SubSystem.Main;
            EventLog.Write(EventCategory.Operation, "EventLogout", null, CurrentUser.Op_Id);
            CurrentUser.Priority = SysPriority.Passenger;
            CurrentUser.Op_Id = "Guest";
            SECS_GEM.Kcc.Logout();
        }

        /// <summary> OP輸入資料按鈕(供繫結使用)</summary>
        private ICommand _ButtonOPInput;
        /// <summary> OP輸入資料按鈕(供繫結使用)</summary>
        public ICommand ButtonOPInput
        {
            get { return _ButtonOPInput; }
            private set { _ButtonOPInput = value; }
        }

        /// <summary> OP輸入資料按鈕</summary>
        private async void ButtonOPInputConnect(Object e)
        {
            await Task.Factory.StartNew(() =>
            {
                var Result = OPInputViewModel.Show();
                if (Result.Result.Item1 == true)
                {
                    CurrentOPInputData = Result.Result.Item2;
                    string Max = DBConnect.FindData<ProductRecord>("GCP_GUC", "ProductData", o => o.LotId.StartsWith(CurrentOPInputData.LotId)).Max(o => o.SubstrateId);
                    if (Max == null || Max.Equals(string.Empty))
                    {
                        CurrentProductedCount = 0;
                    }
                    else
                    {
                        if (int.TryParse(Max.Substring(CurrentOPInputData.LotId.Length), out int max))
                            CurrentProductedCount = max;
                        else
                            CurrentProductedCount = 0;
                    }
                    //CurrentProductedCount = 0;
                }
            }, TaskCreationOptions.LongRunning);
        }
        /// <summary> 清除OP輸入資料按鈕(供繫結使用)</summary>
        private ICommand _ButtonClearOPInput;
        /// <summary> 清除OP輸入資料按鈕(供繫結使用)</summary>
        public ICommand ButtonClearOPInput
        {
            get { return _ButtonClearOPInput; }
            private set { _ButtonClearOPInput = value; }
        }

        private async void ButtonClearOPInputConnect(Object e)
        {
            await Task.Factory.StartNew(() =>
            {
                CurrentOPInputData = null;
                string Max = DBConnect.FindData<ProductRecord>("GCP_GUC", "ProductData", o => o.LotId.StartsWith(DateTime.Now.ToString("yyyyMMdd"))).Max(o => o.SubstrateId);
                if (Max == null || Max.Equals(string.Empty))
                {
                    CurrentProductedCount = 0;
                }
                else
                {
                    //if (int.TryParse(Max.Substring(9), out int max))
                    if (int.TryParse(Max, out int max))
                        CurrentProductedCount = max;
                    else
                        CurrentProductedCount = 0;
                }
            }, TaskCreationOptions.LongRunning);
        }

        /// <summary> 輸送帶開啟</summary>
        public RelayCommand ButtonSelectPP { get; private set; }
        /// <summary> 開始生產</summary>
        public RelayCommand ButtonStart { get; private set; }
        /// <summary> 結束生產</summary>
        public RelayCommand ButtonStop { get; private set; }
        /// <summary> 輸送帶開啟</summary>
        public GPPLCButton ButtonConveyorStart { get; private set; }
        /// <summary> 輸送帶關閉</summary>
        public GPPLCButton ButtonConveyorStop { get; private set; }
        /// <summary> UV開啟</summary>
        public GPPLCButton ButtonUVON { get; private set; }
        /// <summary> UV關閉</summary>
        public GPPLCButton ButtonUVOFF { get; private set; }
        /// <summary> UV開啟</summary>
        public RelayCommand ButtonLIGHT_ON { get; private set; }
        /// <summary> UV關閉</summary>
        public RelayCommand ButtonLIGHT_OFF { get; private set; }
        /// <summary> ADDLOT</summary>
        public RelayCommand ButtonADDLOT { get; private set; }
        /// <summary> REMOVELOT</summary>
        public RelayCommand ButtonREMOVELOT { get; private set; }
        /// <summary> S10F1 Terminal回應(供繫結使用)</summary>
        private ICommand _ButtonTerminalReply;
        /// <summary> S10F1 Terminal回應(供繫結使用)</summary>
        public ICommand ButtonTerminalReply
        {
            get { return _ButtonTerminalReply; }
            private set { _ButtonTerminalReply = value; }
        }

        /// <summary> S10F1 Terminal回應</summary>
        private async void ButtonTerminalReplyConnect(Object e)
        {
            await Task.Factory.StartNew(() =>
            {
                var TerminalReply = TerminalReplyViewModel.ShowAsync();
                if (TerminalReply.Result.Item1 == true)
                {
                    SECS_GEM.AxQGWrapper.SendTerminalMessage(TerminalReply.Result.Item2);
                }
            }, TaskCreationOptions.LongRunning);
        }
        #endregion "Command摺疊區域"
        #region "SubstrateTracing"
        #endregion "SubstrateTracing"
        #region "LotManager"
        /// <summary> 設定PLC開始進板</summary>
        private void StartProduct()
        {
            if (GCFPLC.StartCommand.Equals(true))
            {
                FeedStopped = false;
                GPPLCGate.GPServiceClient.SetDevice(((int)PLCStation.GCP).ToString(), new string[1] { "M8700" }, new string[1] { "1" });
            }
        }
        /// <summary> 最後一次送出的進板許可是停止。程式剛啟動時為 false，因為 M8700 可能仍為 1</summary>
        private volatile bool FeedStopped;
        /// <summary> 設定PLC停止進板</summary>
        private void StopProduct()
        {
            GPPLCGate.GPServiceClient.SetDevice(((int)PLCStation.GCP).ToString(), new string[1] { "M8700" }, new string[1] { "0" });
            FeedStopped = LoadUnLoadPLC.PLCConnect;//寫入沒有回傳結果，斷線時可能沒有寫到
            //SetValue(Tuple.Create(ControlPoint.M8700.ToString(), "0"));
        }
        /// <summary> 批號佇列、進板與目前配方共用的鎖。畫面、Host 與 PLC 訊號在不同執行緒，存取前都要取得</summary>
        private readonly object LotLock = new object();
        /// <summary> 正在進板（或進板途中被暫停）的批號，沒有時為 null</summary>
        private Lot FeedingLot => LotQueue.FirstOrDefault(o => o.LotState.Equals(LotState.IN_ACCESS) && o.RemainingAmount > 0);
        /// <summary> 開放進板。PLC 寫入失敗時還原狀態，才能再次開始</summary>
        private void OpenFeeding()
        {
            LoadUnLoadPLC.StartCommand = true;
            try
            {
                StartProduct();
            }
            catch (Exception)
            {
                LoadUnLoadPLC.StartCommand = false;
                throw;
            }
        }
        /// <summary> 開始指定的批號</summary>
        private void BeginLot(Lot l)
        {
            OpenFeeding();
            l.ProductStart();
        }
        /// <summary> 已在生產狀態時，自動接續下一批。Host 的批次要等 Host 或操作員下開始命令，不自動開始</summary>
        public void StartALot()
        {
            lock (LotLock)
            {
                if (FeedingLot != null || LoadUnLoadPLC.StartCommand.Equals(false))
                    return;
                Lot next = LotQueue.FirstOrDefault(o => o.LotState.Equals(LotState.NOT_ACCESSED));
                if (next == null)
                    return;
                if (next.HostData != null || !CanFeed())
                {
                    LoadUnLoadPLC.StartCommand = false;//讓操作員可以再按開始
                    return;
                }
                try
                {
                    BeginLot(next);
                }
                catch (Exception e)//批號仍在佇列中，可以再按開始
                {
                    Log.Logger.Error(e, $"批號 {next.LotID} 無法開始進板");
                    HostMessageViewModel.Receive("PLC", $"批號 {next.LotID} 無法開始進板，請確認 PLC 連線 / Lot {next.LotID} not started, check PLC connection", true);
                }
            }
        }
        /// <summary> 結束一批板子進入</summary>
        public void StopALot(string lotid)
        {
            lock (LotLock)
            {
                if (LotQueue.Any(o => o.LotState.Equals(LotState.IN_ACCESS) && o.LotID.Equals(lotid)))
                {
                    //Stop(); //20210608 --可能需要批與批暫停//20220418連續進板 與楊梅廠同
                    StopProduct();
                }
                StartALot();//確定是否有下一批
            }
        }
        /// <summary> 結束一批板子</summary>
        public void CompleteALot(string lotid)
        {
            lock (LotLock)
            {
                Lot lot = LotQueue.FirstOrDefault(o => o.LotState.Equals(LotState.COMPLETE) && o.LotID.Equals(lotid));
                if (lot != null)
                {
                    LotQueue.Remove(lot);
                }
            }
        }
        /// <summary> 每次進板都要做</summary>
        public void PanelIn(Substrate s)
        {
            lock (LotLock)
            {
                Lot L = FeedingLot;
                if (L != null)
                {
                    s.LotId = L.LotID;
                    s.Barcode = $"{L.LotID}-{L.ProducedAmount + 1}";
                    L.AddSubstrate(s);
                    //KCC 板件進出事件要有實際的產品序號，取得 PLC 訊號後再加
                    if (L.RemainingAmount.Equals(0))
                    {
                        StopALot(L.LotID);//剩餘數量0
                    }
                }
            }
        }
        /// <summary> 每次進板都要做</summary>
        public void PanelOut(Substrate s)
        {
            lock (LotLock)
            {
                Lot L = LotQueue.FirstOrDefault(o => o.LotID.Equals(s.LotId) && o.LotState.Equals(LotState.IN_ACCESS));
                if (L != null)
                {
                    //先送出板再送結批
                    s.EndProduct();
                    L.EndSubstrate(s);
                }
            }
        }
        /// <summary> 新增批號 </summary>
        /// <param name="lotid">批號</param>
        /// <param name="quality">數量</param>
        public HCACKValule ADDLOT(string lotid, int quality)
        {
            if (quality <= 0)
                return HCACKValule.ParameterInvalid;
            Lot NLot = new Lot(lotid, quality);
            NLot.CompletedLot += CompleteALot;
            lock (LotLock)
            {
                LotQueue.Add(NLot);
                StartALot();//確定是否該啟動
            }
            return HCACKValule.Acknowledge;
        }
        /// <summary> 移除批號 </summary>
        /// <param name="lotid">批號</param>
        public HCACKValule REMOVELOT(string lotid)
        {
            lock (LotLock)
            {
                LotQueue.Where(o => o.LotID.Equals(lotid)).ToList().ForEach(RemoveLot);
            }
            return HCACKValule.Acknowledge;
        }
        /// <summary> 由佇列移除一批。生產中的批號先停止進板；不自動開始下一批，避免把要移除的批號啟動</summary>
        private void RemoveLot(Lot l)
        {
            bool started = l.LotState.Equals(LotState.IN_ACCESS);
            StopFeeding(l);
            LotQueue.Remove(l);
            SECS_GEM.Kcc.ReportLot(started ? KccHost.LotAbort : KccHost.LotCancel, l);
            if (started)
                l.ProductAbort();
        }
        /// <summary> 停止這一批進板，下一批要重新按開始。已全部進板的批號不處理，此時進板中的是下一批</summary>
        private void StopFeeding(Lot l)
        {
            if (l.LotState.Equals(LotState.IN_ACCESS) && l.RemainingAmount > 0)
            {
                StopProduct();
                LoadUnLoadPLC.StartCommand = false;
            }
        }
        /// <summary> Host 指定配方的批號，要先選好該配方，且兩台 PLC 都已寫入目前的內容才能開始</summary>
        private bool IsRecipeReady(Lot l)
        {
            string recipe = l.HostData?.Recipe;
            if (string.IsNullOrEmpty(recipe) || recipe == LoadedRecipe)
                return true;
            HostMessageViewModel.Receive("Lot", $"批號 {l.LotID} 需使用配方 {recipe}，請先選擇配方 / Select recipe {recipe} for lot {l.LotID}", false);
            return false;
        }
        /// <summary> Host 下發批次資料，加入佇列等待開始命令</summary>
        private HCACKValule HostLotReceived(HostLotData data)
        {
            HCACKValule HCAck;
            lock (LotLock)
            {
                Lot lot = LotQueue.FirstOrDefault(o => o.LotID.Equals(data.LotID));
                HCAck = lot == null ? AddHostLot(data) : UpdateHostLot(lot, data);
            }
            RemoteCommandLog.Debug($"LOT DATA:{HCAck} {data.LotID} {data.Quantity} {data.Recipe}");
            return HCAck;
        }
        private HCACKValule AddHostLot(HostLotData data)
        {
            Lot lot = new Lot(data);
            lot.CompletedLot += CompleteALot;
            LotQueue.Add(lot);
            SECS_GEM.Kcc.ReportLot(KccHost.LotReady, lot);
            StartALot();
            return HCACKValule.Acknowledge;
        }
        private HCACKValule UpdateHostLot(Lot lot, HostLotData data)
        {
            bool started = lot.LotState.Equals(LotState.IN_ACCESS);
            if (started && data.Recipe.Length > 0)
            {
                //生產中不能換配方，否則上報的配方會與實際生產的不同
                string inUse = string.IsNullOrEmpty(lot.HostData?.Recipe) ? CurrentRecipe : lot.HostData.Recipe;
                if (data.Recipe != inUse)
                    return HCACKValule.CantPerform;
            }
            //已進板的片數無法收回；要提早結束請用結束命令
            if (data.IsWholeLot && data.Quantity < lot.Amount && lot.ProducedAmount > 0 && data.Quantity <= lot.ProducedAmount)
                return HCACKValule.CantPerform;
            bool fromOperator = lot.HostData == null;
            bool allFed = FeedingLot == null;
            lot.UpdateHostData(data);
            if (fromOperator)
            {
                //操作員先輸入的批號，補報 Host 還沒收到的事件
                SECS_GEM.Kcc.ReportLot(KccHost.LotReady, lot);
                if (started)
                    SECS_GEM.Kcc.ReportLot(KccHost.LotStart, lot);
                if (lot.IsPaused)
                    SECS_GEM.Kcc.ReportLot(KccHost.LotPause, lot);
            }
            if (allFed && FeedingLot != null && LoadUnLoadPLC.StartCommand)//全部進板後又追加產品
            {
                if (CanFeed())
                    OpenFeeding();
                else
                    LoadUnLoadPLC.StartCommand = false;//讓操作員可以再按開始
            }
            return HCACKValule.Acknowledge;
        }
        /// <summary> Host 批次命令。完成後由批號流程上報同編號的事件</summary>
        private HCACKValule HostLotCommand(int command, string lotid)
        {
            HCACKValule HCAck;
            lock (LotLock)
            {
                HCAck = RunHostLotCommand(command, LotQueue.FirstOrDefault(o => o.LotID.Equals(lotid)));
            }
            RemoteCommandLog.Debug($"LOT {command}:{HCAck} {lotid}");
            return HCAck;
        }
        private HCACKValule RunHostLotCommand(int command, Lot lot)
        {
            if (lot == null)
                return HCACKValule.ParameterInvalid;
            bool started = lot.LotState.Equals(LotState.IN_ACCESS);
            if (command == KccHost.LotCancel && !started)
            {
                RemoveLot(lot);
                return HCACKValule.Acknowledge;
            }
            if (!(LoadUnLoadPLC?.PLCConnect ?? false))
                return HCACKValule.CantPerform;
            switch (command)
            {
                case KccHost.LotStart when !started:
                    if (!LoadUnLoadPLC.PCLink
                        || FeedingLot != null
                        || LotQueue.First(o => o.LotState.Equals(LotState.NOT_ACCESSED)) != lot
                        || !IsRecipeReady(lot)
                        || !CanFeed())
                        return HCACKValule.CantPerform;
                    BeginLot(lot);
                    return HCACKValule.Acknowledge;
                case KccHost.LotEnd when started:
                    StopFeeding(lot);
                    lot.ProductEnd();
                    return HCACKValule.Acknowledge;
                case KccHost.LotAbort when started:
                    RemoveLot(lot);
                    return HCACKValule.Acknowledge;
                //進板是整機共用的，只有正在進板的批號可以暫停或繼續
                case KccHost.LotPause when lot == FeedingLot:
                    return Stop();
                case KccHost.LotResume when lot == FeedingLot:
                    return Start();
                default://狀態不符，或沒有移動載具的功能
                    return HCACKValule.CantPerform;
            }
        }

        #endregion "LotManager"
        #region WCFcallback
        /// <summary> 關於資料蒐集的Ack</summary>
        void SearchACT(string StationNo, MeasuringPoint Point, string Value)
        {
            try
            {
                if (!Enum.TryParse(StationNo, out PLCStation i) || !Enum.IsDefined(typeof(PLCStation), i))
                    return;
                IndependentPLCList.Find(o => o.PLCStation.Equals(i)).StationSearchACT(Point, Value);
            }
            catch (Exception e)
            {
                Log.Logger.Error(e, "IGPServiceCallback.SearchACT");
            }
        }
        /// <summary> 暫定PLC連線資訊</summary>
        void StatusBack(string PLCInfo, bool val)
        {
            try
            {
                if (!Enum.TryParse(PLCInfo, out PLCStation i) || !Enum.IsDefined(typeof(PLCStation), i))
                    return;
                if (val.Equals(true))
                {
                    Task.Run(async () =>
                    {
                        try
                        {
                            List<Tuple<MeasuringPoint, string>> Tmp = JsonConvert.DeserializeObject<List<Tuple<MeasuringPoint, string>>>(CompressString.GZipDecompressString(await GPPLCGate.GPServiceClient.Initial3_NewAsync(PLCInfo)));
                            Log.Logger.Debug("IGPServiceCallback.StatusBack5");
                            Tmp.ToList().ForEach(point =>
                            {
                                IndependentPLCList.Find(o => o.PLCStation.Equals(i)).StationSearchACT(point.Item1, point.Item2).Wait();
                            });
                            IndependentPLCList.Find(o => o.PLCStation.Equals(i)).PLCConnect = val;
                            Log.Logger.Debug("IGPServiceCallback.StatusBack6");
                        }
                        catch (Exception ex2)
                        {
                            ex2.ToString();
                        }
                    }
                    );
                }
                else
                {
                    IndependentPLCList.Find(o => o.PLCStation.Equals(i)).PLCConnect = val;
                }
            }
            catch (Exception e)
            {
                Log.Logger.Error(e, "IGPServiceCallback.StatusBack");
            }
        }
        #endregion callback部分
        #region PropertyChangedEventHandler
        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion PropertyChangedEventHandler

    }
}
