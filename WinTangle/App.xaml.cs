using System.Configuration;
using System.Data;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Input;
using WpfApplication = System.Windows.Application;

namespace WinTangle;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : System.Windows.Application
{
    private GlobalHotkeyManager _hotkeyManager;
    private WindowManager _windowManager;
    private NotifyIconWrapper _notifyIcon;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        
        // Hide main window
        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        
        // Initialize components
        _windowManager = new WindowManager();
        
        // Create a message-only window for hotkey handling
        var tempWindow = new Window();
        tempWindow.ShowInTaskbar = false;
        tempWindow.WindowStyle = WindowStyle.None;
        tempWindow.Width = 0;
        tempWindow.Height = 0;
        tempWindow.Left = -10000; // Off-screen
        tempWindow.Top = -10000;
        tempWindow.Show();
        
        var helper = new WindowInteropHelper(tempWindow);
        var handle = helper.EnsureHandle();
        
        tempWindow.Hide();
        
        _hotkeyManager = new GlobalHotkeyManager(handle);
        RegisterDefaultHotkeys();
        
        // Create system tray icon
        _notifyIcon = new NotifyIconWrapper(_windowManager, _hotkeyManager);
    }

    private void RegisterDefaultHotkeys()
    {
        // Similar to Rectangle's default shortcuts
        _hotkeyManager.RegisterHotKey(ModifierKeys.Control | ModifierKeys.Alt, Key.Left, 
            () => _windowManager.MoveWindowToAction("left"));
        _hotkeyManager.RegisterHotKey(ModifierKeys.Control | ModifierKeys.Alt, Key.Right, 
            () => _windowManager.MoveWindowToAction("right"));
        _hotkeyManager.RegisterHotKey(ModifierKeys.Control | ModifierKeys.Alt, Key.Up, 
            () => _windowManager.MoveWindowToAction("top"));
        _hotkeyManager.RegisterHotKey(ModifierKeys.Control | ModifierKeys.Alt, Key.Down, 
            () => _windowManager.MoveWindowToAction("bottom"));
        _hotkeyManager.RegisterHotKey(ModifierKeys.Control | ModifierKeys.Alt, Key.Enter, 
            () => _windowManager.MoveWindowToAction("maximize"));
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _notifyIcon?.Dispose();
        _hotkeyManager?.Dispose();
        base.OnExit(e);
    }
}

