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
    public class GCPGUCClass : INotifyPropertyChanged, IGPServiceCallback
    {
        #region "主要Property區域"
        /// <summary> 主視窗名稱</summary>
        public String MainWindowTitle
        {
            get
            {
                var v = Assembly.GetExecutingAssembly().GetName().Version;
                return $"群翊工業  {v.Major}.{v.Minor}.{v.Build}.{v.Revision}  User:{CurrentUser.Op_Id}";
            }
        }
        /// <summary> 目前時間</summary>
        public String CurrentDateTime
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
        public String LoadFrameBarcode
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
        public String UnLoadFrameBarcode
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
            OPCommandLog = new LoggerConfiguration().WriteTo.File($@"C:\GP\OPCommand\OPCommandLog.txt", rollingInterval: RollingInterval.Day, shared: true, encoding: System.Text.Encoding.UTF8).MinimumLevel.Debug().CreateLogger();
            RemoteCommandLog = new LoggerConfiguration().WriteTo.File($@"C:\GP\RemoteCommand\RemoteCommandLog.txt", rollingInterval: RollingInterval.Day, shared: true, encoding: System.Text.Encoding.UTF8).MinimumLevel.Debug().CreateLogger();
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
            GPPLCGate.InitialInstanceContext(this);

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
            SECS_GEM.InsertPPEvent += InsertPPCommand;
            SECS_GEM.DeletePPEvent += DeletePPCommand;
            SECS_GEM.SelectPPCommand += rm =>
            {
                try
                {
                    if (GCFPLC.PCLink)
                    {
                        PPManager PM = new PPManager();
                        String ProcessProgramName = rm.RemoteCommandParameter.FirstOrDefault(t => t.CPNAME.ObjectData.ToString().ToUpper().Equals("PPID")).CPVAL.ObjectData.ToString();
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
                var HCAck = Start();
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
            SECS_GEM.LightONCommand += rm =>
            {
                //var Tmp = IndependentPLCList.Find(o => o.PLCStation.Equals(PLCStation.GUCJ)) as GUCJPLC;
                //var HCAck = Tmp.Light_On().Result;
                var HCAck = HCACKValule.Acknowledge;
                RemoteCommandLog.Debug($"Light_On:{HCAck}");
                return new RemoteCommandResponse(HCAck);
            };
            SECS_GEM.LightOFFCommand += rm =>
            {
                //var Tmp = IndependentPLCList.Find(o => o.PLCStation.Equals(PLCStation.GUCJ)) as GUCJPLC;
                //HCACKValule HCAck = Tmp.Light_Off().Result;
                var HCAck = HCACKValule.Acknowledge;
                RemoteCommandLog.Debug($"Light_Off:{HCAck}");
                return new RemoteCommandResponse(HCAck);
            };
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
                var HCAck = REMOVELOT(lotid);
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
            BindingOperations.EnableCollectionSynchronization(LotQueue, new Object());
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
            //建立動作
            InitialCommand();
            //建立資料蒐集的容器
            SystemValue = SubSystem.Main;
            InitialServiceClient();
            InitialDataRecordTimer();
        }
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
                            String UnLoadFrameBarcodeTmp = UnLoadFrameBarcode;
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
            ButtonStaffLogIn = new RelayCommand(ButtonStaffLogInConnect, parm => true);
            ButtonStaffLogOut = new RelayCommand(ButtonStaffLogOutConnect, parm => true);
            ButtonOPInput = new RelayCommand(ButtonOPInputConnect);
            ButtonClearOPInput = new RelayCommand(ButtonClearOPInputConnect);
            ButtonSelectPP = new RelayCommand(async o =>
            {
                await Task.Factory.StartNew(() =>
                {
                    var Tmp = PPSelectViewModel.Show().Result;
                    if (Tmp.Item1.Equals(true))
                    {
                        if (Tmp.Item2 != null)
                        {
                            PPSelect(Tmp.Item2);
                        }
                    }
                }, TaskCreationOptions.LongRunning);
            }, parm => true);
            //ButtonConveyorStart = new GPPLCButton(GPPLCInfoList.First(o => o.Point.Equals(ControlPoint.M610.ToString())));
            //ButtonConveyorStart.PLCValueSet += SetValue;
            //ButtonConveyorStop = new GPPLCButton(GPPLCInfoList.First(o => o.Point.Equals(ControlPoint.M611.ToString())));
            //ButtonConveyorStop.PLCValueSet += SetValue;
            //ButtonUVON = new GPPLCButton(GPPLCInfoList.First(o => o.Point.Equals(ControlPoint.M612.ToString())));
            //ButtonUVON.PLCValueSet += SetValue;
            //ButtonUVOFF = new GPPLCButton(GPPLCInfoList.First(o => o.Point.Equals(ControlPoint.M613.ToString())));
            //ButtonUVOFF.PLCValueSet += SetValue;
            ButtonStart = new RelayCommand(async o =>
            {
                await Task.Factory.StartNew(() =>
                {
                    Start();
                    OPCommandLog.Debug($"START");
                }, TaskCreationOptions.LongRunning);
            }, parm => true);
            ButtonStop = new RelayCommand(async o =>
            {
                await Task.Factory.StartNew(() =>
                {
                    Stop();
                    OPCommandLog.Debug($"STOP");
                }, TaskCreationOptions.LongRunning);
            }, parm => true);
            ButtonLIGHT_ON = new RelayCommand(async o =>
            {
                await Task.Factory.StartNew(async () =>
                {
                    await Light_On();
                    OPCommandLog.Debug($"Light_On");
                }, TaskCreationOptions.LongRunning);
            }, parm => true);
            ButtonLIGHT_OFF = new RelayCommand(async o =>
            {
                await Task.Factory.StartNew(async () =>
                {
                    //await Light_Off();
                    OPCommandLog.Debug($"Light_Off");
                }, TaskCreationOptions.LongRunning);
            }, parm => true);
            ButtonADDLOT = new RelayCommand(async o =>
            {
                await Task.Factory.StartNew(() =>
                {
                    var Tmp = ADDLOTViewModel.Show().Result;
                    if (Tmp.Item1.Equals(true))
                    {
                        if (Tmp.Item2.Amount != 0 && Tmp.Item2.lotid != string.Empty)
                        {
                            ADDLOT(Tmp.Item2.lotid, Tmp.Item2.Amount);
                            OPCommandLog.Debug($"ADDLOT{Tmp.Item2.lotid}{Tmp.Item2.Amount}");
                        }
                    }
                }, TaskCreationOptions.LongRunning);
            }, parm => true);
            ButtonREMOVELOT = new RelayCommand(async o =>
            {
                await Task.Factory.StartNew(() =>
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
                }, TaskCreationOptions.LongRunning);
            }, parm => true);
            ButtonTerminalReply = new RelayCommand(ButtonTerminalReplyConnect, parm => true);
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
        /// <summary>Start </summary>
        public HCACKValule PPSelect(PPBase<ProcessProgram> P)
        {
            //佇列中有批號時不可換配方，除非沒有批號在生產，且下一批是 Host 指定使用這個配方
            bool nextLotNeedsIt = !LotQueue.Any(o => o.LotState.Equals(LotState.IN_ACCESS)) && LotQueue.FirstOrDefault()?.HostData?.Recipe == P.ProcessProgramName;
            if (CurrentRecipe == P.ProcessProgramName || LotQueue.Count == 0 || nextLotNeedsIt)
            {
                if (GCFPLC.PPSelectLamda(P).Result.Equals(true)
                               && GUCJRPLC.PPSelectLamda(P).Result.Equals(true))
                {
                    GPPLCGate.GPServiceClient.SetDevice(((int)PLCStation.GCP).ToString(), new string[1] { "M8701" }, new string[1] { "1" });
                    Task.Delay(TimeSpan.FromSeconds(2)).Wait();
                    GPPLCGate.GPServiceClient.SetDevice(((int)PLCStation.GCP).ToString(), new string[1] {
                                "M8701" }, new string[1] { "0" });
                    SECS_GEM.Kcc.RecipeSelected(P.ProcessProgramName);
                    return HCACKValule.Acknowledge;
                }
            }
            return HCACKValule.CantPerform;
        }
        /// <summary> 目前使用的配方名稱</summary>
        private string CurrentRecipe
        {
            get
            {
                SECS_GEM.AxQGWrapper.GetSV(42, out _, out var name);//取得當前配方名稱
                return name?.ToString().Trim() ?? string.Empty;
            }
        }
        /// <summary>Start </summary>
        public HCACKValule Start()
        {
            if (LoadUnLoadPLC?.PCLink.Equals(true) ?? false)
            {
                if (LoadUnLoadPLC.StartCommand.Equals(true))
                {
                    return HCACKValule.Acknowledge;
                }
                //else if (!GUCJRPLC?.LampState.DemoVal.Equals("2") ?? true)
                //{
                //    return HCACKValule.CantPerform;
                //}
                else
                {
                    var Tmp = LotQueue.Where(o => o.LotState.Equals(LotState.IN_ACCESS) && o.RemainingAmount > 0);
                    if (Tmp.Count() == 0 && !IsRecipeReady(LotQueue.FirstOrDefault(o => o.LotState.Equals(LotState.NOT_ACCESSED))))
                    {
                        return HCACKValule.CantPerform;
                    }
                    LoadUnLoadPLC.StartCommand = true;
                    if (Tmp.Count() > 0)//原有正在生產的情況
                    {
                        StartProduct();
                        SECS_GEM.Kcc.ReportLot(KccHost.LotResume, Tmp.First());
                    }
                    else
                    {
                        StartALot();
                    }
                    return HCACKValule.Acknowledge;
                }
            }
            else
            {
                return HCACKValule.CantPerform;
            }
        }
        /// <summary>Stop </summary>
        public HCACKValule Stop()
        {
            //PCLink中斷或程式重啟時StartCommand會是false，但M8700可能仍為1，故一律先停止進板
            StopProduct();
            if (LoadUnLoadPLC.StartCommand.Equals(false))
            {
                return HCACKValule.Already;
            }
            LoadUnLoadPLC.StartCommand = false;
            LotQueue.Where(o => o.LotState.Equals(LotState.IN_ACCESS) && o.RemainingAmount > 0).ToList().ForEach(l => SECS_GEM.Kcc.ReportLot(KccHost.LotPause, l));
            return HCACKValule.Acknowledge;
        }
        /// <summary>ConveyorStart </summary>
        private void ConveyorStart()
        {
            //GPServiceClien.GPServiceClient.SetDeviceByDefine(((int)PLCStation).ToString(), new String[] { "ConveyorON" }, new String[] { "1" });
        }
        /// <summary>ConveyorStop </summary>
        private void ConveyorStop()
        {
            //GPServiceClien.GPServiceClient.SetDeviceByDefine(((int)PLCStation).ToString(), new String[] { "ConveyorOFF" }, new String[] { "1" });
        }
        /// <summary>UVON </summary>
        private void UVON()
        {
            //GPServiceClien.GPServiceClient.SetDeviceByDefine(((int)PLCStation).ToString(), new String[] { "UVON" }, new String[] { "1" });
        }
        /// <summary>UVOFF </summary>
        private void UVOFF()
        {
            //GPServiceClien.GPServiceClient.SetDeviceByDefine(((int)PLCStation).ToString(), new String[] { "UVOFF" }, new String[] { "1" });
        }
        /// <summary> Light_On指令</summary>
        /// <returns> 執行結果</returns>
        public Task<HCACKValule> Light_On()
        {
            return Task.Run(() =>
            {
                if (GUCJRPLC?.LightOn.Equals(false) ?? false)//判斷沒連線則驅動無效
                {
                    ConveyorStart();
                    Thread.Sleep(TimeSpan.FromSeconds(5));
                    //Task.Delay(TimeSpan.FromSeconds(5)).Wait();
                }
                if (GUCJRPLC?.LightOn.Equals(true) ?? false)//UV機輸送運轉
                {
                    if (GUCJRPLC?.LightOn.Equals(false) ?? false)
                    {
                        UVON();
                        Task.Delay(TimeSpan.FromSeconds(5)).Wait();
                        if (GUCJRPLC?.LightOn.Equals(true) ?? false)
                        {
                            return HCACKValule.Acknowledge;
                        }
                        else
                        {
                            return HCACKValule.CantPerform;
                        }
                    }
                }
                else//UV機輸送未運轉
                {
                    return HCACKValule.CantPerform;
                }
                return HCACKValule.CantPerform;
            });
        }
        /// <summary> Light_Off指令</summary>
        /// <returns> 執行結果</returns>
        public Task<HCACKValule> Light_Off()
        {
            return Task.Run(async () =>
            {
                if (GUCJRPLC?.LightOn.Equals(true) ?? false)
                {
                    UVOFF();
                    await Task.Delay(TimeSpan.FromSeconds(5));
                }
                if (GUCJRPLC?.LightOn.Equals(true) ?? false)
                {
                    return HCACKValule.CantPerform;
                }
                else
                {
                    if (GCFPLC?.MoventStart.Equals(true) ?? false)//UV機輸送運轉
                    {
                        ConveyorStop();//停止輸送
                    }
                }
                return HCACKValule.CantPerform;
            });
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
                }
                NotifyPropertyChanged(nameof(CurrentDateTime));
                Checker.Change(1000, Timeout.Infinite);
            }, null, 0, Timeout.Infinite);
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
                        //String[] INIDevice = { "D140", "M6500", "M6501", "M6502", "M6503", "M6504", "M6505", "M6506", "M6507", "M6510", "M6517" };
                        //String[] INIValue = { "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0" };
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
                //        var StaffInfo = StaffLogIn.Show(String.Empty, true);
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

        /// <summary> 使用者登入</summary>
        private async void ButtonStaffLogInConnect(Object e)
        {
            SystemValue = SubSystem.Main;
            await Task.Factory.StartNew(() =>
            {
                var StaffInfo = StaffLogIn.Show(String.Empty, true);
                if (StaffInfo.Result.Item1 == true)
                {
                    CurrentUser = new StaffInfo() { Op_Id = StaffInfo.Result.Item2, Priority = StaffInfo.Result.Item3 };
                    SECS_GEM.Kcc.Login(CurrentUser.Op_Id);
                }
            }, TaskCreationOptions.LongRunning);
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
                    String Max = DBConnect.FindData<ProductRecord>("GCP_GUC", "ProductData", o => o.LotId.StartsWith(CurrentOPInputData.LotId)).Max(o => o.SubstrateId);
                    if (Max == null || Max.Equals(String.Empty))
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
                String Max = DBConnect.FindData<ProductRecord>("GCP_GUC", "ProductData", o => o.LotId.StartsWith(DateTime.Now.ToString("yyyyMMdd"))).Max(o => o.SubstrateId);
                if (Max == null || Max.Equals(String.Empty))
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
                GPPLCGate.GPServiceClient.SetDevice(((int)PLCStation.GCP).ToString(), new string[1] { "M8700" }, new string[1] { "1" });
            }
        }
        /// <summary> 設定PLC停止進板</summary>
        private void StopProduct()
        {
            GPPLCGate.GPServiceClient.SetDevice(((int)PLCStation.GCP).ToString(), new string[1] { "M8700" }, new string[1] { "0" });
            //SetValue(Tuple.Create(ControlPoint.M8700.ToString(), "0"));
        }
        /// <summary> 開始一批板子進入</summary>
        public void StartALot()
        {
            var Tmp = LotQueue.Where(o => o.LotState.Equals(LotState.IN_ACCESS) && o.RemainingAmount > 0);
            if (Tmp.Count().Equals(0) && LoadUnLoadPLC.StartCommand.Equals(true))//需換下一批料號
            {
                Tmp = LotQueue.Where(o => o.LotState.Equals(LotState.NOT_ACCESSED));
                if (Tmp.Count() > 0)
                {
                    Lot L = Tmp.First();
                    if (!IsRecipeReady(L))
                        return;
                    StartProduct();
                    L.ProductStart();
                }
            }
        }
        /// <summary> 結束一批板子進入</summary>
        public void StopALot(string lotid)
        {
            var Tmp = LotQueue.Where(o => o.LotState.Equals(LotState.IN_ACCESS) && o.LotID.Equals(lotid));
            if (Tmp.Count() > 0)
            {
                //Stop(); //20210608 --可能需要批與批暫停//20220418連續進板 與楊梅廠同
                StopProduct();
            }
            StartALot();//確定是否有下一批
        }
        /// <summary> 結束一批板子</summary>
        public void CompleteALot(string lotid)
        {
            var Tmp = LotQueue.Where(o => o.LotState.Equals(LotState.COMPLETE) && o.LotID.Equals(lotid));
            if (Tmp.Count() > 0)
            {
                LotQueue.Remove(Tmp.First());
            }
        }
        /// <summary> 每次進板都要做</summary>
        public void PanelIn(Substrate s)
        {
            var Tmp = LotQueue.Where(o => o.LotState.Equals(LotState.IN_ACCESS) && o.RemainingAmount > 0);
            if (Tmp.Count() > 0)
            {
                Lot L = Tmp.First();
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
        /// <summary> 每次進板都要做</summary>
        public void PanelOut(Substrate s)
        {
            var Tmp = LotQueue.Where(o => o.LotID.Equals(s.LotId) && o.LotState.Equals(LotState.IN_ACCESS));
            if (Tmp.Count() > 0)
            {
                Lot L = Tmp.First();
                //先送出板再送結批
                s.EndProduct();
                L.EndSubstrate(s);
            }
        }
        /// <summary> 新增批號 </summary>
        /// <param name="lotid">批號</param>
        /// <param name="quality">數量</param>
        public HCACKValule ADDLOT(string lotid, int quality)
        {
            Lot NLot = new Lot(lotid, quality);
            NLot.CompletedLot += CompleteALot;
            LotQueue.Add(NLot);
            StartALot();//確定是否該啟動
            return HCACKValule.Acknowledge;
        }
        /// <summary> 移除批號 </summary>
        /// <param name="lotid">批號</param>
        public HCACKValule REMOVELOT(string lotid)
        {
            LotQueue.Where(o => o.LotID.Equals(lotid)).ToList().ForEach(RemoveLot);
            return HCACKValule.Acknowledge;
        }
        /// <summary> 由佇列移除一批。生產中的批號先停止進板；不自動開始下一批，避免把要移除的批號啟動</summary>
        private void RemoveLot(Lot l)
        {
            bool started = l.LotState.Equals(LotState.IN_ACCESS);
            StopFeeding(l);
            LotQueue.Remove(l);
            SECS_GEM.Kcc.ReportLot(started ? KccHost.LotAbort : KccHost.LotCancel, l);
        }
        /// <summary> 停止這一批進板。已全部進板的批號不處理，此時進板中的是下一批</summary>
        private void StopFeeding(Lot l)
        {
            if (l.LotState.Equals(LotState.IN_ACCESS) && l.RemainingAmount > 0)
                StopProduct();
        }
        /// <summary> Host 指定配方的批號，要先選好該配方才能開始</summary>
        private bool IsRecipeReady(Lot l)
        {
            string recipe = l?.HostData?.Recipe;
            if (string.IsNullOrEmpty(recipe) || recipe == CurrentRecipe)
                return true;
            HostMessageViewModel.Receive("Lot", $"批號 {l.LotID} 需使用配方 {recipe}，請先選擇配方 / Select recipe {recipe} for lot {l.LotID}", false);
            return false;
        }
        /// <summary> Host 下發批次資料，加入佇列等待開始命令</summary>
        private HCACKValule HostLotReceived(HostLotData data)
        {
            lock (HostLotLock)
            {
                Lot lot = LotQueue.FirstOrDefault(o => o.LotID.Equals(data.LotID));
                if (lot == null)
                {
                    lot = new Lot(data);
                    lot.CompletedLot += CompleteALot;
                    LotQueue.Add(lot);
                    SECS_GEM.Kcc.ReportLot(KccHost.LotReady, lot);
                }
                else
                {
                    lot.UpdateHostData(data);
                }
            }
            RemoteCommandLog.Debug($"LOT DATA:{data.LotID} {data.Quantity} {data.Recipe}");
            return HCACKValule.Acknowledge;
        }
        private readonly object HostLotLock = new object();
        /// <summary> Host 批次命令。完成後由批號流程上報同編號的事件</summary>
        private HCACKValule HostLotCommand(int command, string lotid)
        {
            HCACKValule HCAck;
            lock (HostLotLock)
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
                        || LotQueue.Any(o => o.LotState.Equals(LotState.IN_ACCESS) && o.RemainingAmount > 0)
                        || LotQueue.First(o => o.LotState.Equals(LotState.NOT_ACCESSED)) != lot
                        || !IsRecipeReady(lot))
                        return HCACKValule.CantPerform;
                    LoadUnLoadPLC.StartCommand = true;
                    StartALot();
                    return HCACKValule.Acknowledge;
                case KccHost.LotEnd when started:
                    StopFeeding(lot);
                    lot.ProductEnd();
                    return HCACKValule.Acknowledge;
                case KccHost.LotAbort when started:
                    RemoveLot(lot);
                    return HCACKValule.Acknowledge;
                case KccHost.LotPause when started:
                    return Stop();
                case KccHost.LotResume when started:
                    return Start();
                default://狀態不符，或沒有移動載具的功能
                    return HCACKValule.CantPerform;
            }
        }

        #endregion "LotManager"
        #region WCFcallback
        /// <summary> 關於資料蒐集的Ack</summary>
        void IGPServiceCallback.SearchACT(string StationNo, MeasuringPoint Point, string Value)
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
        void IGPServiceCallback.StatusBack(string PLCInfo, bool val)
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
                            List<Tuple<MeasuringPoint, String>> Tmp = JsonConvert.DeserializeObject<List<Tuple<MeasuringPoint, String>>>(CompressString.GZipDecompressString(await GPPLCGate.GPServiceClient.Initial3_NewAsync(PLCInfo)));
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
