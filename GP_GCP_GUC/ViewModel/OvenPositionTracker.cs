using System;
using System.Collections.Generic;
using System.Linq;

namespace GP_GCP_GUC
{
    public enum OvenSlot
    {
        /// <summary> 位置未知</summary>
        Unknown,
        /// <summary> 空位</summary>
        Empty,
        /// <summary> 推算有板</summary>
        Board
    }

    /// <summary>
    /// 依主傳動步進訊號、爐內件數與總生產數量推算每一格有沒有板子。作法與 GSPC-6-GCP-75A 相同。
    /// PLC 沒有逐格的感測點，所以重新連線、件數對不上或更改格數後，位置一律回到未知，不從件數猜分布。
    /// 所有方法都在畫面執行緒呼叫
    /// </summary>
    public class OvenPositionTracker : NotifyObject
    {
        private OvenSlot[] slots;
        private (DateTime? EnteredAt, DateTime? ChangedAt)[] observations;
        private DateTime? pendingEntry;
        private bool? stepping;
        private bool armed, completedStep;
        private int? count, before;
        private long? total, totalBefore;
        private OvenSlot leaving;
        private int located;

        /// <summary> 每一格的狀態，第 0 個是入口</summary>
        public IReadOnlyList<OvenSlot> Slots => slots;
        /// <summary> 這格的板子推算入爐的時間，隨板子移動。空位與未知的格子沒有</summary>
        public DateTime? EntryTime(int index) => observations[index].EnteredAt;
        /// <summary> 這格最近一次定位的時間</summary>
        public DateTime? ChangeTime(int index) => observations[index].ChangedAt;
        /// <summary> 推算有板的格數，沒有爐內件數時為 null</summary>
        public int? Located => count == null ? null : (int?)located;
        /// <summary> 位置未知的板數，沒有爐內件數時為 null</summary>
        public int? Unlocated => count - located;
        /// <summary> 步進中</summary>
        public bool Moving => stepping == true;
        /// <summary> 步進狀態的文字名稱</summary>
        public string MovingKey => stepping == null ? "OvenStepUnknown" : stepping == true ? "OvenStepMoving" : "OvenStepStopped";

        public OvenPositionTracker(int capacity)
        {
            Resize(capacity);
        }

        public void Resize(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));
            slots = new OvenSlot[capacity];
            observations = new (DateTime?, DateTime?)[capacity];
            Reset(null);
        }

        /// <summary> 主傳動步進訊號，沒有值時為 null</summary>
        public void SampleStep(bool? moving, DateTime time)
        {
            if (stepping == moving)
                return;
            bool wasIdle = stepping == false;
            stepping = moving;
            Notify(nameof(Moving));
            Notify(nameof(MovingKey));
            if (moving == null)
            {
                count = null;
                Reset(null);
            }
            else if (moving.Value)
            {
                //已經在動作中才連線的，不計入這次不完整的步進
                armed = wasIdle && ValidCount;
                completedStep = false;
                pendingEntry = null;
                before = count;
                totalBefore = total;
                leaving = slots[slots.Length - 1];
            }
            else if (armed)
            {
                armed = false;
                completedStep = true;
                Array.Copy(slots, 0, slots, 1, slots.Length - 1);
                for (int i = slots.Length - 1; i > 0; i--)
                    observations[i] = slots[i] == OvenSlot.Unknown ? default : (observations[i - 1].EnteredAt, (DateTime?)time);
                observations[0] = default;
                ReconcileEntry(time);
                pendingEntry = null;
            }
        }

        /// <summary> 爐內件數，沒有值時為 null</summary>
        public void SampleCount(int? value, DateTime time)
        {
            int? last = count;
            count = value >= 0 ? value : null;
            if (!ValidCount || last == null || last > slots.Length)
                Reset(time);
            else if (last == count)
                return;
            else if (armed)
            {
                //件數可能比步進完成先更新，先記住時間，等判定入口有板才採用
                if (count == before + 1)
                    pendingEntry = pendingEntry ?? time;
                Notify(nameof(Unlocated));
            }
            else if (completedStep)
                ReconcileEntry(time);
            else
            {
                //兩次步進之間只差一片，才能判斷是入口或出口
                if (count == last + 1 && slots[0] != OvenSlot.Board && stepping == false)
                    SetSlot(0, OvenSlot.Board, time);
                else if (count == last - 1 && slots[slots.Length - 1] != OvenSlot.Empty)
                    SetSlot(slots.Length - 1, OvenSlot.Empty, time);
                else
                {
                    Reset(time);
                    return;
                }
                Refresh(time);
            }
        }

        /// <summary> 總生產數量，沒有值時為 null</summary>
        public void SampleTotal(long? value, DateTime time)
        {
            long? prior = total;
            total = value >= 0 ? value : null;
            if (total == null || total < prior)
                totalBefore = null;
            if (completedStep && total != prior)
                ReconcileEntry(time);
        }

        private bool ValidCount => count >= 0 && count <= slots.Length;

        /// <summary> 件數與總數可能先後到達，同一次步進重新判斷入口，不再移動第二次</summary>
        private void ReconcileEntry(DateTime time)
        {
            int? change = count - before;
            long? output = total - totalBefore;
            if (!ValidCount || change < -1 || change > 1 || output > 1)
            {
                Reset(time);
                return;
            }
            OvenSlot entry = OvenSlot.Unknown;
            if (change == 1)
                entry = OvenSlot.Board;
            else if (change == -1 || change == 0 && leaving == OvenSlot.Empty)
                entry = OvenSlot.Empty;
            else if (change == 0 && output == 1)//同一次步進有一片出爐，件數持平，表示也進了一片
                entry = OvenSlot.Board;
            SetSlot(0, entry, time);
            Refresh(time);
        }

        private void SetSlot(int index, OvenSlot state, DateTime? time)
        {
            //同一次步進的另一筆計數較晚到時，不把入爐時間往後挪
            if (slots[index] == state && observations[index].ChangedAt.HasValue)
                return;
            slots[index] = state;
            if (state == OvenSlot.Unknown)
                observations[index] = default;
            else
                observations[index] = (state == OvenSlot.Board ? pendingEntry ?? time : null, time);
        }

        private void ClearSlots()
        {
            Array.Clear(slots, 0, slots.Length);
            Array.Clear(observations, 0, observations.Length);
        }

        private void Reset(DateTime? time)
        {
            armed = completedStep = false;
            pendingEntry = null;
            ClearSlots();
            Refresh(time);
        }

        private void Refresh(DateTime? time)
        {
            located = slots.Count(o => o == OvenSlot.Board);
            if (!ValidCount || located > count || slots.Count(o => o != OvenSlot.Empty) < count)
            {
                ClearSlots();
                located = 0;
            }
            if (count == located)//板子都已定位，其餘的格子就是空位
                for (int i = 0; i < slots.Length; i++)
                    if (slots[i] == OvenSlot.Unknown)
                        SetSlot(i, OvenSlot.Empty, time);
            Notify(nameof(Slots));
            Notify(nameof(Located));
            Notify(nameof(Unlocated));
        }
    }
}
