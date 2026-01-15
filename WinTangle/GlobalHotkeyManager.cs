using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Interop;

namespace WinTangle
{
    public class GlobalHotkey
    {
        public int Id { get; set; }
        public ModifierKeys Modifiers { get; set; }
        public Key Key { get; set; }
        public Action Action { get; set; }
    }

    public class GlobalHotkeyManager : IDisposable
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const int WM_HOTKEY = 0x0312;

        private readonly IntPtr _windowHandle;
        private readonly List<GlobalHotkey> _registeredHotkeys = new List<GlobalHotkey>();
        private int _currentId = 1;
        private HwndSource _source;

        public GlobalHotkeyManager(IntPtr windowHandle)
        {
            _windowHandle = windowHandle;
            InitializeMessageHandling();
        }

        private void InitializeMessageHandling()
        {
            if (_source == null)
            {
                _source = HwndSource.FromHwnd(_windowHandle);
                if (_source != null)
                {
                    _source.AddHook(WndProc);
                }
            }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY)
            {
                int hotkeyId = wParam.ToInt32();
                var hotkey = _registeredHotkeys.FirstOrDefault(h => h.Id == hotkeyId);
                if (hotkey != null && hotkey.Action != null)
                {
                    hotkey.Action.Invoke();
                    handled = true;
                }
            }
            return IntPtr.Zero;
        }

        public bool RegisterHotKey(GlobalHotkey hotkey)
        {
            var modifiers = ConvertModifiers(hotkey.Modifiers);
            var virtualKey = ConvertKey(hotkey.Key);
            
            if (RegisterHotKey(_windowHandle, hotkey.Id, modifiers, virtualKey))
            {
                _registeredHotkeys.Add(hotkey);
                return true;
            }
            
            return false;
        }

        public void UnregisterHotKey(int id)
        {
            UnregisterHotKey(_windowHandle, id);
            _registeredHotkeys.RemoveAll(h => h.Id == id);
        }

        public void UnregisterAllHotkeys()
        {
            foreach (var hotkey in _registeredHotkeys)
            {
                UnregisterHotKey(_windowHandle, hotkey.Id);
            }
            _registeredHotkeys.Clear();
        }

        public GlobalHotkey RegisterHotKey(ModifierKeys modifiers, Key key, Action action)
        {
            var hotkey = new GlobalHotkey
            {
                Id = _currentId++,
                Modifiers = modifiers,
                Key = key,
                Action = action
            };

            if (RegisterHotKey(hotkey))
            {
                return hotkey;
            }

            return null;
        }

        private uint ConvertModifiers(ModifierKeys modifiers)
        {
            uint result = 0;
            if (modifiers.HasFlag(ModifierKeys.Alt))
                result |= 0x0001;
            if (modifiers.HasFlag(ModifierKeys.Control))
                result |= 0x0002;
            if (modifiers.HasFlag(ModifierKeys.Shift))
                result |= 0x0004;
            if (modifiers.HasFlag(ModifierKeys.Windows))
                result |= 0x0008;
            return result;
        }

        private uint ConvertKey(Key key)
        {
            return (uint)KeyInterop.VirtualKeyFromKey(key);
        }

        public void Dispose()
        {
            if (_source != null)
            {
                _source.RemoveHook(WndProc);
                _source = null;
            }
            UnregisterAllHotkeys();
        }
    }
}