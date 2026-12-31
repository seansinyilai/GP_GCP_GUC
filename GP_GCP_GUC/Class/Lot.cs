using MongodbConnect;
using MongodbConnect.DataClass;
using Serilog;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

namespace GP_GCP_GUC
{
    /// <summary> 生產資料紀錄</summary>
    public class Lot : MongodbDataBaseClass, IFindFilterInterface, INotifyPropertyChanged
    {
        /// <summary> 建立時間</summary>
        public DateTime TimeSpan { get; set; }
        /// <summary> 批開始生產時間</summary>
        public DateTime StartTimeSpan { get; set; }
        /// <summary> 批結束生產時間</summary>
        public DateTime EndTimeSpan { get; set; }
        /// <summary> 料號</summary>
        private string _PartID;
        /// <summary> 批號</summary>
        private string _LotID;
        /// <summary> 數量</summary>
        public int _Amount;
        /// <summary> 料號</summary>
        public string PartID
        {
            get { return this._PartID; }
            //set
            //{
            //    this._PartId = value;
            //    NotifyPropertyChanged();
            //}
        }
        /// <summary> 批號</summary>
        public string LotID
        {
            get { return this._LotID; }
            private set { this._LotID = value; }//唯讀屬性不會存進資料庫
        }
        /// <summary> 數量</summary>
        public int Amount
        {
            get { return this._Amount; }
            private set
            {
                this._Amount = value;
                NotifyPropertyChanged();
                NotifyPropertyChanged(nameof(RemainingAmount));
            }
        }
        /// <summary> 已生產數量</summary>
        public int ProducedAmount
        {
            get { return this.Substrates.Count; }
        }
        /// <summary> 剩餘數量</summary>
        public int RemainingAmount
        {
            get { return Amount - ProducedAmount; }
        }
        ///// <summary> 完成生產數量</summary>
        //public int CompleteAmount
        //{
        //    get { return this.Substrates.Where(s => ); }
        //}
        private LotState _LotState;
        /// <summary> Lot目前狀態</summary>
        public LotState LotState
        {
            get
            {
                return _LotState;
            }
            private set
            {
                _LotState = value;
                NotifyPropertyChanged();
            }
        }
        private ObservableCollection<Substrate> _Substrates;
        public ObservableCollection<Substrate> Substrates
        {
            get
            {
                return _Substrates;
            }
            private set
            {
                _Substrates = value;
            }
        }
        /// <summary> Host 下發的批次資料；操作員自行輸入的批號為 null</summary>
        [BsonIgnore]
        public HostLotData HostData { get; private set; }
        private bool _IsPaused;
        /// <summary> 生產途中已停止進板，且已上報暫停</summary>
        [BsonIgnore]
        public bool IsPaused
        {
            get { return _IsPaused; }
            set
            {
                _IsPaused = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 生產資料紀錄</summary>
        [Obsolete("use only for design mode", true)]
        public Lot()
        {
            TimeSpan = DateTime.Now;
            LotState = LotState.NOT_ACCESSED;
            _LotID = string.Empty;
            _PartID = string.Empty;
            _Amount = 0;
            _Substrates = new ObservableCollection<Substrate>();
            _Substrates.CollectionChanged += (e, s) =>
            {
                NotifyPropertyChanged(nameof(ProducedAmount));
                NotifyPropertyChanged(nameof(RemainingAmount));
            };
        }
        /// <summary> 生產資料紀錄</summary>
        public Lot(string lotid, int Amount)
        {
            TimeSpan = DateTime.Now;
            LotState = LotState.NOT_ACCESSED;
            _LotID = lotid;
            _PartID = string.Empty;
            _Amount = Amount;
            _Substrates = new ObservableCollection<Substrate>();
            _Substrates.CollectionChanged += (e, s) =>
            {
                NotifyPropertyChanged(nameof(ProducedAmount));
                NotifyPropertyChanged(nameof(RemainingAmount));
            };
        }
        /// <summary> Host 下發的批號</summary>
        public Lot(HostLotData data) : this(data.LotID, data.Quantity)
        {
            HostData = data;
        }
        /// <summary>
        /// Host 再次下發同一批的資料。整批下發時以新的資料取代；逐片下發時累加，沒有給數量時以收到的產品數為準。
        /// 新資料沒有指定配方時保留原本的
        /// </summary>
        public void UpdateHostData(HostLotData data)
        {
            if (HostData != null && data.Recipe.Length == 0)
                data.Recipe = HostData.Recipe;
            if (HostData != null && !data.IsWholeLot)
            {
                data.JobIDs = HostData.JobIDs.Union(data.JobIDs).ToList();
                foreach (var field in HostData.Fields.Where(o => !data.Fields.ContainsKey(o.Key)))
                    data.Fields.Add(field.Key, field.Value);
            }
            HostData = data;
            NotifyPropertyChanged(nameof(HostData));
            Amount = data.IsWholeLot ? data.Quantity : Math.Max(Amount, Math.Max(data.Quantity, data.JobIDs.Count));
        }
        /// <summary> 增加一片生產</summary>
        public void AddSubstrate(Substrate s)
        {
            Substrates.Add(s);
            s.LotId = LotID;
            Save();
        }
        /// <summary> 確認是否批生產完成</summary>
        public void EndSubstrate(Substrate s)
        {
            if (Substrates.Last().Equals(s) && RemainingAmount.Equals(0))
            {
                COMPLETEDLOT();
            }
        }
        /// <summary> 開始批號生產 </summary>
        public void ProductStart()
        {
            STARTLOT();
        }
        /// <summary> 結束批號生產（Host 要求結束）</summary>
        public void ProductEnd()
        {
            COMPLETEDLOT();
        }
        /// <summary> 生產中的批號被中止或移除，記錄為已停止，否則資料庫會一直是生產中</summary>
        public void ProductAbort()
        {
            LotState = LotState.STOPPED;
            EndTimeSpan = DateTime.Now;
            Save();
        }
        /// <summary> 開始批號 </summary>
        /// <param name="lotid">批號</param>
        private void STARTLOT()
        {
            LotState = LotState.IN_ACCESS;
            StartTimeSpan = DateTime.Now;
            EndTimeSpan = DateTime.Now;//防呆
            KccHost.Current?.ReportLot(KccHost.LotStart, this);
            Save();
        }
        /// <summary> 結束批號 </summary>
        /// <param name="lotid">批號</param>
        private void COMPLETEDLOT()
        {
            LotState = LotState.COMPLETE;
            EndTimeSpan = DateTime.Now;
            KccHost.Current?.ReportLot(KccHost.LotEnd, this);
            CompletedLot?.Invoke(LotID);
            Save();
        }

        /// <summary> 將目前內容排入背景存檔</summary>
        private void Save()
        {
            if (Id == ObjectId.Empty)
                Id = ObjectId.GenerateNewId();//每次都存同一筆
            Lot copy = (Lot)MemberwiseClone();//存檔時批號可能已改變，先取下目前內容
            copy._Substrates = new ObservableCollection<Substrate>(_Substrates);
            BackgroundSave.Run(() =>
            {
                //不用 DBConnect.UpdateData：第一次存檔失敗時它不會回報，之後也只更新不新增，整批資料會遺失
                DBConnect.GetDatabase(DBConnect.CreateClient(), "GCP_GUC").GetCollection<MongodbDataBaseClass>("LotProduct")
                    .ReplaceOne(o => o.Id == copy.Id, copy, new ReplaceOptions { IsUpsert = true });
            });
        }

        /// <summary> 批號完成時的通知（批號）。委派無法存進資料庫，沒有排除會整筆存檔失敗</summary>
        [BsonIgnore]
        public Action<string> CompletedLot;
        public bool FindfilterSort<T>(T filter)
        {
            throw new NotImplementedException();
        }

        public object Sortby<T>(T filter)
        {
            return TimeSpan;
        }
        #region PropertyChangedEventHandler
        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion PropertyChangedEventHandler
    }
    /// <summary> 在背景依序存檔。批號在鎖內存檔，資料庫沒有回應時不可擋住停止進板</summary>
    internal static class BackgroundSave
    {
        private static readonly object Lock = new object();
        private static Task Queue = Task.CompletedTask;

        /// <summary> 等待目前排入的資料存完，逾時回傳 false</summary>
        public static async Task<bool> WaitAsync(TimeSpan timeout)
        {
            Task queue;
            lock (Lock)
            {
                queue = Queue;
            }
            return await Task.WhenAny(queue, Task.Delay(timeout)) == queue;
        }

        public static void Run(Action save)
        {
            lock (Lock)
            {
                Queue = Queue.ContinueWith(o =>
                {
                    try
                    {
                        save();
                    }
                    catch (Exception e)
                    {
                        Log.Logger.Error(e, "生產資料存檔失敗");
                    }
                }, TaskScheduler.Default);
            }
        }
    }
    /// <summary> LotState</summary>
    public enum LotState
    {
        NOT_ACCESSED = 0,
        IN_ACCESS = 1,
        COMPLETE = 2,
        STOPPED = 3
    }
}
