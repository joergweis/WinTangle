using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace WinTangle
{
    public class WindowAction
    {
        public string Name { get; set; }
        public Action<WindowManager> Action { get; set; }
    }

    public class WindowManager
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

        [DllImport("user32.dll")]
        private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

        [DllImport("user32.dll")]
        private static extern IntPtr GetDesktopWindow();

        [DllImport("user32.dll")]
        private static extern bool SystemParametersInfo(int uiAction, int uiParam, IntPtr pvParam, int fWinIni);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct MONITORINFO
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
        }

        private const int SW_MAXIMIZE = 3;
        private const int SW_RESTORE = 9;
        private const uint SWP_SHOWWINDOW = 0x0040;
        private const uint SWP_FRAMECHANGED = 0x0020;
        private const uint SWP_NOZORDER = 0x0004;
        private const uint MONITOR_DEFAULTTONEAREST = 0x00000002;

        public void MoveWindowToAction(string actionName)
        {
            var foregroundWindow = GetForegroundWindow();
            if (foregroundWindow == IntPtr.Zero)
                return;

            var monitorInfo = GetMonitorInfoFromWindow(foregroundWindow);
            var workArea = monitorInfo.rcWork;
            var screenWidth = workArea.Right - workArea.Left;
            var screenHeight = workArea.Bottom - workArea.Top;

            switch (actionName.ToLower())
            {
                case "left":
                    MoveWindow(foregroundWindow, workArea.Left, workArea.Top, screenWidth / 2, screenHeight);
                    break;
                case "right":
                    MoveWindow(foregroundWindow, workArea.Left + screenWidth / 2, workArea.Top, screenWidth / 2, screenHeight);
                    break;
                case "top":
                    MoveWindow(foregroundWindow, workArea.Left, workArea.Top, screenWidth / 2, screenHeight / 2);
                    break;
                case "bottom":
                    MoveWindow(foregroundWindow, workArea.Left, workArea.Top + screenHeight / 2, screenWidth / 2, screenHeight / 2);
                    break;
                case "topleft":
                    MoveWindow(foregroundWindow, workArea.Left, workArea.Top, screenWidth / 2, screenHeight / 2);
                    break;
                case "topright":
                    MoveWindow(foregroundWindow, workArea.Left + screenWidth / 2, workArea.Top, screenWidth / 2, screenHeight / 2);
                    break;
                case "bottomleft":
                    MoveWindow(foregroundWindow, workArea.Left, workArea.Top + screenHeight / 2, screenWidth / 2, screenHeight / 2);
                    break;
                case "bottomright":
                    MoveWindow(foregroundWindow, workArea.Left + screenWidth / 2, workArea.Top + screenHeight / 2, screenWidth / 2, screenHeight / 2);
                    break;
                case "maximize":
                    ShowWindow(foregroundWindow, SW_MAXIMIZE);
                    break;
                case "center":
                    var windowRect = GetWindowRectSafe(foregroundWindow);
                    var windowWidth = windowRect.Right - windowRect.Left;
                    var windowHeight = windowRect.Bottom - windowRect.Top;
                    var centerX = workArea.Left + (screenWidth - windowWidth) / 2;
                    var centerY = workArea.Top + (screenHeight - windowHeight) / 2;
                    MoveWindow(foregroundWindow, centerX, centerY, windowWidth, windowHeight);
                    break;
                case "restore":
                    ShowWindow(foregroundWindow, SW_RESTORE);
                    break;
            }
        }

        private void MoveWindow(IntPtr hWnd, int x, int y, int width, int height)
        {
            SetWindowPos(hWnd, IntPtr.Zero, x, y, width, height, SWP_SHOWWINDOW | SWP_FRAMECHANGED | SWP_NOZORDER);
        }

        private MONITORINFO GetMonitorInfoFromWindow(IntPtr hWnd)
        {
            var monitor = MonitorFromWindow(hWnd, MONITOR_DEFAULTTONEAREST);
            var monitorInfo = new MONITORINFO();
            monitorInfo.cbSize = Marshal.SizeOf(monitorInfo);
            GetMonitorInfo(monitor, ref monitorInfo);
            return monitorInfo;
        }

        private RECT GetWindowRectSafe(IntPtr hWnd)
        {
            GetWindowRect(hWnd, out RECT rect);
            return rect;
        }

        public static List<WindowAction> GetDefaultActions()
        {
            return new List<WindowAction>
            {
                new WindowAction { Name = "left", Action = wm => wm.MoveWindowToAction("left") },
                new WindowAction { Name = "right", Action = wm => wm.MoveWindowToAction("right") },
                new WindowAction { Name = "top", Action = wm => wm.MoveWindowToAction("top") },
                new WindowAction { Name = "bottom", Action = wm => wm.MoveWindowToAction("bottom") },
                new WindowAction { Name = "topleft", Action = wm => wm.MoveWindowToAction("topleft") },
                new WindowAction { Name = "topright", Action = wm => wm.MoveWindowToAction("topright") },
                new WindowAction { Name = "bottomleft", Action = wm => wm.MoveWindowToAction("bottomleft") },
                new WindowAction { Name = "bottomright", Action = wm => wm.MoveWindowToAction("bottomright") },
                new WindowAction { Name = "maximize", Action = wm => wm.MoveWindowToAction("maximize") },
                new WindowAction { Name = "center", Action = wm => wm.MoveWindowToAction("center") },
                new WindowAction { Name = "restore", Action = wm => wm.MoveWindowToAction("restore") }
            };
        }
    }
}