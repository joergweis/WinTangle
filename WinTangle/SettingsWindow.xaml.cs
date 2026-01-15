using System;
using System.Windows;
using System.Windows.Forms;

namespace WinTangle
{
    public partial class SettingsWindow : Window
    {
        private readonly WindowManager _windowManager;
        private readonly GlobalHotkeyManager _hotkeyManager;

        public SettingsWindow(WindowManager windowManager, GlobalHotkeyManager hotkeyManager)
        {
            InitializeComponent();
            _windowManager = windowManager;
            _hotkeyManager = hotkeyManager;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void AboutButton_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.MessageBox.Show("WinTangle v1.0\n\nA Windows utility for window management\n" +
                          "Similar to Rectangle for macOS\n\n" +
                          "Created to provide efficient window management\n" +
                          "using keyboard shortcuts on Windows 11.\n\n" +
                          "Default shortcuts are based on Rectangle's\n" +
                          "Ctrl+Alt modifier combinations.", 
                          "About WinTangle", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Information);
        }
    }
}