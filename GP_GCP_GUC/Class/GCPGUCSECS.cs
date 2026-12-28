using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GP_SECS_GEM.E87;
using GP_SECS_GEM.E40;
using GP_SECS_GEM.E39;
using GP_SECS_GEM.E90;
using GP_SECS_GEM.E94;
using GPCore.ProcessProgram;
using GP_SECS_GEM;
using GPCore;
using QGACTIVEXLib;
using QSACTIVEXLib;
using Serilog;
using System.Reflection;
using System.Runtime.InteropServices;

namespace GP_GCP_GUC
{
    #region "Event 事件 參數宣告們"
    /// <summary> TerminalMessageArgs</summary>
    public class TerminalMessageArgs : EventArgs
    {
        /// <summary> TerminalMessageArgs</summary>
        public TerminalMessageArgs(String message)
        {
            _Message = message;
        }
        /// <summary> _Message</summary>
        private readonly String _Message;
        /// <summary> Message</summary>
        public String Message
        {
            get { return _Message; }
        }
    }
    /// <summary> InsertPPCommandArgs</summary>
    public class InsertPPCommandArgs : EventArgs
    {
        /// <summary> InsertPPCommandArgs</summary>
        public InsertPPCommandArgs(PPBase<ProcessProgram> P)
        {
            _ProcessProgram = P;
        }
        /// <summary> 加入的PP</summary>
        private readonly PPBase<ProcessProgram> _ProcessProgram;
        /// <summary> 加入的PP</summary>
        public PPBase<ProcessProgram> ProcessProgram
        {
            get { return _ProcessProgram; }
        }
    }
    /// <summary> DeletePPCommandArgs</summary>
    public class DeletePPCommandArgs : EventArgs
    {
        /// <summary> DeletePPCommandArgs</summary>
        public DeletePPCommandArgs(String P)
        {
            _ProcessProgram = P;
        }
        /// <summary> 刪除的PP Name</summary>
        private readonly String _ProcessProgram;
        /// <summary> 刪除的PP Name</summary>
        public String ProcessProgram
        {
            get { return _ProcessProgram; }
        }
    }
    /// <summary> Start</summary>
    public class StartCommandArgs : EventArgs
    {
        /// <summary> StartArgs</summary>
        public StartCommandArgs()
        {
        }
    }

