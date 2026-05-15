using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.DataProtection;

namespace QuickResolveAPI.Models
{
    public class Account
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string ShopName { get; set; }
        [Required]
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public Guid ApiKey { get; set; } = Guid.NewGuid();
        public List<Conversation> Conversations { get; set; }
    }
}
