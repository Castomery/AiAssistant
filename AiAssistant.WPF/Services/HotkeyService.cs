using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Interop;
using AiAssistant.Core.Services;

namespace AiAssistant.WPF.Services
{
    public class HotkeyService : IHotkeyService
    {
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        private const int WM_HOTKEY = 0x0312;

        private readonly Dictionary<int, Action> _hotkeys = new();
        private HwndSource? _hwndSource;

        private IntPtr _previousWindow = IntPtr.Zero;
        public IntPtr PreviousWindow => _previousWindow;

        public void Initialize (IntPtr hwnd)
        {
            _hwndSource = HwndSource.FromHwnd(hwnd);
            _hwndSource.AddHook(WndProc);
        }

        public void Register(int id, uint modifiers, uint key, Action action)
        {
            _hotkeys[id] = action;

            RegisterHotKey(_hwndSource!.Handle, id, modifiers, key);
        }

        public void Unregister(int id)
        {
            _hotkeys.Remove(id);
            UnregisterHotKey(_hwndSource!.Handle, id);
        }

        private IntPtr WndProc(
            IntPtr hwnd,
            int msg, 
            IntPtr wParam, 
            IntPtr lParam, 
            ref bool handled)
        {
            if (msg == WM_HOTKEY)
            {

                _previousWindow = GetForegroundWindow();

                int id = wParam.ToInt32();

                if(_hotkeys.TryGetValue(id, out Action action))
                {
                    action.Invoke();
                    handled = true;
                }
            }

            return IntPtr.Zero;
        }

        public void Dispose()
        {
            foreach (int id in _hotkeys.Keys)
            {
                UnregisterHotKey(_hwndSource!.Handle, id);
            }

            _hwndSource?.RemoveHook(WndProc);
            _hotkeys.Clear();
        }
    }
}
