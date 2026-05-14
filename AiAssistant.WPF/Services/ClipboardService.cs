using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using AiAssistant.Core.Services;
using WindowsInput.Native;
using WindowsInput;
using WpfApp = System.Windows.Application;
using WpfClipboard = System.Windows.Clipboard;

namespace AiAssistant.WPF.Services
{
    public class ClipboardService : IClipboardService
    {

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        private readonly InputSimulator _inputSimulator = new();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        private const uint WM_COPY = 0x0301;

        public async Task<string?> GetSelectedTextAsync(IntPtr sourceWindow)
        {
            string? previousText = null;

            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                if (System.Windows.Clipboard.ContainsText())
                    previousText = System.Windows.Clipboard.GetText();
                System.Windows.Clipboard.Clear();
            });

            SetForegroundWindow(sourceWindow);
            await Task.Delay(500);

            _inputSimulator.Keyboard.ModifiedKeyStroke(
                VirtualKeyCode.CONTROL,
                VirtualKeyCode.VK_C);
            await Task.Delay(300);

            string? selectedText = null;
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                if (System.Windows.Clipboard.ContainsText())
                    selectedText = System.Windows.Clipboard.GetText();

                if (previousText != null)
                    System.Windows.Clipboard.SetText(previousText);
                else
                    System.Windows.Clipboard.Clear();
            });

            return selectedText;
        }
    }
}