    /// <summary> ECChange訊號結束 </summary>
    public class ECChangeEndArgs : EventArgs
    {
        public int SystemBytes;
        /// <summary> ECChange訊號結束</summary>
        public ECChangeEndArgs(int S)
        {
            SystemBytes = S;
        }
    }
    /// <summary> ECChange</summary>
    public class ECChangeArgs : EventArgs
    {
        /// <summary> ECChange</summary>
        public ECChangeArgs(String eCID, String value)
        {
            _ECID = eCID;
            _Value = value;
        }
        /// <summary> ECID</summary>
        private readonly String _ECID;
        /// <summary> ECID</summary>
        public String ECID
        {
            get { return _ECID; }
        }
        /// <summary> Value</summary>
        private readonly String _Value;
        /// <summary> Value</summary>
        public String Value
        {
            get { return _Value; }
        }
    }
    /// <summary> CancelCarrier</summary>
    public class CancelCarrierCommandArgs : EventArgs
    {
        /// <summary> CancelCarrier</summary>
        public CancelCarrierCommandArgs(CarrierE87CarrierActionReq CarrierE87Commamd)
        {
            try
            {
                _PortID = CarrierE87Commamd.PTN;
                _CarrierID = CarrierE87Commamd.CARRIERID;
            }
            catch (Exception)
            { }
        }
        /// <summary> PortID</summary>
        private readonly int _PortID;
        /// <summary> PortID</summary>
        public int PortID
        {
            get { return _PortID; }
        }
        /// <summary> CarrierID</summary>
        private readonly String _CarrierID;
        /// <summary> CarrierID</summary>
        public String CarrierID
        {
            get { return _CarrierID; }
        }
    }
    /// <summary> CancelCarrierAtPort</summary>
    public class CancelCarrierAtPortCommandArgs : EventArgs
    {
        /// <summary> CancelCarrierAtPort</summary>
        public CancelCarrierAtPortCommandArgs(CarrierE87CarrierActionReq CarrierE87Commamd)
        {
            try
            {
                _PortID = CarrierE87Commamd.PTN;
            }
            catch (Exception)
            { }
        }
        /// <summary> PortID</summary>
        private readonly int _PortID;
        /// <summary> PortID</summary>
        public int PortID
        {
            get { return _PortID; }
        }
    }
    /// <summary> ProceedWithCarrier </summary>
    public class ProceedWithCarrierCommandArgs : EventArgs
    {
        /// <summary> ProceedWithCarrier</summary>
        public ProceedWithCarrierCommandArgs(CarrierE87CarrierActionReq CarrierE87Commamd)
        {
            try
            {
                PortID = CarrierE87Commamd.PTN;
                CarrierID = CarrierE87Commamd.CARRIERID;
                ContentMap = new List<Tuple<string, string>>();
                SlotMap = new List<SlotMap>();
                CarrierE87Commamd.E87CommandParameters.ForEach(
                    o =>
                    {
                        switch (o.CATTRID.ObjectData.ToString())
                        {
                            case "Capacity":
                                if (o.CATTRDATA.ObjectData is int[] capacity)
                                    Capacity = capacity[0];
                                else
                                    Capacity = 0;
                                break;
                            case "SubstrateCount":
                                if (o.CATTRDATA.ObjectData is int[] substrateCount)
                                    SubstrateCount = substrateCount[0];
                                else
                                    SubstrateCount = 0;
                                break;
                            case "Usage":
                                Usage = o.CATTRDATA.ObjectData.ToString();
                                break;
                            case "ContentMap":
                                if (o.CATTRDATA is SECSMessageBranches S)
                                {
                                    S.SECSMessageObjects.ForEach(
                                        contentMapList => {
                                            if (contentMapList is SECSMessageBranches contentMap)
                                            {
                                                ContentMap.Add(Tuple.Create(
                                                    contentMap.SECSMessageObjects[0].ObjectData.ToString(),
                                                    contentMap.SECSMessageObjects[1].ObjectData.ToString()
                                                    )
                                                    );
                                            }
                                        }
                                        );
                                }
                                break;
                            case "SlotMap":
                                if (o.CATTRDATA is SECSMessageBranches slotMapList)
                                {
                                    slotMapList.SECSMessageObjects.ForEach(
                                        slotMap => {
                                            if (slotMap.ObjectData is int[] slotTmp)
                                                SlotMap.Add((SlotMap)slotTmp[0]);
                                        }
                                        );
                                }
                                break;
                        }

                    }
                    );
            }
            catch (Exception)
            { }
        }
        /// <summary> PortID</summary>
        public int PortID { get; private set; }
        /// <summary> _CarrierID</summary>
        public string CarrierID { get; private set; }
        /// <summary> Capacity</summary>
        public int Capacity { get; private set; }
        /// <summary> SubstrateCount</summary>
        public int SubstrateCount { get; private set; }
        /// <summary> Usage</summary>
        public string Usage { get; private set; }
        /// <summary> ContentMap</summary>
        public List<Tuple<string, string>> ContentMap { get; private set; }
        /// <summary> SlotMap</summary>
        public List<SlotMap> SlotMap { get; private set; }
    }
    /// <summary> CarrierReCreate</summary>
    public class CarrierReCreateCommandArgs : EventArgs
    {
        /// <summary> CarrierReCreate</summary>
        public CarrierReCreateCommandArgs(CarrierE87CarrierActionReq CarrierE87Commamd)
        {
            try
            {
                _PortID = CarrierE87Commamd.PTN;
            }
            catch (Exception)
            { }
        }
        /// <summary> PortID</summary>
        private readonly int _PortID;
        /// <summary> PortID</summary>
        public int PortID
        {
            get { return _PortID; }
        }
    }
    #endregion "Event 事件 參數宣告們"
    public class GUCJSECS : GP_GEM
    {
        #region "GUCJSECS 目前除了基底外使用的變數 再想辦法拿掉"
        /// <summary>
        /// 前一個Download的PP
        /// </summary>
        private String LastDownloadPPID;
        #endregion "GUCJSECS 目前除了基底外使用的變數 再想辦法拿掉"
        #region "SECS條件初始化區"
        /// <summary> 使用在Coater的GEM</summary>
        public GUCJSECS(SECSParameter SECSParameter) : base(SECSParameter)
        {
            EquipmentId = LoadEquipmentId();
            HookReceivedMessagePreprocess();
        }
        #endregion "SECS條件初始化區"
        #region "S1F3 擴充格式（L,2 <A 設備ID> <L,n SVID>）與 ASCII SVID 轉 U4"
        /// <summary> 設備 ID 參數名稱（MongoDB GCP_GUC / SYS）</summary>
        private const string EquipmentIdParameterName = "EquipmentID";
        /// <summary> S1F3 擴充格式要比對的設備 ID；空字串表示尚未設定，不檢查</summary>
        public string EquipmentId { get; private set; }
        /// <summary> GP_GEM 原本的收訊處理方法（private，交給 QuickGEM 處理）</summary>
        private MethodInfo _BaseQSEventMethod;
        /// <summary> GP_GEM 原本的收訊處理方法的 EVENT_ID 參數型別（GP_SECS_GEM 內嵌的型別）</summary>
        private Type _BaseEventIdType;

