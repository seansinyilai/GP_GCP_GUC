using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace GP_GCP_GUC.View
{
    /// <summary> 主頁烤箱卡片的即時溫度分布，DataContext 為 GCPPLC。未連線時不顯示舊值</summary>
    public partial class OvenTemperatureChart : UserControl
    {
        private readonly LinearAxis Zone;
        private readonly LinearAxis Temperature;
        private readonly LineSeries SV;
        private readonly LineSeries PV;
        private GCPPLC Oven;
        private int Queued;

        public OvenTemperatureChart()
        {
            InitializeComponent();
            var model = new PlotModel
            {
                DefaultFont = "Segoe UI",
                DefaultFontSize = 13,
                TextColor = OxyColor.Parse("#576C83"),
                Padding = new OxyThickness(0),
                PlotMargins = new OxyThickness(36, 8, 2, 22),
                PlotAreaBorderThickness = new OxyThickness(0)
            };
            Zone = new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Minimum = 0.5,
                MajorStep = 1,
                TickStyle = OxyPlot.Axes.TickStyle.None,
                AxisTickToLabelDistance = 2
            };
            Temperature = new LinearAxis
            {
                Position = AxisPosition.Left,
                TickStyle = OxyPlot.Axes.TickStyle.None,
                AxisTickToLabelDistance = 4,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.Parse("#E1E9F2")
            };
            var blue = OxyColor.Parse("#1565C0");
            var orange = OxyColor.Parse("#C4510C");
            SV = new LineSeries
            {
                Color = blue,
                LineStyle = LineStyle.Dash,
                StrokeThickness = 1.9,
                MarkerType = MarkerType.Square,
                MarkerFill = OxyColors.White,
                MarkerStroke = blue,
                MarkerSize = 3.7,
                MarkerStrokeThickness = 1.6
            };
            PV = new LineSeries
            {
                Color = orange,
                StrokeThickness = 2,
                MarkerType = MarkerType.Circle,
                MarkerFill = orange,
                MarkerSize = 2.7
            };
            model.Axes.Add(Zone);
            model.Axes.Add(Temperature);
            model.Series.Add(SV);
            model.Series.Add(PV);
            Chart.Model = model;
            Loaded += (s, e) => Observe();
            Unloaded += (s, e) => Observe();
            DataContextChanged += (s, e) => Observe();
        }

        private void Observe()
        {
            GCPPLC next = IsLoaded ? DataContext as GCPPLC : null;
            if (Oven == next)
                return;
            if (Oven != null)
            {
                Oven.PropertyChanged -= Changed;
                Oven.TempControllers.ForEach(o => o.PropertyChanged -= Changed);
            }
            Oven = next;
            if (Oven != null)
            {
                Oven.PropertyChanged += Changed;
                Oven.TempControllers.ForEach(o => o.PropertyChanged += Changed);
            }
            RefreshChart();
        }

        /// <summary> 由 PLC 的執行緒呼叫，同一輪收到多個點位只排一次更新</summary>
        private void Changed(object sender, PropertyChangedEventArgs e)
        {
            if (sender == Oven && e.PropertyName != nameof(GCPPLC.PLCConnect))
                return;
            if (Interlocked.Exchange(ref Queued, 1) != 0)
                return;
            Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
            {
                Interlocked.Exchange(ref Queued, 0);
                RefreshChart();
            }));
        }

        private void RefreshChart()
        {
            SV.Points.Clear();
            PV.Points.Clear();
            double low = double.PositiveInfinity;
            double high = double.NegativeInfinity;
            void add(LineSeries series, int zone, string text)
            {
                if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                {
                    series.Points.Add(DataPoint.Undefined);
                    return;
                }
                series.Points.Add(new DataPoint(zone, value));
                low = Math.Min(low, value);
                high = Math.Max(high, value);
            }
            if (Oven != null)
                Zone.Maximum = Oven.TempControllers.Count + 0.5;
            if (Oven?.PLCConnect ?? false)
            {
                for (int i = 0; i < Oven.TempControllers.Count; i++)
                {
                    add(SV, i + 1, Oven.TempControllers[i].TargTempValue);
                    add(PV, i + 1, Oven.TempControllers[i].TemperaturePVValue);
                }
            }
            bool hasData = low <= high;
            NoData.Visibility = hasData ? Visibility.Collapsed : Visibility.Visible;
            Values.Visibility = hasData ? Visibility.Visible : Visibility.Hidden;
            //恆溫時也保留上下空間
            double padding = hasData ? Math.Max(2, (high - low) * 0.12) : 0;
            Temperature.Minimum = hasData ? Math.Floor(low - padding) : 0;
            Temperature.Maximum = hasData ? Math.Ceiling(high + padding) : 4;
            Temperature.LabelFormatter = hasData ? (Func<double, string>)null : o => string.Empty;
            Chart.InvalidatePlot(true);
        }
    }
}
