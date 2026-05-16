using System.ComponentModel.DataAnnotations;

namespace QuickResolveAPI.DTO
{
    public class ConversationResponseDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public bool IsActive { get; set; }
        public DateTime LastMessageAt { get; set; }
        public int MessageCount { get; set; }
    }

    public class CreateConversationDto
    {
        [Required(ErrorMessage = "Session ID is required")]
        public string SessionId { get; set; }

        [Required(ErrorMessage = "API key is required")]
        public Guid ApiKey { get; set; }
    }
}