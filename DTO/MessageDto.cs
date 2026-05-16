using System.ComponentModel.DataAnnotations;

namespace QuickResolveAPI.DTO
{
    public class MessageResponseDto
    {
        public int? Id { get; set; }
        public int? ConversationId { get; set; }
        public string SenderType { get; set; }
        public string Content { get; set; }
        public DateTime? TimeStamp { get; set; }
        public bool? IsRead { get; set; }
        public string Message { get; set; }
        public bool? Success { get; set; }
    }

    public class MessageDetailResponseDto
    {
        public int Id { get; set; }
        public int ConversationId { get; set; }
        [Required]
        public string SenderType { get; set; }
        [Required]
        public string Content { get; set; }
        public DateTime TimeStamp { get; set; }
        public bool IsRead { get; set; }
        public string Message { get; set; }
    }

    public class SendMessageDto
    {
        [Required(ErrorMessage = "Sender type is required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Sender type must be between 1 and 50 characters")]
        public string SenderType { get; set; }

        [Required(ErrorMessage = "Message content is required")]
        [StringLength(5000, MinimumLength = 1, ErrorMessage = "Message must be between 1 and 5000 characters")]
        public string Content { get; set; }
    }
}