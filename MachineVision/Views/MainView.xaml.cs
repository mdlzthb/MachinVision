using Prism.Regions;
using System.Windows;

namespace MachineVision.Views
{
    /// <summary>
    /// MainView.xaml 的交互逻辑
    /// </summary>
    public partial class MainView : Window
    {
        public IRegionManager Manager { get; set; }
        public MainView(IRegionManager manager)
        {
            InitializeComponent();
            Manager = manager;
            Loaded += MainView_Loaded;
        }
        /// <summary>
        /// 默认页
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MainView_Loaded(object sender, RoutedEventArgs e)
        {
            Manager.Regions["MainRegion"].RequestNavigate("DashBoardView");
            Loaded -= MainView_Loaded;
        }
        /// <summary>
        /// 关闭窗口
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Colse_Window(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        /// <summary>
        /// 最小化
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Minied(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }
    }
}