        /// <summary> 讀取設備 ID 設定；尚未設定時在資料庫建立空白項目，方便現場填寫</summary>
        private static string LoadEquipmentId()
        {
            try
            {
                S1F3Setting setting = ParameterSet<S1F3Setting>.GetParameter("GCP_GUC", "GCP_GUC", "SYS", EquipmentIdParameterName) ?? new S1F3Setting();
                if (string.IsNullOrWhiteSpace(setting.EquipmentID))
                {
                    setting.EquipmentID = string.Empty;
                    ParameterSet<S1F3Setting>.SaveParameter(setting, "GCP_GUC", "GCP_GUC", "SYS", EquipmentIdParameterName);
                }
                return setting.EquipmentID.Trim();
            }
            catch (Exception e)
            {
                Log.Logger.Warning($"S1F3 設備ID 設定讀取失敗，略過設備ID 檢查：{e.Message}");
                return string.Empty;
            }
        }

        /// <summary>
        /// 把 GP_GEM 掛在 QuickSECS QSEvent 上的收訊處理換成 OnQSEventPreprocess，
        /// 先把擴充格式的 S1F3 轉成標準格式，再交回原本的處理流程。
        /// 任何一步失敗都維持原本的掛法，不影響 SECS 通訊。
        /// </summary>
        private void HookReceivedMessagePreprocess()
        {
            try
            {
                Assembly secsAssembly = typeof(GP_GEM).Assembly;
                _BaseQSEventMethod = typeof(GP_GEM).GetMethod("AxQSWrapper_QSEvent", BindingFlags.Instance | BindingFlags.NonPublic);
                Type handlerType = secsAssembly.GetType("QSACTIVEXLib._IQSWrapperEvents_QSEventEventHandler");
                Type eventSourceType = secsAssembly.GetType("QSACTIVEXLib._IQSWrapperEvents_Event");
                if (_BaseQSEventMethod == null || handlerType == null || eventSourceType == null)
                {
                    Log.Logger.Warning("S1F3 擴充格式未啟用：找不到 GP_GEM 的收訊處理方法");
                    return;
                }
                _BaseEventIdType = _BaseQSEventMethod.GetParameters()[1].ParameterType;

                // 先把兩個委派都建好，確定都能建立才動事件
                Delegate baseHandler = Delegate.CreateDelegate(handlerType, this, _BaseQSEventMethod);
                MethodInfo preprocess = typeof(GUCJSECS).GetMethod(nameof(OnQSEventPreprocess), BindingFlags.Instance | BindingFlags.NonPublic);
                Delegate newHandler = Delegate.CreateDelegate(handlerType, this, preprocess);

                var qsEvent = new ComAwareEventInfo(eventSourceType, "QSEvent");
                qsEvent.RemoveEventHandler(AxQSWrapper, baseHandler);
                try
                {
                    qsEvent.AddEventHandler(AxQSWrapper, newHandler);
                }
                catch
                {
                    qsEvent.AddEventHandler(AxQSWrapper, baseHandler);
                    throw;
                }
                Log.Logger.Information($"S1F3 擴充格式已啟用，設備ID = \"{EquipmentId}\"");
            }
            catch (Exception e)
            {
                _BaseQSEventMethod = null;
                Log.Logger.Warning($"S1F3 擴充格式未啟用：{e}");
            }
        }

        /// <summary> QuickSECS 收發事件的前處理：轉換擴充格式的 S1F3，其餘原封不動交給 GP_GEM</summary>
        private void OnQSEventPreprocess(int lID, EVENT_ID EventID, int S, int F, int W_Bit, int SystemBytes, object RawData, object Head, string pEventText)
        {
            try
            {
                if (EventID == EVENT_ID.QS_EVENT_RECV_MSG && S == 1 && F == 3 && RawData is byte[] raw)
                {
                    S1F3ConvertResult result = S1F3Extension.Convert(raw);
                    if (result.HasEquipmentId)
                    {
                        if (!string.IsNullOrEmpty(EquipmentId) && !S1F3Extension.IsEquipmentIdMatch(result.EquipmentId, EquipmentId))
                        {
                            Log.Logger.Warning($"S1F3 設備ID 不符：收到 \"{result.EquipmentId}\"，本機設定 \"{EquipmentId}\"，回覆 S9F7");
                            SendS9F7(SystemBytes, Head);
                            return;
                        }
                        if (string.IsNullOrEmpty(EquipmentId))
                            Log.Logger.Warning($"S1F3 收到設備ID \"{result.EquipmentId}\"，但本機尚未設定 {EquipmentIdParameterName}，略過檢查");
                    }
                    if (result.Error != null)
                    {
                        // ASCII SVID 無法轉成 U4（不是數字），QuickGEM 無法處理，回 S9F7 Illegal Data
                        Log.Logger.Warning($"S1F3 {result.Error}，回覆 S9F7");
                        SendS9F7(SystemBytes, Head);
                        return;
                    }
                    if (result.Changed)
                        RawData = result.StandardBody;
                }
            }
            catch (Exception e)
            {
                Log.Logger.Warning($"S1F3 擴充格式轉換失敗，改用原始訊息：{e.Message}");
            }

            try
            {
                _BaseQSEventMethod.Invoke(this, new object[] { lID, Enum.ToObject(_BaseEventIdType, (int)EventID), S, F, W_Bit, SystemBytes, RawData, Head, pEventText });
            }
            catch (TargetInvocationException e)
            {
                Log.Logger.Error($"GP_GEM 收訊處理發生錯誤：{e.InnerException}");
            }
        }

