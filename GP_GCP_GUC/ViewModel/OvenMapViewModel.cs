using GPCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace GP_GCP_GUC
{
    /// <summary> 隧道爐格位圖：上方是每 30 格一組的縮圖，下方是選取那一組的格子，右側是選取格子的資料。一頁最多 300 格</summary>
    public class OvenMapViewModel : NotifyObject
    {
        private const int SectionSize = 30;
        private const int PageSize = 300;

        public OvenPositionTracker Tracker { get; }
        private int index, page, capacity;

        public IReadOnlyList<Section> Sections { get; private set; }
        public IReadOnlyList<Cell> Cells { get; private set; }

        #region "選取的格子"
        public int Number => index + 1;
        public OvenSlot State => Tracker.Slots[index];
        public string StateKey => StateKeyOf(State);
        /// <summary> 距末格步數</summary>
        public int Remaining => capacity - Number;
        public double Progress => capacity == 1 ? 1 : (double)index / (capacity - 1);
        public string EntryTime => Format(Tracker.EntryTime(index));
        public string ChangeTime => Format(Tracker.ChangeTime(index));
        #endregion

        #region "分頁"
        public bool HasPages => capacity > PageSize;
        public string PageRange => $"{page + 1}–{Math.Min(page + PageSize, capacity)}";
        public RelayCommand Previous { get; }
        public RelayCommand Next { get; }
        #endregion

        public OvenMapViewModel(OvenPositionTracker tracker)
        {
            Tracker = tracker;
            Previous = new RelayCommand(o => Rebuild(page - PageSize), o => page > 0);
            Next = new RelayCommand(o => Rebuild(page + PageSize), o => page + PageSize < capacity);
            tracker.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(tracker.Slots))
                    Refresh();
            };
            Rebuild(0);
        }

        private static string Format(DateTime? time) => time?.ToString("MM/dd HH:mm:ss", CultureInfo.InvariantCulture) ?? LivePoint.NoValue;
        private static string StateKeyOf(OvenSlot state) => $"OvenSlot{state}";

        private void Refresh()
        {
            if (capacity != Tracker.Slots.Count)
            {
                Rebuild(0);
                return;
            }
            foreach (Section section in Sections)
                section.Refresh();
            foreach (Cell cell in Cells)
                cell.Refresh();
            NotifyDetail();
        }

        private void Rebuild(int first)
        {
            page = first;
            capacity = Tracker.Slots.Count;
            Sections = Enumerable.Range(0, (Math.Min(capacity - page, PageSize) + SectionSize - 1) / SectionSize)
                .Select(o => new Section(this, page + o * SectionSize)).ToArray();
            Notify(nameof(Sections));
            Notify(nameof(HasPages));
            Notify(nameof(PageRange));
            Select(page, true);
        }

        private void Select(int position, bool rebuild = false)
        {
            bool changed = rebuild || index / SectionSize != position / SectionSize;
            index = position;
            if (changed)
            {
                int first = position / SectionSize * SectionSize;
                Cells = Enumerable.Range(first, Math.Min(SectionSize, capacity - first)).Select(o => new Cell(this, o)).ToArray();
                Notify(nameof(Cells));
                foreach (Section section in Sections)
                    section.NotifySelected();
            }
            else
                foreach (Cell cell in Cells)
                    cell.NotifySelected();
            Notify(nameof(Number));
            Notify(nameof(Remaining));
            Notify(nameof(Progress));
            NotifyDetail();
        }

        private void NotifyDetail()
        {
            Notify(nameof(State));
            Notify(nameof(StateKey));
            Notify(nameof(EntryTime));
            Notify(nameof(ChangeTime));
        }

        /// <summary> 一組 30 格的縮圖</summary>
        public class Section : NotifyObject
        {
            private readonly OvenMapViewModel Map;
            private readonly int Start;
            public string Range { get; }
            public OvenSlot[] States { get; private set; }
            public int BoardCount => States.Count(o => o == OvenSlot.Board);
            public int EmptyCount => States.Count(o => o == OvenSlot.Empty);
            public int UnknownCount => States.Count(o => o == OvenSlot.Unknown);
            public bool Selected => Map.index >= Start && Map.index < Start + SectionSize;
            public RelayCommand Select { get; }

            public Section(OvenMapViewModel map, int start)
            {
                Map = map;
                Start = start;
                Range = $"{start + 1}–{Math.Min(map.capacity, start + SectionSize)}";
                Select = new RelayCommand(o => map.Select(start), o => true);
                States = Read();
            }

            private OvenSlot[] Read() => Map.Tracker.Slots.Skip(Start).Take(SectionSize).ToArray();

            public void NotifySelected() => Notify(nameof(Selected));

            public void Refresh()
            {
                OvenSlot[] states = Read();
                if (states.SequenceEqual(States))
                    return;
                States = states;
                Notify(nameof(States));
                Notify(nameof(BoardCount));
                Notify(nameof(EmptyCount));
                Notify(nameof(UnknownCount));
            }
        }

        /// <summary> 一格</summary>
        public class Cell : NotifyObject
        {
            private readonly OvenMapViewModel Map;
            private readonly int Position;
            public int Number => Position + 1;
            public OvenSlot State => Map.Tracker.Slots[Position];
            public string StateKey => StateKeyOf(State);
            public string EntryTime => Format(Map.Tracker.EntryTime(Position));
            public string ChangeTime => Format(Map.Tracker.ChangeTime(Position));
            public bool Selected => Map.index == Position;
            public RelayCommand Select { get; }

            public Cell(OvenMapViewModel map, int position)
            {
                Map = map;
                Position = position;
                Select = new RelayCommand(o => map.Select(position), o => true);
            }

            public void NotifySelected() => Notify(nameof(Selected));

            public void Refresh()
            {
                Notify(nameof(State));
                Notify(nameof(StateKey));
                Notify(nameof(EntryTime));
                Notify(nameof(ChangeTime));
            }
        }
    }
}
