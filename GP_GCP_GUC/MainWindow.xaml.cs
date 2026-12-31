using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Serilog;

namespace GP_GCP_GUC
{
    /// <summary>
    /// MainWindow.xaml 的互動邏輯
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Loaded_1(object sender, RoutedEventArgs e)
        {
            try
            {
                IEnumerable<short> Result = new short[10];
                Result.Append<short>(-1);
                //MongoDB設定
                //DBSets.OriginalSets();
                //string Description = PLCDescripCollectionGCFModle.GetPLCDescriptionDesc("3600");
                //var A = Description.Substring(0, 3);
                //var B = Description.Substring(3);
                //var Tmp = Application.Current.FindResource("GCPGUCClass") as IGPServiceCallback;
                //Tmp.SearchACT("1",new GPCore.MeasuringPoint() { Description = "3600"},"0");
                Log.Logger = new LoggerConfiguration().WriteTo.File($@"C:\GP\Error\ErrorLog.txt", rollingInterval: RollingInterval.Day, shared: true, encoding: System.Text.Encoding.UTF8).MinimumLevel.Debug().CreateLogger();
                Panel.SetZIndex(PopGrid, 1000);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            try
            {
                string myPath = @"C:\Layout\ProductData";
                System.Diagnostics.Process prc = new System.Diagnostics.Process();
                prc.StartInfo.FileName = myPath;
                prc.Start();
            }
            catch (Exception) { }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            try
            {
                string myPath = @"C:\Layout\MachineRecord";
                System.Diagnostics.Process prc = new System.Diagnostics.Process();
                prc.StartInfo.FileName = myPath;
                prc.Start();
            }
            catch (Exception) { }
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            try
            {
                string myPath = @"C:\Layout\Alarm";
                System.Diagnostics.Process prc = new System.Diagnostics.Process();
                prc.StartInfo.FileName = myPath;
                prc.Start();
            }
            catch (Exception) { }
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            try
            {
                string myPath = @"C:\Layout\TemperatureRecord";
                System.Diagnostics.Process prc = new System.Diagnostics.Process();
                prc.StartInfo.FileName = myPath;
                prc.Start();
            }
            catch (Exception) { }
        }
    }
}
