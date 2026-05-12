
using System.Windows.Forms;
using AiAssistant.WPF.Views;

namespace AiAssistant.WPF.Tray
{
    public class TrayManager : IDisposable
    {
        private readonly NotifyIcon _notifyIcon;
        private readonly ContextMenuStrip _contextMenuStrip;
        private readonly ChatWindow _chatWindow;

        public TrayManager(ChatWindow chatWindow)
        {
            _notifyIcon = new NotifyIcon();
            _contextMenuStrip = new ContextMenuStrip();
            _chatWindow = chatWindow;

            Initialize();
        }

        public void Initialize()
        {
            _notifyIcon.Icon = SystemIcons.Application;
            _notifyIcon.Visible = true;
            _notifyIcon.Text = "AI Assistant";

            _contextMenuStrip.Items.Add("Відкрити чат", null, (s, e) => { _chatWindow.Show(); _chatWindow.Activate(); });
            _contextMenuStrip.Items.Add("Вийти", null, (s, e) => { System.Windows.Application.Current.Shutdown(); });

            _notifyIcon.ContextMenuStrip = _contextMenuStrip;
        }

        public void Dispose()
        {
            _notifyIcon.Dispose();
        }
    }
}
