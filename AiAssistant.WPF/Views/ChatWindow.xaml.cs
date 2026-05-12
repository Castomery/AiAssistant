
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AiAssistant.Core.Models;
using AiAssistant.Core.Services;

namespace AiAssistant.WPF.Views
{
    /// <summary>
    /// Interaction logic for ChatWindow.xaml
    /// </summary>
    public partial class ChatWindow : Window
    {

        private List<ChatMessage> _history = new ();
        private IAiService _aiService;
        
        public ChatWindow(IAiService aiService)
        {
            InitializeComponent();
            _aiService = aiService;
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
    }
}
