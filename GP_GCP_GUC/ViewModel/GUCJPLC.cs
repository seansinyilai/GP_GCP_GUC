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
        public String MachineStatus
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
        ///// <summary> 點燈狀態</summary>
        //public GPPLCValueInfo LampState
        //{
        //    get
        //    {
        //        return GPPLCInfoList.Find(o => o.Point.Equals(GUCStatusPoint.D8601.ToString()));
        //    }
        //}

        /// <summary> 點燈啟動</summary>
        public GPPLCValueInfo LightOn
        {
            get
            {
                //var A = GPPLCInfoList.Find(o => o.Description.Equals("LightOn"));
                return GPPLCInfoList.Find(o => o.Description.Equals("LightOn"));
            }
        }
        /// <summary> 點燈關閉</summary>
        //public String LightOff
        //{
        //    get
        //    {
        //        if (LightOn.Val.Equals("1"))
        //            return "0";
        //        else
        //            return "1";
        //    }
        //}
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
        private void InitAlarmSetting(Type TEnum)
        {
            List<String> AlarmArray = new List<string>();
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
                //if (P.ProcessProgramName == null) { P.ProcessProgramName = String.Empty; }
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
                    SECSTool.GEM.AxQGWrapper.UpdateSV(42, P.ProcessProgramName);//update配方名稱
                    //ProcessProgram = P;
                    //OvenState = OvenState.Ready;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            );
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
                    ex.ToString();
                }
            });
        }

        #endregion callback部分
    }
}
