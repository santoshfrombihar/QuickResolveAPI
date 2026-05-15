using System.ComponentModel.DataAnnotations;
using static System.Net.Mime.MediaTypeNames;

namespace QuickResolveAPI.Models
{
    public class Message
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ConversationId { get; set; } 
        public Conversation Conversation { get; set; }
        [Required]
        public string SenderType { get; set; }
        [Required]
        public string Content { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;
    }
}
