namespace QuickResolveAPI.DTO
{
    public class RegisterResponseDto
    {
        public int Id { get; set; }
        public string ShopName { get; set; }
        public string Email { get; set; }
        public Guid ApiKey { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Message { get; set; }
    }

    public class LoginResponseDto
    {
        public int Id { get; set; }
        public string ShopName { get; set; }
        public string Email { get; set; }
        public Guid ApiKey { get; set; }
        public string Token { get; set; }
        public string Message { get; set; }
    }

    public class ErrorResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public List<string> Errors { get; set; }
    }
}