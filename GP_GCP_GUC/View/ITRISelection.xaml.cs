using System.Windows;

namespace GP_GCP_GUC.View
{
    /// <summary>
    /// ITRISelection.xaml 的互動邏輯；畫面邏輯在 ITRISelectionViewModel
    /// </summary>
    public partial class ITRISelection : Window
    {
        public ITRISelection(ITRISelectionViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.RequestClose += Close;
            Closing += (s, e) => e.Cancel = !viewModel.TryFinish();
        }
    }
}
