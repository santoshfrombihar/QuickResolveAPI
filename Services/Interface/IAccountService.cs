using QuickResolveAPI.Models;

namespace QuickResolveAPI.Services.Interface
{
    public interface IAccountService
    {
        Task<Account> AuthenticateAsync(string email, string password);
        Task<Account> RegisterShopAsync(Account account, string password);
        Task<bool> IsApiKeyValidAsync(Guid apiKey);
        Task<List<Conversation>> GetAllActiveConversationsAsync(int accountId);
        Task<bool> UpdateShopSettingsAsync(int accountId, string shopName);
    }
}