using GPCore;
using GPCore.AbandonClass;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Legends;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace GP_GCP_GUC
{
    /// <summary> 溫度折線圖</summary>
    public class MachineTemperatureChartView : DependencyObject, INotifyPropertyChanged
    {

        private readonly OxyColor bordercolor = OxyColor.FromRgb(174, 187, 168);
        private readonly OxyColor fontcolor = OxyColor.FromRgb(50, 70, 60);


        //private readonly TimeSpanAxis CategoryAxis_X;


        /// <summary> 實際折線圖圖形資料</summary>
        public PlotModel ResultView_TotalVolume { get; }

        /// <summary> 設定Line的基本資料含ItemSource</summary>
        public List<LineInfo> LineInfoList { get; set; }

        /// <summary> 初始化直方圖繪圖板資料(預設樣貌)</summary>
        public MachineTemperatureChartView()
        {
            var l = new Legend
            {
                LegendPlacement = LegendPlacement.Outside,
                LegendPosition = LegendPosition.RightTop,
                LegendBackground = OxyColor.FromAColor(200, OxyColors.White),
                LegendBorder = OxyColors.Black,
            };
            //繪版
            ResultView_TotalVolume = new ViewResolvingPlotModel
            {
                DefaultFont = "Microsoft JhengHei",
                PlotAreaBorderColor = bordercolor,
                PlotAreaBorderThickness = new OxyThickness(0, 1, 1, 0),
                PlotMargins = new OxyThickness(50, 10, 10, 40),
                //LegendTitle = "",
                //LegendTitleColor = fontcolor,
                //LegendTextColor = fontcolor,
                //LegendBorder = bordercolor,
                //LegendBackground = OxyColor.FromRgb(240, 255, 235),
                //LegendPlacement = LegendPlacement.Outside,
                //LegendPosition = LegendPosition.RightTop,
                //LegendOrientation = LegendOrientation.Vertical,
                //LegendFontSize = 12,
                //LegendTitleFontSize = 12,
                ////LegendItemOrder = LegendItemOrder.Reverse,
                //LegendMargin = 4,
                //LegendPadding = 4
            };
            ResultView_TotalVolume.Legends.Add(l);

            //Y
            var linearAxis_Y = new LinearAxis
            {
                Title = "Temperature(°C)",
                AxislineColor = bordercolor,
                AxislineStyle = LineStyle.Solid,
                ExtraGridlineColor = bordercolor,
                ExtraGridlineStyle = LineStyle.Solid,
                ExtraGridlineThickness = 1,
                MajorGridlineColor = bordercolor,
                MajorGridlineStyle = LineStyle.Dot,
                MajorStep = 10,
                MajorTickSize = 0,
                IsZoomEnabled = false,
                MaximumPadding = 0.2,
                Minimum = 15,
                MinimumPadding = 0,
                MinorGridlineColor = bordercolor,
                MinorGridlineStyle = LineStyle.None,
                MinorTickSize = 0,
                Position = AxisPosition.Left,
                TextColor = fontcolor,
                TickStyle = TickStyle.Inside,
                TicklineColor = bordercolor,
                TitleColor = fontcolor
            };

            //X
            var CategoryAxis_X = new DateTimeAxis
            {
                AxislineColor = bordercolor,
                AxislineStyle = LineStyle.Solid,
                ExtraGridlineColor = bordercolor,
                ExtraGridlineStyle = LineStyle.Solid,
                ExtraGridlineThickness = 1,
                MajorGridlineColor = bordercolor,
                MajorGridlineStyle = LineStyle.Dot,
                IsZoomEnabled = false,
                IsPanEnabled = false,
                MajorTickSize = 0,
                MaximumPadding = 0,
                MinimumPadding = 0,
                MinorGridlineColor = bordercolor,
                MinorGridlineStyle = LineStyle.None,
                MinorTickSize = 0,
                Position = AxisPosition.Bottom,
                StringFormat = "hh:mm:ss",
                TitleColor = fontcolor,
                Title = "Time"
            };
            //新增Y
            ResultView_TotalVolume.Axes.Add(linearAxis_Y);
            //新增X
            ResultView_TotalVolume.Axes.Add(CategoryAxis_X);

            LineInfoList = new List<LineInfo>();
        }
        /// <summary> 清除資料</summary>
        public void ClearGraph()
        {
            LineInfoList.Clear();
            ResultView_TotalVolume.Series.Clear();
            ResultView_TotalVolume.InvalidatePlot(true);
        }
        /// <summary> 更新資料</summary>
        public void UpdateGraph(TemperatureRecord temperatureRecord)
        {
            //ResultView_TotalVolume.Series.Clear();

            //取得有多少參數 = 多少線
            var DistinctLine = temperatureRecord.TemperatureList.Select(o => o.Description).Distinct();
            Double ColorStep = 1.0 / 12;//隨便除，隨便設定
            int i = 0;

            foreach (string Description in DistinctLine)
            {
                if (LineInfoList.Find(o => o.LineDescription.Equals(Description)) is LineInfo L)
                {
                    L.ItemSourceQueue.Enqueue(
                        new DataPointInfo(temperatureRecord.TimeStamp,
                        temperatureRecord.TemperatureList.Find(t => t.Description.Equals(Description)).Data
                        )
                        );
                    ResultView_TotalVolume.InvalidatePlot(true);
                }
                else
                {

                    OxyColor fillColor = OxyColor.FromHsv((i * ColorStep), 1, 1);
                    LineInfo Tmp = new LineInfo(Description,
                        new LineSeries()
                        {
                            Title = Description,
                            //LabelFormatString = "{1}",//Y座標
                            StrokeThickness = 1,
                            LineStyle = LineStyle.Solid,
                            MarkerFill = fillColor,
                            MarkerSize = 3,//圓圓的Size
                            MarkerType = MarkerType.Circle,//標記上的圓圓
                            MarkerStroke = fillColor,
                            MarkerStrokeThickness = 3,
                            Color = fillColor,
                            CanTrackerInterpolatePoints = false,
                            DataFieldX = nameof(DataPointInfo.DTime),//實際Property的名稱
                            DataFieldY = nameof(DataPointInfo.DData)
                        }
                        );

                    Tmp.ItemSourceQueue.Enqueue(
                        new DataPointInfo(temperatureRecord.TimeStamp,
                        temperatureRecord.TemperatureList.Find(t => t.Description.Equals(Description)).Data
                        )
                        );

                    LineInfoList.Add(Tmp);
                    ResultView_TotalVolume.Series.Add(Tmp.LineSeries);
                    ResultView_TotalVolume.InvalidatePlot(true);
                }
                i++;
            }
            //LineInfoList.ForEach(o => ResultView_TotalVolume.Series.Add(o.LineSeries));
            //ResultView_TotalVolume.InvalidatePlot(true);
            //UpdateGraphLanguage();
        }
        /// <summary> 還原資料</summary>
        public void RestoreGraph(List<TemperatureRecord> temperatureRecords)
        {
            temperatureRecords?.ForEach(
                temperatureRecord =>
                {
                    //取得有多少參數 = 多少線
                    var DistinctLine = temperatureRecord.TemperatureList.Select(o => o.Description).Distinct();
                    Double ColorStep = 1.0 / DistinctLine.Count();//隨便除，隨便設定
                    int i = 0;

                    foreach (string Description in DistinctLine)
                    {
                        if (LineInfoList.Find(o => o.LineDescription.Equals(Description)) is LineInfo L)
                        {
                            L.ItemSourceQueue.Enqueue(
                                new DataPointInfo(temperatureRecord.TimeStamp,
                                temperatureRecord.TemperatureList.Find(t => t.Description.Equals(Description)).Data
                                )
                                );
                            //ResultView_TotalVolume.InvalidatePlot(true);
                        }
                        else
                        {

                            OxyColor fillColor = OxyColor.FromHsv((i * ColorStep), 1, 1);
                            LineInfo Tmp = new LineInfo(Description,
                                new LineSeries()
                                {
                                    Title = Description,
                                    //LabelFormatString = "{1}",//Y座標
                                    StrokeThickness = 1,
                                    LineStyle = LineStyle.Solid,
                                    MarkerFill = fillColor,
                                    MarkerSize = 6,//圓圓的Size
                                                   //MarkerType = (MarkerType)i + 1,//標記上的圓圓
                                    MarkerStroke = fillColor,
                                    MarkerStrokeThickness = 3,
                                    Color = fillColor,
                                    DataFieldX = nameof(DataPointInfo.DTime),//實際Property的名稱
                                    DataFieldY = nameof(DataPointInfo.DData)
                                }
                                );

                            Tmp.ItemSourceQueue.Enqueue(
                                new DataPointInfo(temperatureRecord.TimeStamp,
                                temperatureRecord.TemperatureList.Find(t => t.Description.Equals(Description)).Data
                                )
                                );

                            LineInfoList.Add(Tmp);
                            ResultView_TotalVolume.Series.Add(Tmp.LineSeries);
                            //ResultView_TotalVolume.InvalidatePlot(true);
                        }
                        i++;
                    }
                }
                );
            ResultView_TotalVolume.InvalidatePlot(true);
        }
        //void UpdateGraphLanguage()
        //{
        //    int i = 1;
        //    if (LanguagesControl.Equals(Languages.ZH_TW))
        //    {
        //        LineInfoList.ForEach(
        //            o => {
        //                o.LineSeries.Title = $"烤箱{i++}"; 
        //            }
        //            );
        //    }
        //    else {
        //        LineInfoList.ForEach(
        //            o => {
        //                o.LineSeries.Title = $"Oven{i++}";
        //            }
        //            );
        //    }

        //}
        /// <summary> Enum轉換器</summary>
        string GetEnumDescription(object value)
        {
            return string.Empty;
            //MachineParameter M = ParameterSet<MachineParameter>.GetParameter("GBO", "GBO", "SYS", value.ToString());
            //return M.MachineNumber;
            ////FieldInfo fi = value.GetType().GetField(value.ToString());
            ////DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);
            ////return attributes.Length > 0 ? attributes[0].Description : value.ToString();
        }

        #region PropertyChangedEventHandler
        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion PropertyChangedEventHandler

    }

    /// <summary> 折線資料</summary>
    public class LineInfo
    {
        public ObservableQueue<DataPointInfo> ItemSourceQueue { get; private set; }
        public string LineDescription { get; private set; }
        public LineSeries LineSeries { get; private set; }
        public LineInfo(string lineDescription, LineSeries lineSeries)
        {
            ItemSourceQueue = new ObservableQueue<DataPointInfo>();
            BindingOperations.EnableCollectionSynchronization(ItemSourceQueue, new Object());
            LineDescription = lineDescription;
            LineSeries = lineSeries;
            LineSeries.ItemsSource = ItemSourceQueue;
        }
    }
    /// <summary> Point資料</summary>
    public class DataPointInfo
    {
        /// <summary>
        /// 紀錄時間
        /// </summary>
        public DateTime DTime { get; }
        /// <summary>
        /// 紀錄資料
        /// </summary>
        public string DData { get; }
        /// <summary> Point資料初建構</summary>
        public DataPointInfo(DateTime dTime, string dData)
        {
            DTime = dTime;
            DData = dData;
        }
    }
}
