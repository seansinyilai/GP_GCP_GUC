using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GP_GCP_GUC.View
{
    /// <summary>
    /// OvenSlotMap.xaml 的互動邏輯
    /// </summary>
    public partial class OvenSlotMap : UserControl
    {
        public OvenSlotMap()
        {
            InitializeComponent();
        }
    }

    /// <summary> 一組 30 格的縮圖，每列 10 格，與下方的格子對齊。有板為綠色長條、空位為灰色短條、未知為黃點</summary>
    public class OvenSlotGrid : FrameworkElement
    {
        private static readonly Brush Empty = Frozen(184, 201, 220);
        private static readonly Brush Board = Frozen(0, 119, 97);
        private static readonly Brush Unknown = Frozen(221, 165, 78);

        public static readonly DependencyProperty StatesProperty = DependencyProperty.Register(
            nameof(States), typeof(IReadOnlyList<OvenSlot>), typeof(OvenSlotGrid),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public IReadOnlyList<OvenSlot> States
        {
            get => (IReadOnlyList<OvenSlot>)GetValue(StatesProperty);
            set => SetValue(StatesProperty, value);
        }

        private static Brush Frozen(byte red, byte green, byte blue)
        {
            var brush = new SolidColorBrush(Color.FromRgb(red, green, blue));
            brush.Freeze();
            return brush;
        }

        protected override void OnRender(DrawingContext dc)
        {
            double dx = ActualWidth / 10, dy = ActualHeight / 3;
            if (States == null || dx < 1 || dy < 1)
                return;
            for (int i = 0; i < States.Count; i++)
            {
                double x = i % 10 * dx, y = i / 10 * dy;
                if (States[i] == OvenSlot.Unknown)
                {
                    dc.DrawEllipse(Unknown, null, new Point(x + dx / 2, y + dy / 2), dx * .26, dx * .26);
                    continue;
                }
                bool board = States[i] == OvenSlot.Board;
                double height = dy * (board ? .82 : .42);
                dc.DrawRoundedRectangle(board ? Board : Empty, null, new Rect(x + dx * .1, y + (dy - height) / 2, dx * .8, height), 1, 1);
            }
        }
    }
}