        /// <summary> 回覆 S9F7 Illegal Data，內容為原訊息的 10 位元組表頭（MHEAD）</summary>
        private void SendS9F7(int SystemBytes, object Head)
        {
            object body = null;
            object mhead = Head;
            AxQSWrapper.DataItemOut(ref body, 10, SECSII_DATA_TYPE.BINARY_TYPE, ref mhead);
            AxQSWrapper.SendSECSIIMessage(9, 7, 0, ref SystemBytes, body);
        }
        #endregion "S1F3 擴充格式（L,2 <A 設備ID> <L,n SVID>）與 ASCII SVID 轉 U4"
        #region "覆寫基底函數區"
        /// <summary> When SECS driver receive Remote Command. </summary>
        public override RemoteCommandResponse RemoteCommandControl(RemoteCommand RemoteCommand)
        {
            HCACKValule HCACK = HCACKValule.Acknowledge;
            switch (RemoteCommand.RCMD)
            {
                case "PP_SELECT":
                    if (SelectPPCommand != null)
                        return SelectPPCommand.Invoke(RemoteCommand);
                    else
                        HCACK = HCACKValule.CmdNotExist;
                    break;
                case "LIGHT_ON":
                    if (LightONCommand != null)
                        return LightONCommand.Invoke(RemoteCommand);
                    else
                        HCACK = HCACKValule.CmdNotExist;
                    break;
                case "LIGHT_OFF":
                    if (LightOFFCommand != null)
                        return LightOFFCommand.Invoke(RemoteCommand);
                    else
                        HCACK = HCACKValule.CmdNotExist;
                    break;
                case "START":
                    if (StartCommand != null)
                        return StartCommand.Invoke(RemoteCommand);
                    else
                        HCACK = HCACKValule.CmdNotExist;
                    break;
                case "STOP":
                    if (StopCommand != null)
                        return StopCommand.Invoke(RemoteCommand);
                    else
                        HCACK = HCACKValule.CmdNotExist;
                    break;
                case "ADDLOT":
                    if (ADDLOTCommand != null)
                        return ADDLOTCommand.Invoke(RemoteCommand);
                    else
                        HCACK = HCACKValule.CmdNotExist;
                    break;
                case "REMOVELOT":
                    if (REMOVELOTCommand != null)
                        return REMOVELOTCommand.Invoke(RemoteCommand);
                    else
                        HCACK = HCACKValule.CmdNotExist;
                    break;
                case "WARM_UP":
                    if (WarmUpCommand != null)
                        return WarmUpCommand.Invoke(RemoteCommand);
                    else
                        HCACK = HCACKValule.CmdNotExist;
                    break;
                case "GO_LOCAL":
                    if (!AxQGWrapper.OnLineLocal().Equals(0))
                        HCACK = HCACKValule.CantPerform;
                    break;
                case "GO_REMOTE":
                    if (!AxQGWrapper.OnLineRemote().Equals(0))
                        HCACK = HCACKValule.CantPerform;
                    break;
                default:
                    HCACK = HCACKValule.CmdNotExist;
                    break;
            }
            return new RemoteCommandResponse(HCACK);
        }
        /// <summary> Host下達SelectPPCommand</summary>
        public Func<RemoteCommand, RemoteCommandResponse> SelectPPCommand;
        /// <summary> Host下達StartCommand</summary>
        public Func<RemoteCommand, RemoteCommandResponse> StartCommand;
        /// <summary> Host下達StopCommand</summary>
        public Func<RemoteCommand, RemoteCommandResponse> StopCommand;
        /// <summary> Host下達LightONCommand</summary>
        public Func<RemoteCommand, RemoteCommandResponse> LightONCommand;
        /// <summary> Host下達LightOFFCommand</summary>
        public Func<RemoteCommand, RemoteCommandResponse> LightOFFCommand;
        /// <summary> Host下達WarmUpCommand</summary>
        public Func<RemoteCommand, RemoteCommandResponse> WarmUpCommand;
        /// <summary> Host下達ADDLOTCommand</summary>
        public Func<RemoteCommand, RemoteCommandResponse> ADDLOTCommand;
        /// <summary> Host下達REMOVELOTCommand</summary>
        public Func<RemoteCommand, RemoteCommandResponse> REMOVELOTCommand;
        public override PortE87ChangeAccessAck PortE87ChangeAccessReq(PortE87ChangeAccess e87Commamd)
        {
            CAACK CAACK = PortE87ChangeAccessFunc?.Invoke(e87Commamd) ?? CAACK.CannotPerformNow;
            return new PortE87ChangeAccessAck(CAACK);
        }
        /// <summary> 
        /// Reported event to send encoded SECS message to remote side via additional component of SECS driver
        /// </summary>
        public override void GEM_QGEvent(int lID, int S, int F, int W_Bit, int SystemBytes, object RawData, int Length)
        {
            // S6F11 客戶格式：去掉 DATAID、CEID 改為 ASCII → L,2 <A CEID> <L,n 報告>
            if (S == 6 && F == 11 && RawData is byte[] s6f11)
            {
                byte[] converted = S6F11Extension.Convert(s6f11, out string s6f11Error);
                if (s6f11Error == null)
                    RawData = converted;
                else
                    Log.Logger.Warning($"S6F11 格式轉換失敗，以原格式送出：{s6f11Error}");
            }
            if (S == 7 && F == 4)//S7F24 Not Formatted Process Program Data
            {
                byte[] Tmp = RawData as byte[];
                //if (Tmp[2] == 0)
                //{
                StreamReaderIni A = new StreamReaderIni($"C:\\ITRIinit\\ProcessJob\\{LastDownloadPPID}.pjb");
                PPBase<ProcessProgram> t = new PPBase<ProcessProgram>(LastDownloadPPID, new ProcessProgram(A));
                if (!OnRaisInsertPPCommandEvent(new InsertPPCommandArgs(t)))
                {
                    Tmp[2] = 1;
                }
                else
                    Tmp[2] = 0;
                //    }
                //}
                AxQSWrapper.SendSECSIIMessage(S, F, W_Bit, ref SystemBytes, RawData);
            }
            else if (S == 7 && F == 24)//S7F24 Formatted Process Program Data
            {
                byte[] Tmp = RawData as byte[];
                if (Tmp[2] == 0)
                {
                    StreamReaderIni A = new StreamReaderIni($"C:\\ITRIinit\\ProcessJob\\{LastDownloadPPID}.pjb");
                PPBase<ProcessProgram> t = new PPBase<ProcessProgram>(LastDownloadPPID, new ProcessProgram(A));
                //OnRaisInsertPPCommandEvent(new InsertPPCommandArgs(t));
                if (!OnRaisInsertPPCommandEvent(new InsertPPCommandArgs(t)))
                {
                    Tmp[2] = 1;
                }
                else
                {
                    Tmp[2] = 0;
                }
                }
                AxQSWrapper.SendSECSIIMessage(S, F, W_Bit, ref SystemBytes, RawData);
            }
            else if (S == 2 && F == 16)//S2F16 New Equipment Constant Acknoledge
            {
                byte[] Tmp = RawData as byte[];
                if (Tmp[2] == 0)
                {
                    OnRaiseECChangeEndEvent(new ECChangeEndArgs(SystemBytes));
                }
                AxQSWrapper.SendSECSIIMessage(S, F, W_Bit, ref SystemBytes, RawData);
            }
            else
            {
                //ShowSECSIIMessage RawData
                AxQSWrapper.SendSECSIIMessage(S, F, W_Bit, ref SystemBytes, RawData);

            }

        }
        /// <summary> 
        /// Reported event to indicate that the specific process program is changed.
        /// </summary>
        public override void GEM_PPEvent(PP_TYPE MsgID, string PPID)
        {
            //int.TryParse(PPID.Substring(2), out int RecipeID);
            switch (MsgID)
            {
                //Group1
                case PP_TYPE.PP_DELETE://1 S7F17 若有多個PPID被刪除時，QuickGem會回報多次PP_DELETE
                    OnRaisDeletePPCommandEvent(new DeletePPCommandArgs(PPID));
                    break;
                case PP_TYPE.PP_UPLOAD://2 S7F5,S7F25 Process program is uploaded
                    break;
                case PP_TYPE.PP_DOWNLOAD://3 S7F3 Unformatted process program is downloaded
                    LastDownloadPPID = PPID;
                    break;
                case PP_TYPE.PP_DOWNLOAD_S7F23:
                    //GPCore.StreamReaderIni A = new GPCore.StreamReaderIni($"C:\\ITRIinit\\ProcessJob\\{PPID}.pjb");
                    LastDownloadPPID = PPID;
                    break;
                case PP_TYPE.PP_DELETE_END://9
                    break;
                //Group3
                case PP_TYPE.RECEIVE_NEW_EC:
                    OnRaiseECChangeEvent(new ECChangeArgs(PPID.Split(',')[0], PPID.Split(',')[1]));
                    break;
                    //Group5 S2F41 RemoteCommand
                    //執行起來有那麼一點困難
                    //case PP_TYPE.RECEIVE_S2F41_RCMD://73
                    //    break;
                    //case PP_TYPE.RECEIVE_S2F41_CPNAME://74
                    //    break;
                    //case PP_TYPE.RECEIVE_S2F41_CPVAL://75
                    //    break;
                    //case PP_TYPE.RECEIVE_S2F41_RCMD_END://76
                    //    break;
                    //case PP_TYPE.RECEIVE_S2F41_ERROR_RCMD://77
                    //    break;
            }
        }

