using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;

namespace WinTangle
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Ensure window handle is created for hotkey registration
            var helper = new WindowInteropHelper(this);
            helper.EnsureHandle();
        }
    }
}