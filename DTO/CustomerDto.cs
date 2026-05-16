using System.ComponentModel.DataAnnotations;

namespace QuickResolveAPI.DTO
{
    public class CustomerResponseDto
    {
        public int Id { get; set; }
        public string SessionId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ConversationCount { get; set; }
    }

    public class CreateCustomerDto
    {
        public string SessionId { get; set; }

        [StringLength(100, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 100 characters")]
        public string Name { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(255)]
        public string Email { get; set; }
    }

    public class UpdateCustomerDto
    {
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 100 characters")]
        public string Name { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(255)]
        public string Email { get; set; }
    }
}