        /// <summary> 
        /// Reported event to indicate the received terminal message from remote side
        /// </summary>
        public override void GEM_TerminalMsgReceive(string Message)
        {
            OnRaiseTerminalMessageEvent(new TerminalMessageArgs(Message));
        }
        #endregion "覆寫基底函數區"
        #region "EventCollection"
        /// <summary>
        /// 收到Terminal訊息
        /// </summary>
        /// <param name="sender"> 觸發的Object</param>
        /// <param name="Message"> 訊息本人</param>
        public delegate void TerminalMessageArgsHandler(object sender, TerminalMessageArgs Message);
        public event TerminalMessageArgsHandler TerminalMessageEvent;
        /// <summary> 收到新的Terminal委派</summary>
        protected void OnRaiseTerminalMessageEvent(TerminalMessageArgs e)
        {
            TerminalMessageEvent?.Invoke(this, e);
        }
        /// <summary>
        /// Host 下載 PP事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="InsertPPCommand"></param>
        public delegate bool InsertPPCommandArgsHandler(object sender, InsertPPCommandArgs InsertPPCommand);
        public event InsertPPCommandArgsHandler InsertPPEvent;
        /// <summary> Host 下載 PP事件</summary>
        protected bool OnRaisInsertPPCommandEvent(InsertPPCommandArgs e)
        {
            if (InsertPPEvent == null)
            {
                return true;
            }
            else
            {
                return InsertPPEvent.Invoke(this, e);
            }
        }
        /// <summary>
        /// Host 刪除 PP事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="DeletePPCommand"></param>
        public delegate void DeletePPCommandArgsHandler(object sender, DeletePPCommandArgs DeletePPCommand);
        public event DeletePPCommandArgsHandler DeletePPEvent;
        /// <summary>  Host 刪除 PP事件</summary>
        protected void OnRaisDeletePPCommandEvent(DeletePPCommandArgs e)
        {
            DeletePPEvent?.Invoke(this, e);
        }
        /// <summary>
        /// Host下達改變EC事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="ECChangeEndCommand"></param>
        public delegate void ECChangeEndArgsHandler(object sender, ECChangeEndArgs ECChangeEndCommand);
        public event ECChangeEndArgsHandler ECChangeEndEvent;
        /// <summary> Host下達改變EC事件</summary>
        protected void OnRaiseECChangeEndEvent(ECChangeEndArgs e)
        {
            ECChangeEndEvent?.Invoke(this, e);
        }

