
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using AiAssistant.Core.Models;
using Microsoft.Extensions.Configuration;
using static System.Net.Mime.MediaTypeNames;

namespace AiAssistant.Core.Services
{
    public class GroqService : IAiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _model;
        private readonly string _systemPrompt;

        public GroqService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _systemPrompt = configuration["Groq:SystemPrompt"] ?? "";
            _model = configuration["Groq:Model"] ?? "llama-3.3-70b-versatile";
            _httpClient.BaseAddress = new Uri("https://api.groq.com");
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {configuration["Groq:ApiKey"]}");
        }

        public async Task<string> ExplainTextAsync(string message)
        {
            var messages = new List<ChatMessage>();

            messages.Add(new ChatMessage
            {
                Role = "system",
                Content = "Ти асистент який пояснює складні речі простими словами українською мовою."
            });

            messages.Add(new ChatMessage { Role = "user", Content = $"Поясни це: {message}"});

            return await CallGroqAsync(messages);
        }

        public async Task<string> SendMessageAsync(List<ChatMessage> history, string userMessage)
        {
            var messages = new List<ChatMessage>();

            messages.Add(new ChatMessage { Role = "system", Content = _systemPrompt });

            messages.AddRange(history);

            messages.Add(new ChatMessage { Role = "user", Content = userMessage });

            return await CallGroqAsync(messages);
        }

        public async Task<string> TranslateTextAsync(string text, string language = "українська")
        {
            var messages = new List<ChatMessage>();

            messages.Add(new ChatMessage
            {
                Role = "system",
                Content = "Ти перекладач. Відповідай тільки перекладом без жодних пояснень."
            });

            messages.Add(new ChatMessage { Role = "user", Content = $"Переклади цей текст: {text} на мову: {language}" });

            return await CallGroqAsync(messages);
        }

        private async Task<string> CallGroqAsync(List<ChatMessage> messages, int maxTokens = 1000)
        {
            var request = new
            {
                model = _model,
                max_tokens = maxTokens,
                messages = messages.Select(m => new { role = m.Role, content = m.Content })
            };

            var response = await _httpClient.PostAsJsonAsync(
                "/openai/v1/chat/completions", request);

            response.EnsureSuccessStatusCode();

            var json2 = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<GroqResponse>(json2);
            return result?.Choices?[0]?.Message?.Content ?? throw new Exception("порожня відповідь від Groq");
        }
    }

    file class GroqResponse
    {
        [JsonPropertyName("choices")]
        public List<GroqChoice>? Choices { get; set; }
    }

    file class GroqChoice
    {
        [JsonPropertyName("message")]
        public GroqMessage? Message { get; set; }
    }

    file class GroqMessage
    {
        [JsonPropertyName("content")]
        public string? Content { get; set; }
    }
}
