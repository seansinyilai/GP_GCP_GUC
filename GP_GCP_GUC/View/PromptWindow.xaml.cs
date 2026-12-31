using System.Windows;

namespace GP_GCP_GUC.View
{
    /// <summary>
    /// 詢問是或否的視窗。不用 CheckPopUp：它是共用的，等待回答時可能被其他提示蓋掉
    /// </summary>
    public partial class PromptWindow : Window
    {
        private PromptWindow()
        {
            InitializeComponent();
        }

        /// <summary> 顯示詢問並等待回答，按「是」才回傳 true</summary>
        /// <param name="key">LanguagesControl 的文字名稱</param>
        public static bool Confirm(string key, string title)
        {
            var languages = (LanguagesControl)Application.Current.FindResource("LanguagesControl");
            var window = new PromptWindow() { Title = title };
            window.PromptText.Text = languages.CurrentGCPGUCMonitorTextDictionaryWithLanguage[key];
            Window main = Application.Current.MainWindow;
            if (main != null && main.IsVisible)
                window.Owner = main;
            else
                window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            return window.ShowDialog() == true;
        }

        private void Accept(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}
