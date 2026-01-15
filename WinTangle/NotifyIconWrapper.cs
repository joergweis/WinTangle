using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Input;

namespace WinTangle
{
    public class NotifyIconWrapper : IDisposable
    {
        private readonly NotifyIcon _notifyIcon;
        private readonly WindowManager _windowManager;
        private readonly GlobalHotkeyManager _hotkeyManager;
        private ContextMenuStrip _contextMenu;

        public NotifyIconWrapper(WindowManager windowManager, GlobalHotkeyManager hotkeyManager)
        {
            _windowManager = windowManager;
            _hotkeyManager = hotkeyManager;
            
            _notifyIcon = new NotifyIcon
            {
                Icon = LoadCustomIcon(),
                Text = "WinTangle - Window Manager",
                Visible = true
            };
            
            CreateModernContextMenu();
            _notifyIcon.ContextMenuStrip = _contextMenu;
            
            _notifyIcon.DoubleClick += (s, e) => ShowAbout();
        }

        private Icon LoadCustomIcon()
        {
            try
            {
                var iconPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "window-manager.ico");
                if (System.IO.File.Exists(iconPath))
                {
                    return new Icon(iconPath);
                }
            }
            catch
            {
                // Fallback to generated icon if loading fails
            }
            
            return CreateFallbackIcon();
        }

