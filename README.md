# WinTangle

A Windows utility for window management using keyboard shortcuts, inspired by Rectangle for macOS.

## Features

- **Global keyboard shortcuts** for window management
- **Multi-monitor support** 
- **System tray integration** with modern Windows 11 interface
- **Custom system tray icon** for professional appearance
- **Window snapping actions**:
  - Left/Right half
  - Top/Bottom half
  - Corner quarters (top-left, top-right, bottom-left, bottom-right)
  - Maximize
  - Center
  - Restore

## Default Shortcuts

Similar to Rectangle for macOS:

- `Ctrl+Alt+←` : Move window to left half
- `Ctrl+Alt+→` : Move window to right half  
- `Ctrl+Alt+↑` : Maximize window
- `Ctrl+Alt+↓` : Center window
- `Ctrl+Alt+Enter` : Maximize window

## Usage

1. Run WinTangle.exe
2. The application runs in the system tray (notification area)
3. Use the keyboard shortcuts to manage windows
4. Right-click the system tray icon for:
   - Quick window actions
   - Settings window
   - About dialog
   - Exit

## System Requirements

- Windows 11 (or Windows 10)
- .NET 9.0 Runtime

## Building

```bash
dotnet build
```

## Running

```bash
dotnet run
```

Or build and run the executable from `bin\Debug\net9.0-windows\WinTangle.exe`

## Architecture

- **WindowManager.cs**: Core window management using Windows API
- **GlobalHotkeyManager.cs**: Global keyboard shortcut handling
- **NotifyIconWrapper.cs**: System tray integration
- **SettingsWindow.xaml**: Settings and about UI
- **App.xaml.cs**: Application startup and hotkey registration

## Technical Details

- Uses Windows API (`user32.dll`) for window manipulation
- Global hotkey registration via `RegisterHotKey`
- WPF + Windows Forms hybrid for system tray support
- Multi-monitor aware using `MonitorFromWindow` and `GetMonitorInfo`

## License

Free and open source. Similar to Rectangle's philosophy.