        /// <summary>
        /// Host下達改變EC事件(EC參數)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="ECChangeCommand"></param>
        public delegate void ECChangeArgsHandler(object sender, ECChangeArgs ECChangeCommand);
        public event ECChangeArgsHandler ECChangeEvent;
        /// <summary> 收到新的PPSelect委派</summary>
        protected void OnRaiseECChangeEvent(ECChangeArgs e)
        {
            ECChangeEvent?.Invoke(this, e);
        }
        #endregion "EventCollection"
        #region "E87補充"
        /// <summary>  When SECS driver receive Carrier Action. </summary>
        public override CarrierE87CarrierActionAck CarrierE87ActReq(CarrierE87CarrierActionReq CarrierE87Commamd)
        {
            CAACK CAACK = CAACK.InvalidCommand;
            switch (CarrierE87Commamd.CARRIERACTION)
            {
                case CarrierE87Services.CancelCarrier:
                    CAACK = CancelCarrierFunc?.Invoke(new CancelCarrierCommandArgs(CarrierE87Commamd)).Result ?? CAACK.InvalidCommand;
                    break;
                case CarrierE87Services.CancelCarrierAtPort:
                    CAACK = CancelCarrierAtPortFunc?.Invoke(new CancelCarrierAtPortCommandArgs(CarrierE87Commamd)).Result ?? CAACK.InvalidCommand;
                    break;
                case CarrierE87Services.CarrierReCreate:
                    CAACK = CarrierReCreateFunc?.Invoke(new CarrierReCreateCommandArgs(CarrierE87Commamd)) ?? CAACK.InvalidCommand;
                    break;
                case CarrierE87Services.ProceedWithCarrier:
                    CAACK = ProceedWithCarrierFunc?.Invoke(new ProceedWithCarrierCommandArgs(CarrierE87Commamd)) ?? CAACK.InvalidCommand;
                    break;
                default:
                    CAACK = CAACK.InvalidCommand;
                    break;
            }
            //CAACK = CAACK.Ok;
            return new CarrierE87CarrierActionAck(CAACK);
        }
        /// <summary> Host下達CancelCarrier事件</summary>
        public Func<CancelCarrierCommandArgs, Task<CAACK>> CancelCarrierFunc;
        /// <summary> Host下達CancelCarrierAtPort事件</summary>
        public Func<CancelCarrierAtPortCommandArgs, Task<CAACK>> CancelCarrierAtPortFunc;
        /// <summary> Host下達ProceedWithCarrier事件</summary>
        public Func<CarrierReCreateCommandArgs, CAACK> CarrierReCreateFunc;
        /// <summary> Host下達ProceedWithCarrier事件</summary>
        public Func<ProceedWithCarrierCommandArgs, CAACK> ProceedWithCarrierFunc;
        /// <summary> Host下達改變Loat Port Access的使用狀態</summary>
        public Func<PortE87ChangeAccess, CAACK> PortE87ChangeAccessFunc;