        private Icon CreateFallbackIcon()
        {
            // Create a simple fallback icon for WinTangle
            var bitmap = new Bitmap(16, 16);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                
                // Modern Windows 11 style - rounded rectangle
                var rect = new Rectangle(2, 4, 12, 8);
                using (var path = new GraphicsPath())
                {
                    path.AddArc(rect.X, rect.Y, 4, 4, 180, 90);
                    path.AddArc(rect.Right - 4, rect.Y, 4, 4, 270, 90);
                    path.AddArc(rect.Right - 4, rect.Bottom - 4, 4, 4, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - 4, 4, 4, 90, 90);
                    path.CloseFigure();
                    
                    using (var brush = new SolidBrush(Color.FromArgb(0, 120, 215))) // Windows blue
                    {
                        g.FillPath(brush, path);
                    }
                }
            }
            return Icon.FromHandle(bitmap.GetHicon());
        }

        private void CreateModernContextMenu()
        {
            _contextMenu = new ContextMenuStrip
            {
                Renderer = new ModernToolStripRenderer(),
                ShowImageMargin = false,
                BackColor = Color.FromArgb(243, 243, 243),
                ForeColor = Color.FromArgb(32, 31, 30)
            };

            // Window Actions Section
            var actionsHeader = new ToolStripMenuItem("Window Actions")
            {
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Enabled = false
            };
            _contextMenu.Items.Add(actionsHeader);

            // Add window actions with modern styling
            var actions = new[]
            {
                ("Left Half", "⬅", "left"),
                ("Right Half", "➡", "right"),
                ("Top Half", "⬆", "top"),
                ("Bottom Half", "⬇", "bottom"),
                ("Maximize", "⬜", "maximize"),
                ("Center", "⊕", "center")
            };

            foreach (var (name, icon, action) in actions)
            {
                var item = new ToolStripMenuItem($"{icon} {name}")
                {
                    Font = new Font("Segoe UI", 9F),
                    BackColor = Color.FromArgb(243, 243, 243)
                };
                item.Click += (s, e) => _windowManager.MoveWindowToAction(action);
                item.MouseEnter += (s, e) => item.BackColor = Color.FromArgb(225, 225, 225);
                item.MouseLeave += (s, e) => item.BackColor = Color.FromArgb(243, 243, 243);
                _contextMenu.Items.Add(item);
            }

            _contextMenu.Items.Add(new ToolStripSeparator());

            // Advanced Actions Section
            var advancedHeader = new ToolStripMenuItem("Advanced")
            {
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Enabled = false
            };
            _contextMenu.Items.Add(advancedHeader);

            var advancedActions = new[]
            {
                ("Top-Left", "↖", "topleft"),
                ("Top-Right", "↗", "topright"),
                ("Bottom-Left", "↙", "bottomleft"),
                ("Bottom-Right", "↘", "bottomright"),
                ("Restore", "🔄", "restore")
            };

            foreach (var (name, icon, action) in advancedActions)
            {
                var item = new ToolStripMenuItem($"{icon} {name}")
                {
                    Font = new Font("Segoe UI", 9F),
                    BackColor = Color.FromArgb(243, 243, 243)
                };
                item.Click += (s, e) => _windowManager.MoveWindowToAction(action);
                item.MouseEnter += (s, e) => item.BackColor = Color.FromArgb(225, 225, 225);
                item.MouseLeave += (s, e) => item.BackColor = Color.FromArgb(243, 243, 243);
                _contextMenu.Items.Add(item);
            }

            _contextMenu.Items.Add(new ToolStripSeparator());

            // Settings and About
            var settingsItem = new ToolStripMenuItem("⚙ Settings")
            {
                Font = new Font("Segoe UI", 9F),
                BackColor = Color.FromArgb(243, 243, 243)
            };
            settingsItem.Click += (s, e) => ShowSettings();
            settingsItem.MouseEnter += (s, e) => settingsItem.BackColor = Color.FromArgb(225, 225, 225);
            settingsItem.MouseLeave += (s, e) => settingsItem.BackColor = Color.FromArgb(243, 243, 243);
            _contextMenu.Items.Add(settingsItem);

            var aboutItem = new ToolStripMenuItem("ℹ About")
            {
                Font = new Font("Segoe UI", 9F),
                BackColor = Color.FromArgb(243, 243, 243)
            };
            aboutItem.Click += (s, e) => ShowAbout();
            aboutItem.MouseEnter += (s, e) => aboutItem.BackColor = Color.FromArgb(225, 225, 225);
            aboutItem.MouseLeave += (s, e) => aboutItem.BackColor = Color.FromArgb(243, 243, 243);
            _contextMenu.Items.Add(aboutItem);

            _contextMenu.Items.Add(new ToolStripSeparator());

            // Exit
            var exitItem = new ToolStripMenuItem("Exit")
            {
                Font = new Font("Segoe UI", 9F),
                BackColor = Color.FromArgb(243, 243, 243)
            };
            exitItem.Click += (s, e) => Exit();
            exitItem.MouseEnter += (s, e) => exitItem.BackColor = Color.FromArgb(232, 17, 35);
            exitItem.MouseLeave += (s, e) => exitItem.BackColor = Color.FromArgb(243, 243, 243);
            _contextMenu.Items.Add(exitItem);
        }

        private void ShowSettings()
        {
            var settingsWindow = new SettingsWindow(_windowManager, _hotkeyManager);
            settingsWindow.Show();
        }

        private void ShowAbout()
        {
            System.Windows.MessageBox.Show(
                "WinTangle v1.0\n\n" +
                "A Windows utility for window management\n" +
                "Similar to Rectangle for macOS\n\n" +
                "🎯 Features:\n" +
                "• Global keyboard shortcuts\n" +
                "• Multi-monitor support\n" +
                "• Modern Windows 11 interface\n" +
                "• Custom system tray icon\n\n" +
                "⌨ Default shortcuts:\n" +
                "Ctrl+Alt+← : Left half\n" +
                "Ctrl+Alt+→ : Right half\n" +
                "Ctrl+Alt+↑ : Maximize\n" +
                "Ctrl+Alt+↓ : Center\n" +
                "Ctrl+Alt+Enter : Maximize\n\n" +
                "Made with ❤ for Windows 11",
                "About WinTangle",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information
            );
        }

        private void Exit()
        {
            _notifyIcon.Visible = false;
            System.Windows.Application.Current.Shutdown();
        }

        public void Dispose()
        {
            _notifyIcon?.Dispose();
            _contextMenu?.Dispose();
        }
    }

    public class ModernToolStripRenderer : ToolStripProfessionalRenderer
    {
        public ModernToolStripRenderer() : base(new ModernColorTable()) { }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            var rect = new Rectangle(Point.Empty, e.Item.Size);
            
            if (e.Item.Selected)
            {
                using (var brush = new SolidBrush(Color.FromArgb(225, 225, 225)))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }
            }
            else
            {
                using (var brush = new SolidBrush(Color.FromArgb(243, 243, 243)))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }
            }
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            var bounds = e.Item.Bounds;
            var y = bounds.Y + bounds.Height / 2;
            
            using (var pen = new Pen(Color.FromArgb(200, 200, 200)))
            {
                e.Graphics.DrawLine(pen, bounds.X + 2, y, bounds.Right - 2, y);
            }
        }
    }

    public class ModernColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected => Color.FromArgb(225, 225, 225);
        public override Color MenuBorder => Color.FromArgb(200, 200, 200);
        public override Color MenuItemBorder => Color.FromArgb(200, 200, 200);
    }
}