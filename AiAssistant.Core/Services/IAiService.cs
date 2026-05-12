
using AiAssistant.Core.Models;

namespace AiAssistant.Core.Services
{
    public interface IAiService
    {
        public Task<string> SendMessageAsync(List<ChatMessage> history, string userMessage);
        public Task<string> ExplainTextAsync(string message);
        public Task<string> TranslateTextAsync(string text, string language = "українська");
    }
}
