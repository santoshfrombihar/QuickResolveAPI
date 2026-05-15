using System.ComponentModel.DataAnnotations;

namespace QuickResolveAPI.Models
{
    public class Conversation
    {
        [Key]
        public int Id { get; set; }
        public int AccountId { get; set; }
        public Account Account { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime LastMessageAt { get; set; } = DateTime.Now;
        public List<Message> Messages { get; set; }
    }
}
