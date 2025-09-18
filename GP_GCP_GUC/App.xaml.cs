using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using GP_GCP_GUC.View;
using GPMVVM.Helpers;
using OxyPlot;

namespace GP_GCP_GUC
{
    /// <summary>
    /// App.xaml 的互動邏輯
    /// </summary>
    public partial class App : Application
    {
        private static Mutex mutex;
        protected override void OnStartup(StartupEventArgs e)
        {
            mutex = new Mutex(true, "GP_GCP_GUC");
            if (mutex.WaitOne(0, false))
            {
                try
                {
                    base.OnStartup(e);
                    var splash = new SplashWindow();
                    splash.Show();
                    splash.Close();
                }
                catch (Exception)
                {
                    Shutdown();
                }
            }
            else
            {
                _ = MessageBox.Show("GCP_GUC Already Exists!", "Tips");
                Shutdown();
            }
        }
    }
}
