using GP_SECS_GEM;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> Host 下發的批次資料</summary>
    public class HostLotData
    {
        /// <summary> 批號</summary>
        public string LotID { get; set; }
        /// <summary> 指定的配方，空白表示沒有指定</summary>
        public string Recipe { get; set; }
        /// <summary> 數量</summary>
        public int Quantity { get; set; }
        /// <summary> 是否為整批的資料；逐片下發時為 false</summary>
        public bool IsWholeLot { get; set; }
        /// <summary> 產品序號</summary>
        public List<string> JobIDs { get; set; } = new List<string>();
        /// <summary> 上報批次事件時帶回的欄位（欄位名稱、內容）</summary>
        public Dictionary<string, string> Fields { get; set; } = new Dictionary<string, string>();
    }

    /// <summary>
    /// KCC 主機命令與事件。格式由 GP_SECS_GEM.KCC 處理，這裡只解析參數、決定接受或拒絕，並填入事件內容。
    /// 實際動作由 GCPGUCClass 提供；機台做不到的命令一律回覆無法執行
    /// </summary>
    public class KccHost
    {
        #region "編號"
        public const int ModeChange = 5114;
        public const int StatusChange = 5115;
        public const int UserLogin = 5150;
        public const int LotReady = 5300;
        public const int LotStart = 5301;
        public const int LotEnd = 5302;
        public const int LotCancel = 5303;
        public const int LotAbort = 5304;
        public const int LotPause = 5305;
        public const int LotResume = 5306;
        /// <summary> 名稱為 S6F51 的事件，套件會改送該訊息</summary>
        private const int RecipeVerify = 6051;
        #endregion "編號"

        /// <summary> 目前使用中的物件，供 PLC、批號、配方類別上報</summary>
        public static KccHost Current { get; private set; }

        /// <summary> 操作員呼叫（等級、代號、內容）</summary>
        public Func<int, string, string, HCACKValule> OperatorCall;
        /// <summary> 批次命令（命令、批號）</summary>
        public Func<int, string, HCACKValule> LotCommand;
        /// <summary> 收到批次資料</summary>
        public Func<HostLotData, HCACKValule> LotReceived;
        /// <summary> 需要顯示給操作員的訊息</summary>
        public Action<string> Notify;

        private readonly GP_GEM GEM;
        private readonly object Lock = new object();
        private Task Queue = Task.CompletedTask;

        public KccHost(GP_GEM gem)
        {
            GEM = gem;
            GEM.EQP_STATUS = Stop;//PLC 狀態送達前不可報待機
            Current = this;
        }

        #region "主機命令"
        /// <summary> 處理 KCC 命令；不是 KCC 命令時為 null</summary>
        public RemoteCommandResponse Handle(RemoteCommand command)
        {
            try
            {
                return Execute(command);
            }
            catch (Exception e)//沒有回覆會讓 Host 逾時
            {
                Log.Logger.Error(e, $"KCC 命令 {command.RCMD} 執行失敗");
                return Reply(HCACKValule.CantPerform);
            }
        }

        private RemoteCommandResponse Execute(RemoteCommand command)
        {
            switch (command.RCMD)
            {
                case "101":
                    //等級不明時不可當成一般訊息，否則該停止進板卻沒停
                    if (!int.TryParse(Value(command, "OPCALL_LEVEL"), out int level) || level < 1 || level > 3)
                        return Reply(HCACKValule.ParameterInvalid);
                    return Reply(OperatorCall?.Invoke(level, Value(command, "OPCALLID"), Value(command, "MESSAGE")));
                case "5301":
                case "5302":
                case "5303":
                case "5304":
                case "5305":
                case "5306":
                case "5307":
                    string lotid = Value(command, "LOTID");
                    return Reply(lotid.Length == 0 ? HCACKValule.ParameterInvalid : LotCommand?.Invoke(int.Parse(command.RCMD), lotid));
                case "S2F53"://沒有模式切換訊號，只接受與目前相同的模式
                    bool sameMode = Value(command, "EQP_MODE") == GEM.EQP_MODE && Value(command, "MIDDLEPORTMODE") == GEM.MIDDLEPORTMODE;
                    if (sameMode)
                        Post(() => Send(ModeChange));
                    return Reply(sameMode ? HCACKValule.Acknowledge : HCACKValule.CantPerform);
                case "S2F55"://狀態由 PLC 決定，主機不能指定
                    return Reply(Value(command, "EQP_STATUS") == GEM.EQP_STATUS ? HCACKValule.Acknowledge : HCACKValule.CantPerform);
                case "S3F101":
                    return Reply(ReceiveCarrier(command));
                case "S3F103":
                    return Reply(ReceiveJob(command));
                case "S6F52":
                    if (Value(command, "RESULT") == "2")
                        Notify?.Invoke($"Host 不接受配方變更 / Recipe change rejected: {Value(command, "PPID")} {Value(command, "TEXT")}");
                    return Reply(HCACKValule.Acknowledge);
                default:
                    return null;
            }
        }

        private HCACKValule? ReceiveCarrier(RemoteCommand command)
        {
            HostLotData data = NewLot(command);
            data.IsWholeLot = true;
            List<SECSMessageBranches> jobs = Rows(command, "JOBLIST");
            //產品清單：0 LOTID、1 LOTTYPE、6 JOBID
            data.JobIDs = jobs.Select(row => Cell(row, 6)).Where(id => id.Length > 0).Distinct().ToList();
            if (data.Quantity <= 0)
                data.Quantity = jobs.Count;
            foreach (string name in new[] { "PORTID", "PORT_TYPE", "CARRIERID", "CARRTYPE", "PROCESSOPERATIONNAME", "PRODUCTSPECNAME", "PRODUCTIONTYPE",
                "SLOTMAP", "LAYER_PATH", "WORKORDER", "CARRIERLOADINGSEQUENCE" })
                data.Fields[name] = Value(command, name);
            data.Fields["JUDGE"] = Value(command, "LOTJUDGE");
            data.Fields["CARRIER_QTY"] = Value(command, "QTY");
            data.Fields["LOTTYPE"] = jobs.Select(row => Cell(row, 1)).FirstOrDefault() ?? string.Empty;
            return Accept(data);
        }

        private HCACKValule? ReceiveJob(RemoteCommand command)
        {
            HostLotData data = NewLot(command);
            string jobid = Value(command, "JOBID");
            if (jobid.Length == 0)
                return HCACKValule.ParameterInvalid;
            data.JobIDs.Add(jobid);
            data.Quantity = Math.Max(data.Quantity, 1);
            return Accept(data);
        }

        private static HostLotData NewLot(RemoteCommand command)
        {
            int.TryParse(Value(command, "QTY"), out int quantity);
            return new HostLotData() { LotID = Value(command, "LOTID"), Recipe = Value(command, "PPID"), Quantity = quantity };
        }

        private HCACKValule? Accept(HostLotData data)
        {
            if (data.LotID.Length == 0 || data.Quantity <= 0)
                return HCACKValule.ParameterInvalid;
            return LotReceived?.Invoke(data);
        }

        private static RemoteCommandResponse Reply(HCACKValule? result)
        {
            return new RemoteCommandResponse(result ?? HCACKValule.CantPerform);
        }

        /// <summary> 參數內容，沒有時為空字串</summary>
        private static string Value(RemoteCommand command, string name)
        {
            return Text(command.RemoteCommandParameter.FirstOrDefault(p => Text(p.CPNAME) == name)?.CPVAL);
        }

        private static List<SECSMessageBranches> Rows(RemoteCommand command, string name)
        {
            var list = command.RemoteCommandParameter.FirstOrDefault(p => Text(p.CPNAME) == name)?.CPVAL as SECSMessageBranches;
            return list?.SECSMessageObjects.OfType<SECSMessageBranches>().ToList() ?? new List<SECSMessageBranches>();
        }

        private static string Cell(SECSMessageBranches row, int index)
        {
            return index < row.SECSMessageObjects.Count ? Text(row.SECSMessageObjects[index]) : string.Empty;
        }

        private static string Text(SECSMObject item)
        {
            return item == null || item is SECSMessageBranches ? string.Empty : (item.ObjectData as string)?.Trim() ?? string.Empty;
        }
        #endregion "主機命令"

        #region "設備狀態"
        private const string PM = "1";
        private const string BM = "2";
        private const string Stop = "3";
        private const string Idle = "4";
        private const string Run = "5";

        private readonly List<Tuple<int, DateTime>> SeriousAlarms = new List<Tuple<int, DateTime>>();
        private bool StatusReported;

        /// <summary> 記錄作用中的嚴重警報，供故障時填入原因</summary>
        public void Alarm(string alid, bool raised)
        {
            if (!int.TryParse(alid, out int id) || !KccDefinitions.IsSerious(id))
                return;
            lock (SeriousAlarms)
            {
                SeriousAlarms.RemoveAll(o => o.Item1 == id);
                if (raised)
                    SeriousAlarms.Add(Tuple.Create(id, DateTime.Now));
            }
        }

        /// <summary> PLC 製程狀態改變</summary>
        public void ProcessState(GCPGUCProcessState state)
        {
            string next = StatusOf(state);
            if (next == null)
                return;
            DateTime time = DateTime.Now;
            Post(() =>
            {
                if (next == BM)
                    Thread.Sleep(1000);//警報點位可能比狀態晚送達
                List<string> path = Path(GEM.EQP_STATUS, next, !StatusReported);
                StatusReported = true;
                foreach (string status in path)
                {
                    GEM.STATUSCODE = status == BM ? Cause(time) : string.Empty;
                    GEM.EQP_STATUS = status;
                    Send(StatusChange);
                }
            });
        }

        /// <summary> PLC 狀態對應的設備狀態；未定義的值為 null，維持原狀態</summary>
        public static string StatusOf(GCPGUCProcessState state)
        {
            switch (state)
            {
                case GCPGUCProcessState.INIT:
                    return Stop;
                case GCPGUCProcessState.IDLE:
                case GCPGUCProcessState.READY:
                case GCPGUCProcessState.FINISHED:
                    return Idle;
                case GCPGUCProcessState.EXECUTING:
                    return Run;
                case GCPGUCProcessState.MAINTENANCE:
                    return PM;
                case GCPGUCProcessState.ERROR:
                    return BM;
                default:
                    return null;
            }
        }

        /// <summary>
        /// 依客戶的狀態切換表列出要依序上報的狀態：保養的前後都要經過停止，故障恢復後先待機再運轉，停止中不會變成故障。
        /// 啟動後第一次讀到的狀態直接上報
        /// </summary>
        public static List<string> Path(string current, string next, bool first = false)
        {
            if (current == next || (!first && current == Stop && next == BM))
                return new List<string>();
            if (!first && next != Stop && current != Stop && (current == PM || next == PM))
                return next == BM ? new List<string>() { Stop } : new List<string>() { Stop, next };
            if (!first && current == BM && next == Run)
                return new List<string>() { Idle, Run };
            return new List<string>() { next };
        }

        /// <summary> 停機前 10 秒起最早發生的嚴重警報；沒有時取最近一筆</summary>
        private string Cause(DateTime time)
        {
            lock (SeriousAlarms)
            {
                Tuple<int, DateTime> alarm = SeriousAlarms.FirstOrDefault(o => o.Item2 >= time.AddSeconds(-10)) ?? SeriousAlarms.LastOrDefault();
                return alarm?.Item1.ToString() ?? string.Empty;
            }
        }
        #endregion "設備狀態"

        #region "事件"
        /// <summary> 操作員登入。工號不符合欄位限制時送空白，避免留下前一人的工號</summary>
        public void Login(string id)
        {
            //工號與事件一起排隊，避免送出前被下一次登入或登出改掉
            Post(() =>
            {
                SetOperator(id);
                Send(UserLogin);
            });
        }

        /// <summary> 操作員登出</summary>
        public void Logout()
        {
            Post(() => SetOperator(string.Empty));
        }

        private void SetOperator(string id)
        {
            GEM.OPERATORID = id != null && Encoding.UTF8.GetByteCount(id) <= 30 && !id.Any(char.IsControl) ? id : string.Empty;
        }

        /// <summary> 目前使用的配方已改變</summary>
        public void RecipeSelected(string name)
        {
            GEM.PPID = name;
        }

        /// <summary> 操作員修改配方並存檔，送 Host 確認。配方內容由套件讀取配方檔</summary>
        public void RecipeChanged(string name)
        {
            Post(() => Send(RecipeVerify, new Dictionary<string, string>() { { "PPID", name } }));
        }

        /// <summary> 批次事件。操作員自行輸入的批號 Host 沒有資料，不上報</summary>
        public void ReportLot(int ceid, Lot lot)
        {
            if (lot.HostData == null)
                return;
            //先取值，送出時批號可能已改變
            var values = new Dictionary<string, string>(lot.HostData.Fields)
            {
                ["LOTID"] = lot.LotID,
                ["PPID"] = lot.HostData.Recipe,
                ["LOTTOTALCOUNT"] = lot.Amount.ToString(),
                //沒有板件訊號時片數不會增加，不可報 0 片
                ["PROCESS_QTY"] = lot.ProducedAmount > 0 ? lot.ProducedAmount.ToString() : string.Empty
            };
            Post(() => Send(ceid, values));
        }

        /// <summary> 填入事件的 DV 後送出，沒有資料的欄位送空白，避免帶到前一批的內容</summary>
        private void Send(int ceid, Dictionary<string, string> values = null)
        {
            foreach (KeyValuePair<string, int> variable in KccDefinitions.VariablesOf(ceid))
            {
                string text = null;
                values?.TryGetValue(variable.Key, out text);
                object data = text ?? string.Empty;
                int update = GEM.AxQGWrapper.UpdateSV(variable.Value, ref data);
                if (update != 0)
                    Log.Logger.Warning($"KCC 事件 {ceid} 的 {variable.Key} 無法更新, Code = {update}");
            }
            int result = GEM.AxQGWrapper.EventReportSend(ceid);
            if (result != 0)
                Log.Logger.Warning($"KCC 事件 {ceid} 未送出, Code = {result}");
        }

        /// <summary> 依序上報。稍後才送，讓套件先送出命令的回覆</summary>
        private void Post(Action action)
        {
            lock (Lock)
            {
                Queue = Queue.ContinueWith(o =>
                {
                    try
                    {
                        Thread.Sleep(300);
                        action();
                    }
                    catch (Exception e)
                    {
                        Log.Logger.Error(e, "KCC 上報失敗");
                    }
                }, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);
            }
        }
        #endregion "事件"
    }
}
