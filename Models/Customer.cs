using System.ComponentModel.DataAnnotations;
using System.Runtime.Intrinsics.Arm;
using Microsoft.AspNetCore.SignalR;

namespace QuickResolveAPI.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }
        public string SessionId { get; set; } 
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<Conversation> Conversations { get; set; }
    }
}
