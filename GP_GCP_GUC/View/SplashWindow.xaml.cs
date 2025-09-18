using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GP_GCP_GUC.View;
/// <summary>
/// SplashWindow.xaml 的互動邏輯
/// </summary>
public partial class SplashWindow : Window
{
    public SplashWindow()
    {
        InitializeComponent();
    }

    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        e.Cancel = true;
        Closing -= Window_Closing;

        var da = new DoubleAnimation
        {
            EasingFunction = new ExponentialEase
            {
                EasingMode = EasingMode.EaseOut
            },
            BeginTime = TimeSpan.FromMilliseconds(1500),
            Duration = TimeSpan.FromMilliseconds(300),
            From = 1,
            To = 0
        };

        da.Completed += (a, b) =>
        {
            Close();
        };

        BeginAnimation(OpacityProperty, da);
    }
}
