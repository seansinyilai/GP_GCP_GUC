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
using GPSecsGem.Secs;
using QGACTIVEXLib;
using QSACTIVEXLib;
using Serilog;

namespace GP_GCP_GUC
{
    #region "Event 事件 參數宣告們"
    /// <summary> TerminalMessageArgs</summary>
    public class TerminalMessageArgs : EventArgs
    {
        /// <summary> TerminalMessageArgs</summary>
        public TerminalMessageArgs(string message)
        {
            _Message = message;
        }
        /// <summary> _Message</summary>
        private readonly string _Message;
        /// <summary> Message</summary>
        public string Message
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
        public DeletePPCommandArgs(string P)
        {
            _ProcessProgram = P;
        }
        /// <summary> 刪除的PP Name</summary>
        private readonly string _ProcessProgram;
        /// <summary> 刪除的PP Name</summary>
        public string ProcessProgram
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
        public ECChangeArgs(string eCID, string value)
        {
            _ECID = eCID;
            _Value = value;
        }
        /// <summary> ECID</summary>
        private readonly string _ECID;
        /// <summary> ECID</summary>
        public string ECID
        {
            get { return _ECID; }
        }
        /// <summary> Value</summary>
        private readonly string _Value;
        /// <summary> Value</summary>
        public string Value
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
        private readonly string _CarrierID;
        /// <summary> CarrierID</summary>
        public string CarrierID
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
    /// <summary> 設備 ID 設定（存於 MongoDB GCP_GUC / SYS / EquipmentID）；類別名稱沿用舊版，現場已填的資料才讀得到</summary>
    public class S1F3Setting
    {
        /// <summary> 設備 ID，即 KCC 的 EQPID</summary>
        public string EquipmentID { get; set; } = string.Empty;
    }
    public class GUCJSECS : GP_GEM
    {
        #region "GUCJSECS 目前除了基底外使用的變數 再想辦法拿掉"
        /// <summary>
        /// 前一個Download的PP
        /// </summary>
        private string LastDownloadPPID;
        #endregion "GUCJSECS 目前除了基底外使用的變數 再想辦法拿掉"
        #region "SECS條件初始化區"
        /// <summary> 使用在Coater的GEM</summary>
        public GUCJSECS(SECSParameter SECSParameter) : base(SECSParameter)
        {
            string equipmentId = LoadEquipmentId();
            if (equipmentId.Length > 0)
                EQPID = equipmentId;
            Kcc = new KccHost(this);
        }
        /// <summary> KCC 主機命令與事件</summary>
        public KccHost Kcc { get; }
        #endregion "SECS條件初始化區"
        #region "設備 ID（EQPID）"
        /// <summary> 設備 ID 參數名稱（MongoDB GCP_GUC / SYS）</summary>
        private const string EquipmentIdParameterName = "EquipmentID";

