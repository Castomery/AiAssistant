

namespace AiAssistant.Core.Models
{
    public class AppSettings
    {
        public string GroqApiKey { get; set; } = string.Empty;
        public string Model { get; set; } = "gemma2-9b-it";

        public string SystemPrompt { get; set; } = "Ти корисний AI асистент. Відповідай українською мовою.";

    }
}
