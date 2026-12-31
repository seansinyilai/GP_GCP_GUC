using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace GP_GCP_GUC.InstallClass
{
    /// <summary>
    /// C:\ITRIinit 的準備與「是否要詢問匯入」的設定。
    /// 範本是程式目錄的 Document\ITRIinit，由建置時一起輸出
    /// </summary>
    public static class ItriInitialization
    {
        public const string Root = @"C:\ITRIinit";
        /// <summary> [IfToInstall] YesOrNo：1 = 啟動時詢問是否匯入，0 = 不詢問</summary>
        public const string SettingPath = Root + @"\ITRIInstallSetting.ini";
        public static string TemplateRoot => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Document", "ITRIinit");

        private const string Section = "IfToInstall";
        private const string Key = "YesOrNo";

        /// <summary>
        /// 匯入時一併更新的定義檔。
        /// 不含 DefineProcessProgram.txt：repo 的範本與程式不相容（HANDOFF 2.4），覆蓋後 Host 無法下載配方
        /// </summary>
        private static readonly string[] DefinitionFiles =
        {
            "EqpSV.csv", "EqpDV.csv", "EqpEC.csv", "EqpEvent.csv", "EqpAlarm.csv",
            "DefineReport.txt", "EventReportLink.txt", "EventDisable.txt"
        };

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool WritePrivateProfileString(string section, string key, string value, string path);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetPrivateProfileString(string section, string key, string defaultValue, StringBuilder value, int size, string path);

        /// <summary> 補上缺少的資料夾、檔案與設定，已有的檔案不變</summary>
        public static void Ensure(string root = Root, string template = null)
        {
            template = template ?? TemplateRoot;
            foreach (string directory in new[] { "Config", "EConstData", "EqpInitData", "Log", "ProcessJob", "Spool", "SystemID" })
                Directory.CreateDirectory(Path.Combine(root, directory));
            if (Directory.Exists(template))
            {
                foreach (string file in Directory.GetFiles(template, "*", SearchOption.AllDirectories))
                {
                    string target = Path.Combine(root, file.Substring(template.Length + 1));
                    Directory.CreateDirectory(Path.GetDirectoryName(target));
                    if (!File.Exists(target))
                        File.Copy(file, target);
                }
            }
            string setting = Path.Combine(root, Path.GetFileName(SettingPath));
            if (!File.Exists(setting))
                File.WriteAllText(setting, $"[{Section}]\r\n{Key}=1\r\n");
        }

        /// <summary> 以範本覆蓋定義檔，內容不同的舊檔先備份成 .bak-日期時間。回傳更新的檔案數</summary>
        public static int InstallDefinitions(string root = Root, string template = null)
        {
            string source = Path.Combine(template ?? TemplateRoot, "EqpInitData");
            string target = Path.Combine(root, "EqpInitData");
            string stamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            int count = 0;
            Directory.CreateDirectory(target);
            foreach (string name in DefinitionFiles)
            {
                string from = Path.Combine(source, name);
                string to = Path.Combine(target, name);
                if (File.Exists(to))
                {
                    if (File.ReadAllBytes(to).SequenceEqual(File.ReadAllBytes(from)))
                        continue;
                    File.Copy(to, $"{to}.bak-{stamp}", true);
                }
                File.Copy(from, to, true);
                count++;
            }
            return count;
        }

        /// <summary> 是否要詢問匯入。設定看不懂時丟出例外，不自行猜測</summary>
        public static bool NeedsSetup(string path = SettingPath)
        {
            StringBuilder value = new StringBuilder(16);
            GetPrivateProfileString(Section, Key, string.Empty, value, value.Capacity, path);
            switch (value.ToString().Trim())
            {
                case "1": return true;
                case "0": return false;
                default: throw new InvalidDataException($"Cannot read [{Section}] {Key} in {path}");
            }
        }

        /// <summary> 記錄已詢問過，下次啟動直接進入主畫面</summary>
        public static void MarkInstalled(string path = SettingPath)
        {
            if (!WritePrivateProfileString(Section, Key, "0", path) || NeedsSetup(path))
                throw new IOException($"Could not write [{Section}] {Key} to {path} (error {Marshal.GetLastWin32Error()})");
        }
    }
}
