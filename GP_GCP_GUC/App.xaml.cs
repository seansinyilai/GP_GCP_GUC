using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Principal;
using System.Threading;
using System.Windows;
using GP_GCP_GUC.InstallClass;
using GP_GCP_GUC.View;
using MongodbConnect;
using Serilog;

namespace GP_GCP_GUC
{
    /// <summary>
    /// App.xaml 的互動邏輯
    /// </summary>
    public partial class App : Application
    {
        private const string AppName = "GP_GCP_GUC";
        private static Mutex mutex;

        protected override void OnStartup(StartupEventArgs e)
        {
            //選擇畫面可能是當下唯一的視窗，關閉後仍要開啟主畫面
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
            if (!TakeMutex())
            {
                _ = MessageBox.Show("GCP_GUC Already Exists!", "Tips");
                Shutdown();
                return;
            }
            Log.Logger = new LoggerConfiguration().WriteTo.File($@"C:\GP\Error\ErrorLog.txt", rollingInterval: RollingInterval.Day, shared: true, encoding: System.Text.Encoding.UTF8).MinimumLevel.Debug().CreateLogger();
            try
            {
                base.OnStartup(e);
                if (RelaunchAsAdministratorForSetup())
                {
                    Shutdown();
                    return;
                }
                Setup();
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "ITRI 初始化失敗");
                _ = MessageBox.Show($"ITRI 初始化失敗，請檢查 {ItriInitialization.SettingPath} 與資料夾權限。\nITRI setup failed. Check {ItriInitialization.SettingPath} and folder permissions.", AppName);
                Shutdown();
                return;
            }
            ShutdownMode = ShutdownMode.OnLastWindowClose;
            var splash = new SplashWindow();
            splash.Show();
            splash.Close();
            //主畫面會讀取站別資料並註冊 PLC 點位，要等初始化結束才建立，因此不使用 StartupUri
            new MainWindow().Show();
        }

        private static bool TakeMutex()
        {
            try
            {
                mutex = new Mutex(false, AppName);
                return mutex.WaitOne(0, false);
            }
            catch (UnauthorizedAccessException)//已開啟的程式是以系統管理員執行
            {
                return false;
            }
            catch (AbandonedMutexException)//上一個程式異常結束，仍取得所有權
            {
                return true;
            }
        }

        /// <summary> 準備 C:\ITRIinit，需要時詢問是否匯入 GEM 資料</summary>
        private static void Setup()
        {
            ItriInitialization.Ensure();
            if (!ItriInitialization.NeedsSetup())
                return;
            //序列化設定要在第一次存取資料庫前註冊，選擇畫面的語言就會讀資料庫
            DBSets.OriginalSets();
            var viewModel = new ITRISelectionViewModel(GemDataInstaller.Install, () => ItriInitialization.MarkInstalled(), ShowSetupError);
            new ITRISelection(viewModel).ShowDialog();
        }

        private static void ShowSetupError(string key)
        {
            var text = (Current.FindResource("LanguagesControl") as LanguagesControl).CurrentGCPGUCMonitorTextDictionaryWithLanguage;
            _ = MessageBox.Show(text[key], text["ITRITitle"], MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        /// <summary> 還沒初始化而且不是系統管理員時，改以系統管理員重新開啟。回傳 true 時本程式要結束</summary>
        private static bool RelaunchAsAdministratorForSetup()
        {
            using (var identity = WindowsIdentity.GetCurrent())
            {
                if (new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator))
                    return false;
            }
            if (System.IO.File.Exists(ItriInitialization.SettingPath) && !ItriInitialization.NeedsSetup())
                return false;

            mutex.ReleaseMutex();
            try
            {
                using (Process.Start(new ProcessStartInfo(Process.GetCurrentProcess().MainModule.FileName) { UseShellExecute = true, Verb = "runas" })) { }
            }
            catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)//使用者取消 UAC
            {
                _ = MessageBox.Show("ITRI 初始化需要系統管理員權限，請重新啟動並允許 UAC 提示。\nITRI setup requires administrator permission. Restart and accept the UAC prompt.", AppName);
            }
            return true;
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Log.CloseAndFlush();
            base.OnExit(e);
        }
    }
}
