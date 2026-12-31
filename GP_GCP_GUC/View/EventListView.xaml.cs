using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace GP_GCP_GUC.View
{
    /// <summary> 主頁的今日事件</summary>
    public partial class EventListView : UserControl
    {
        public EventListView()
        {
            InitializeComponent();
        }

        /// <summary> 雙擊展開或收合一筆事件的內容</summary>
        private void ToggleEventDetails(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Left)
                return;
            var row = (DataGridRow)sender;
            e.Handled = true;
            bool show = row.DetailsVisibility != Visibility.Visible;
            row.DetailsVisibility = show ? Visibility.Visible : Visibility.Collapsed;
            if (show)//等內容排版後再捲動，清單底部的事件才看得到內容
                Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(row.BringIntoView));
        }
    }
}