        /// <summary>
        /// 讀取設備 ID 設定，作為 KCC 訊息的 EQPID（最長 30 字）；空白時套件改送 MDLN。
        /// 尚未設定時在資料庫建立空白項目，方便現場填寫
        /// </summary>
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
                Log.Logger.Warning($"設備ID 設定讀取失敗，EQPID 改用 MDLN：{e.Message}");
                return string.Empty;
            }
        }
        #endregion "設備 ID（EQPID）"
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
                    return Kcc.Handle(RemoteCommand) ?? new RemoteCommandResponse(HCACKValule.CmdNotExist);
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
            // RawData 已由套件轉成 KCC 格式，回覆碼為 ASCII，不可用位元組位置判斷
            if (S == 7 && F == 4)//S7F4 Not Formatted Process Program Data（非 KCC 訊息，維持標準格式）
            {
                byte[] Tmp = RawData as byte[];
                Tmp[2] = (byte)(InsertDownloadedRecipe(LastDownloadPPID) ? 0 : 1);
            }
            else if (S == 7 && F == 24)//S7F24 Formatted Process Program Data
            {
                RawData = SaveDownloadedRecipes(RawData);
            }
            else if (S == 7 && F == 34)//S7F34 建立配方檔回覆
            {
                RawData = SaveCreatedRecipe(RawData);
            }
            else if (S == 2 && F == 16)//S2F16 New Equipment Constant Acknoledge
            {
                if (IsText(DecodeBody(RawData), "0"))
                    OnRaiseECChangeEndEvent(new ECChangeEndArgs(SystemBytes));
            }
            AxQSWrapper.SendSECSIIMessage(S, F, W_Bit, ref SystemBytes, RawData);
        }
        /// <summary> KCC 配方回覆：成功</summary>
        private const string RecipeOK = "1";
        /// <summary> KCC 配方回覆：失敗</summary>
        private const string RecipeNG = "2";
        /// <summary>
        /// S7F24 配方下載回覆（可能一次多筆）。
        /// 套件已收下的每一筆配方都存進程式；存不進去的改回覆失敗，任何一筆失敗則整體失敗
        /// </summary>
        private object SaveDownloadedRecipes(object RawData)
        {
            SecsItem body = DecodeBody(RawData);
            if (body == null || body.Format != SecsFormat.List || body.Count != 2)
                return RawData;
            bool allSaved = IsText(body[0], RecipeOK);
            var recipes = new List<SecsItem>();
            foreach (SecsItem recipe in body[1].Items)
            {
                //RESULT 固定在最後一項；規格 v1.0 每筆 7 項，v0.9 為 4 項
                List<SecsItem> fields = recipe.Items.ToList();
                bool saved = IsText(fields.Last(), RecipeOK) && InsertDownloadedRecipe(fields[1].GetString().Trim());
                allSaved &= saved;
                fields[fields.Count - 1] = SecsItem.A(saved ? RecipeOK : RecipeNG);
                recipes.Add(SecsItem.L(fields));
            }
            return SecsItem.L(SecsItem.A(allSaved ? RecipeOK : RecipeNG), SecsItem.L(recipes)).ToBytes();
        }
        /// <summary> S7F34 建立配方回覆。套件已建立的配方存進程式；存不進去則改回覆失敗</summary>
        private object SaveCreatedRecipe(object RawData)
        {
            SecsItem body = DecodeBody(RawData);
            if (body == null || body.Format != SecsFormat.List || body.Count != 4 || !IsText(body[3], RecipeOK))
                return RawData;
            if (InsertDownloadedRecipe(body[2].GetString().Trim()))
                return RawData;
            return SecsItem.L(body[0], body[1], body[2], SecsItem.A(RecipeNG)).ToBytes();
        }
        /// <summary> 把套件寫入 ProcessJob 的配方檔存進程式；發生例外時視為失敗，確保 Host 仍收到回覆</summary>
        private bool InsertDownloadedRecipe(string PPID)
        {
            try
            {
                StreamReaderIni A = new StreamReaderIni($"C:\\ITRIinit\\ProcessJob\\{PPID}.pjb");
                return OnRaisInsertPPCommandEvent(new InsertPPCommandArgs(new PPBase<ProcessProgram>(PPID, new ProcessProgram(A))));
            }
            catch (Exception e)
            {
                Log.Logger.Error(e, $"Host 下載的配方 {PPID} 存入失敗");
                return false;
            }
        }
        /// <summary> 解析 SECS-II 內容；沒有內容時為 null</summary>
        private static SecsItem DecodeBody(object RawData)
        {
            return RawData is byte[] raw && raw.Length > 0 ? SecsItem.DecodeBody(raw) : null;
        }
        /// <summary> 是否為指定內容的 ASCII 項目</summary>
        private static bool IsText(SecsItem item, string text)
        {
            return item != null && item.Format == SecsFormat.ASCII && item.GetString().Trim() == text;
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