        #endregion "E87補充"
        #region "E40補充"
        /// <summary> S16F5 Process Job Command Request</summary>
        public override ProcessJobCmdAck Get_PRJob_CmdResp(ProcessJobCmdReq e40Commamd)
        {
            ProcessJobCmdAck P = null;
            switch (e40Commamd.PRCMDNAME)
            {
                case PRCMDNAME.ABORT:
                    P = ProcessJobCmdABORT?.Invoke(e40Commamd);
                    break;
                case PRCMDNAME.CANCEL:
                    P = ProcessJobCmdCANCEL?.Invoke(e40Commamd);
                    break;
                case PRCMDNAME.PAUSE:
                    P = ProcessJobCmdPAUSE?.Invoke(e40Commamd);
                    break;
                case PRCMDNAME.RESUME:
                    P = ProcessJobCmdRESUME?.Invoke(e40Commamd);
                    break;
                case PRCMDNAME.STARTPROCESS:
                    P = ProcessJobCmdSTART?.Invoke(e40Commamd);
                    break;
                case PRCMDNAME.STOP:
                    P = ProcessJobCmdSTOP?.Invoke(e40Commamd);
                    break;
            }
            if (P == null)
            {
                P = new ProcessJobCmdAck(e40Commamd.PRJOBID, false);
            }
            return P;
        }
        /// <summary> Host下達ProcessJob Cmd(ABORT)</summary>
        public Func<ProcessJobCmdReq, ProcessJobCmdAck> ProcessJobCmdABORT;
        /// <summary> Host下達ProcessJob Cmd(CANCEL)</summary>
        public Func<ProcessJobCmdReq, ProcessJobCmdAck> ProcessJobCmdCANCEL;
        /// <summary> Host下達ProcessJob Cmd(PAUSE)</summary>
        public Func<ProcessJobCmdReq, ProcessJobCmdAck> ProcessJobCmdPAUSE;
        /// <summary> Host下達ProcessJob Cmd(RESUME)</summary>
        public Func<ProcessJobCmdReq, ProcessJobCmdAck> ProcessJobCmdRESUME;
        /// <summary> Host下達ProcessJob Cmd(START)</summary>
        public Func<ProcessJobCmdReq, ProcessJobCmdAck> ProcessJobCmdSTART;
        /// <summary> Host下達ProcessJob Cmd(STOP)</summary>
        public Func<ProcessJobCmdReq, ProcessJobCmdAck> ProcessJobCmdSTOP;
        /// <summary> S16F11 PRJob_Create_Enh  </summary>
        public override PRJobCreateEnhAck Get_PRJob_Create_EnhAckResp(PRJobCreateEnhReq e40Commamd)
        {
            //return new PRJobCreateEnhAck(e40Commamd.PRJobSECSformat.PRJOBID, false);
            return PRJobCreateAction?.Invoke(e40Commamd);
        }
        /// <summary> Host下達Create PRJobCreate</summary>
        public Func<PRJobCreateEnhReq, PRJobCreateEnhAck> PRJobCreateAction;
        /// <summary> S16F15 PRJob_Multi_Create  </summary>
        public override PRJobMultiCreateAck Get_PRJob_MultiCreateAckResp(PRJobMultiCreateReq e40Commamd)
        {
            return PRJobMultiCreateAction?.Invoke(e40Commamd);
        }
        /// <summary> Host下達Create PRJob_Multi_Create</summary>
        public Func<PRJobMultiCreateReq, PRJobMultiCreateAck> PRJobMultiCreateAction;

