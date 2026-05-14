
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using AiAssistant.Core.Models;
using AiAssistant.Core.Services;
using AiAssistant.WPF.Services;

namespace AiAssistant.WPF.Views
{
    /// <summary>
    /// Interaction logic for ChatWindow.xaml
    /// </summary>
    public partial class ChatWindow : Window
    {

        private List<ChatMessage> _history = new ();
        private IAiService _aiService;
        private readonly IHotkeyService _hotkeyService;
        private readonly IClipboardService _clipboardService;
        
        public ChatWindow(IAiService aiService, IHotkeyService hotkeyService, IClipboardService clipboardService)
        {
            InitializeComponent();
            _aiService = aiService;
            _hotkeyService = hotkeyService;
            _clipboardService = clipboardService;

            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            var handle = new WindowInteropHelper(this).Handle;
            _hotkeyService.Initialize(handle);

            _hotkeyService.Register(
                HotkeyConstants.ExplainId,
                HotkeyConstants.Ctrl | HotkeyConstants.Shift,
                HotkeyConstants.KeyE,
                OnExplainHotkey);

            _hotkeyService.Register(
                HotkeyConstants.TranslateId,
                HotkeyConstants.Ctrl | HotkeyConstants.Shift,
                HotkeyConstants.KeyT,
                OnTranslateHotkey);
        }

        private async void OnExplainHotkey() => await ProcessSelectedTextAsync(text => _aiService.ExplainTextAsync(text));

        private async void OnTranslateHotkey() => await ProcessSelectedTextAsync(text => _aiService.TranslateTextAsync(text));

        protected override void OnClosed(EventArgs e)
        {
            _hotkeyService.Dispose();
            base.OnClosed(e);
        }

        private async Task SendMessage()
        {
            string text = InputBox.Text.Trim();
            if (string.IsNullOrEmpty(text)) return;

            InputBox.Clear();

            ChatMessage userMessage = new ChatMessage { Role = "user", Content = text };
            MessagesList.Items.Add(userMessage);

            string aiResponse = await _aiService.SendMessageAsync(_history, text);

            ChatMessage aiMessage = new ChatMessage { Role = "assistant", Content = aiResponse };
            MessagesList.Items.Add(aiMessage);

            _history.Add(userMessage);
            _history.Add(aiMessage);

            ScrollViewer.ScrollToBottom();
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)=> await SendMessage();

        private async void InputBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Enter) await SendMessage();
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true; 
            Hide();        
        }

        private async Task ProcessSelectedTextAsync(Func<string, Task<string>> aiAction)
        {
            Debug.WriteLine("1. ProcessSelectedTextAsync викликано");

            var sourceWindow = _hotkeyService.PreviousWindow;
            Debug.WriteLine($"2. PreviousWindow: {sourceWindow}");

            string? text = await _clipboardService.GetSelectedTextAsync(sourceWindow);
            Debug.WriteLine($"3. Отриманий текст: '{text}'");

            if (string.IsNullOrEmpty(text)) return;

            Show();
            Activate();

            MessagesList.Items.Add(new ChatMessage { Role = "user", Content = text });

            string aiResponse = await aiAction(text);

            MessagesList.Items.Add(new ChatMessage { Role = "assistant", Content = aiResponse });
            ScrollViewer.ScrollToBottom();
        }
    }
}
