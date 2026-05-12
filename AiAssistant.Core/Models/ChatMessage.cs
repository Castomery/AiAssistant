
namespace AiAssistant.Core.Models
{
    public class ChatMessage
    {
        public Guid Id { get; set; }
        public string Role {  get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