        /// <summary> S16F17 PRJob_Dequeue </summary>
        public override PRJobDequeueAck Get_QSEventE40_PRJob_DequeueResp(PRJobDequeueReq e40Commamd)
        {
            PRJobDequeueAck result = new PRJobDequeueAck(e40Commamd.PRJOBIDs, true); ;
            e40Commamd.PRJOBIDs.ForEach(
                o => {
                    try
                    {
                        ProcessJob pr = SECSTool.GEM.SECSE39ObjectList.Find(obj => obj.Objid.Equals(o)) as ProcessJob;
                        if (pr != null)
                        {
                            pr.Destroy();
                        }
                        else
                        {
                            result.ACKA = false;
                        }
                    }
                    catch (Exception e)
                    {
                        result.ACKA = false;
                    }
                }
                );
            if (result.ACKA.Equals(false))
            {
                result.ERRCODEs.Add(ERRCODE.InvalidParameter);
            }
            return result;
        }
        #endregion "E40補充"
        #region "E39補充"
        /// <summary> S14F9 PRJob_Create_Enh  </summary>
        public override CreateObjAck GetCreateObjReqResp(CreateObjReq e39Commamd)
        {
            if (e39Commamd.OBJTYPE.Equals("ControlJob"))
            {
                return CreateControlJobAction?.Invoke(e39Commamd);
            }
            return new CreateObjAck(e39Commamd.OBJSPEC, 1);//0:ok ,1:Error
        }
        /// <summary> Host下達Create ControlJob</summary>
        public Func<CreateObjReq, CreateObjAck> CreateControlJobAction;
        #endregion "E39補充"
        #region "E90補充"
        /// <summary> S14F19 PRJob_Create_Enh  </summary>
        public override GenericServiceAck GenericServiceReq(GenericServiceReq e90Commamd)
        {
            if (e90Commamd.SVCNAME.ToUpper().Equals("PROCEEDWITHSUBSTRATE"))
            {
                return ProceedWithSubstrateAction?.Invoke(e90Commamd);
            }
            if (e90Commamd.SVCNAME.ToUpper().Equals("CANCELSUBSTRATE"))
            {
                return CancelSubstrateAction?.Invoke(e90Commamd);
            }
            return new GenericServiceAck(SVCACK.UnknownService);
        }
        /// <summary> Host下達Proceed With Substrate</summary>
        public Func<GenericServiceReq, GenericServiceAck> ProceedWithSubstrateAction;
        /// <summary> Host下達Cancel With Substrate</summary>
        public Func<GenericServiceReq, GenericServiceAck> CancelSubstrateAction;
        #endregion "E90補充"
        #region "E94補充"
        /// <summary> S16F27 Process Job Command Request</summary>
        public override E94ControlJobCommandAck E94ControlJobCommandAckReq(E94ControlJobCommand e94Commamd)
        {
            bool ACKA = false;
            switch (e94Commamd.CTLJOBCMD)
            {
                case CTLJOBCMD.Start:
                    ACKA = ControlJobCmdStart?.Invoke(e94Commamd) ?? false;
                    break;
                case CTLJOBCMD.Pause:
                    ACKA = ControlJobCmdPause?.Invoke(e94Commamd) ?? false;
                    break;
                case CTLJOBCMD.Resume:
                    ACKA = ControlJobCmdResume?.Invoke(e94Commamd) ?? false;
                    break;
                case CTLJOBCMD.Cancel:
                    ACKA = ControlJobCmdCancel?.Invoke(e94Commamd) ?? false;
                    break;
                case CTLJOBCMD.Deselect:
                    ACKA = ControlJobCmdDeselect?.Invoke(e94Commamd) ?? false;
                    break;
                case CTLJOBCMD.Stop:
                    ACKA = ControlJobCmdStop?.Invoke(e94Commamd) ?? false;
                    break;
                case CTLJOBCMD.Abort:
                    ACKA = ControlJobCmdAbort?.Invoke(e94Commamd) ?? false;
                    break;
                case CTLJOBCMD.HOQ:
                    ACKA = ControlJobCmdHOQ?.Invoke(e94Commamd) ?? false;
                    break;
            }

            return new E94ControlJobCommandAck(ACKA);
        }
        /// <summary> Host下達ControlJob Command(Start)</summary>
        public Func<E94ControlJobCommand, bool> ControlJobCmdStart;
        /// <summary> Host下達ControlJob Command(Pause)</summary>
        public Func<E94ControlJobCommand, bool> ControlJobCmdPause;
        /// <summary> Host下達ControlJob Command(Resume)</summary>
        public Func<E94ControlJobCommand, bool> ControlJobCmdResume;
        /// <summary> Host下達ControlJob Command(Cancel)</summary>
        public Func<E94ControlJobCommand, bool> ControlJobCmdCancel;
        /// <summary> Host下達ControlJob Command(Deselect)</summary>
        public Func<E94ControlJobCommand, bool> ControlJobCmdDeselect;
        /// <summary> Host下達ControlJob Command(Stop)</summary>
        public Func<E94ControlJobCommand, bool> ControlJobCmdStop;
        /// <summary> Host下達ControlJob Command(Abort)</summary>
        public Func<E94ControlJobCommand, bool> ControlJobCmdAbort;
        /// <summary> Host下達ControlJob Command(HOQ)</summary>
        public Func<E94ControlJobCommand, bool> ControlJobCmdHOQ;
        #endregion "E94補充"
    }
}
