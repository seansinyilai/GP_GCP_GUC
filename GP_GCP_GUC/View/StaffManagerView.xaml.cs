using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GP_GCP_GUC.View
{
    /// <summary>
    /// StaffManagerView.xaml 的互動邏輯
    /// </summary>
    public partial class StaffManagerView : UserControl, INotifyPropertyChanged
    {
        // Register the private key to set the value
        private static readonly DependencyProperty StaffInfoProperty =
              DependencyProperty.Register(nameof(SysPriority),
              typeof(StaffInfo), typeof(StaffManagerView),
               new PropertyMetadata(new StaffInfo(), null));

        public StaffInfo SysPriority
        {
            get
            {
                return (StaffInfo)GetValue(StaffInfoProperty);
            }
            set
            {
                SetValue(StaffInfoProperty, value);
            }
        }
        public StaffManagerView()
        {
            InitializeComponent();
        }
        #region PropertyChangedEventHandler
        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion PropertyChangedEventHandler
    }
}
