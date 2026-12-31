using GP_SECS_GEM.E116;
using GPCore;
using GPCore.Alarm;
using GPCore.PLCConnect;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 基本的PLC資料蒐集基底</summary>
    public abstract class PLCStationBase : Equipment, INotifyPropertyChanged
    {
        /// <summary> 所處PLC名稱</summary>
        private readonly PLCStation _PLCStation;
        /// <summary> 所處PLC名稱</summary>
        public PLCStation PLCStation
        {
            get { return _PLCStation; }
        }

        /// <summary> 非公用的Client</summary>
        protected GPPLCGate GPServiceClien;

        /// <summary> 確認與PLC連線狀態</summary>
        private bool _PLCConnect;

        /// <summary> 確認與PLC連線狀態</summary>
        public bool PLCConnect
        {
            get { return _PLCConnect; }
            set
            {
                _PLCConnect = value;
                NotifyPropertyChanged();
                NotifyActiveAlarm();
            }
        }
        /// <summary> 目前機台Alarm情況</summary>
        public AlarmManager AlarmManager
        {
            private set;
            get;
        }
        /// <summary> 回饋警報狀態 </summary>
        public bool AlarmState
        {
            get
            {
                if (AlarmManager.DataCollection.Where(o => o.Down.Equals("1")).Count() > 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }

        /// <summary> 回饋警報狀態 </summary>
        public IEnumerable<string> AlarmList
        {
            get
            {
                return AlarmManager.DataCollection.Where(o => o.Down.Equals("1")).Select(o => o.ID);
            }
        }
        /// <summary> 發生中的警報點位。AlarmState 與 AlarmList 只篩選 2、3 開頭的 ALID，看不到目前的 4xxx 警報</summary>
        private readonly HashSet<string> ActiveAlarms = new HashSet<string>();
        /// <summary> 發生中的警報數；未連線時為 0，要顯示請用 ActiveAlarmText</summary>
        public int ActiveAlarmCount
        {
            get
            {
                lock (ActiveAlarms)
                {
                    return PLCConnect ? ActiveAlarms.Count : 0;
                }
            }
        }
        /// <summary> 有警報發生中</summary>
        public bool HasActiveAlarm => ActiveAlarmCount > 0;
        /// <summary> 發生中的警報數，未連線時無法得知</summary>
        public string ActiveAlarmText => PLCConnect ? ActiveAlarmCount.ToString() : "—";
        /// <summary> 警報發生（true）或解除（false），參數為 ALID</summary>
        public event Action<string, bool> AlarmChanged;
        /// <summary> 追蹤警報點位供畫面顯示。不用 ValChanged：排在前面的處理若丟出例外，後面的就不會執行</summary>
        protected void WatchAlarm(GPPLCValueInfo point)
        {
            point.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName != nameof(GPPLCValueInfo.Val))
                    return;
                bool active = point.Val == "1";
                bool changed;
                lock (ActiveAlarms)
                {
                    changed = active ? ActiveAlarms.Add(point.Description) : ActiveAlarms.Remove(point.Description);
                }
                if (!changed)
                    return;
                NotifyActiveAlarm();
                AlarmChanged?.Invoke(point.Description, active);
            };
        }
        private void NotifyActiveAlarm()
        {
            NotifyPropertyChanged(nameof(ActiveAlarmCount));
            NotifyPropertyChanged(nameof(HasActiveAlarm));
            NotifyPropertyChanged(nameof(ActiveAlarmText));
        }
        /// <summary> 與PLC連線心跳數值</summary>
        private bool _PLCConnectSignal;

        /// <summary> 與PLC連線心跳數值</summary>
        public bool PLCConnectSignal
        {
            get { return _PLCConnectSignal; }
            set
            {
                _PLCConnectSignal = value;
                NotifyPropertyChanged();
            }
        }

        /// <summary> 目前的 機器配方參數 </summary>
        public MachineRecord CurrentMachineRecord;
        /// <summary> 目前參數是否有異動 </summary>
        public bool MachineRecordRecord;
        /// <summary> GP PLC Info</summary>
        public List<GPPLCValueInfo> GPPLCInfoList { get; private set; }

        /// <summary>
        /// 取得PLC點位資料
        /// </summary>
        /// <param name="description">描述</param>
        /// <returns>點位</returns>
        public GPPLCValueInfo this[string description]
        {
            get {
                return GPPLCInfoList.Find(p => p.Description.Equals(description));
            }
        }
        /// <summary> 每個PLC內建一個任務排程器</summary>
        protected LimitedConcurrencyLevelTaskScheduler Lcts;
        //protected List<Task> tasks = new List<Task>();//其實對清單沒興趣
        protected TaskFactory Factory;
        //protected CancellationTokenSource cts = new CancellationTokenSource();//其實對取不取消動作沒控制
        /// <summary> 每個PLC內建一個任務排程器</summary>
        private void InitLctsp()
        {
            // Create a scheduler that uses two threads. 
            Lcts = new LimitedConcurrencyLevelTaskScheduler(2);
            //List<Task> tasks = new List<Task>();

            // Create a TaskFactory and pass it our custom scheduler. 
            Factory = new TaskFactory(Lcts);
            //CancellationTokenSource cts = new CancellationTokenSource();
        }
        /// <summary> 建構PLC標籤基底</summary>
        public PLCStationBase(GPPLCGate gPServiceClient, PLCStation pLCStation, int Eqpnum) : base(pLCStation.ToString(), "PLC", Eqpnum)
        {
            _PLCStation = pLCStation;
            GPServiceClien = gPServiceClient;
            //預設未連線
            PLCConnect = false;
            InitLctsp();//新增PLC排程器
            PLCConnectSignal = false;
            AlarmManager = new AlarmManager("GCP_GUC", "EqpAlarmManager", o => o.ID.StartsWith($"{Eqpnum + 1}"));
            GPPLCInfoList = new List<GPPLCValueInfo>();
        }

        /// <summary> 當有值變動需要處理時含SECS</summary>
        public abstract Task StationSearchACT(MeasuringPoint Point, string Value);
        #region PropertyChangedEventHandler
        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion PropertyChangedEventHandler
    }
}
