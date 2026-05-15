using Microsoft.EntityFrameworkCore;
using QuickResolveAPI.Models;
using QuickResolveAPI.Models.Db;
using QuickResolveAPI.Services.Interface;

namespace QuickResolveAPI.Services.Implementation
{
    public class AccountService : IAccountService
    {
        private readonly QuickResolveDb _context;

        public AccountService(QuickResolveDb context)
        {
            _context = context;
        }

        public async Task<Account> AuthenticateAsync(string email, string password)
        {
            return await _context.Accounts
                .FirstOrDefaultAsync(a => a.Email == email && a.PasswordHash == password);
        }

        public async Task<bool> IsApiKeyValidAsync(Guid apiKey)
        {
            return await _context.Accounts.AnyAsync(a => a.ApiKey == apiKey);
        }

        public async Task<List<Conversation>> GetAllActiveConversationsAsync(int accountId)
        {
            return await _context.Conversations
                .Include(c => c.Customer)
                .Where(c => c.AccountId == accountId && c.IsActive)
                .OrderByDescending(c => c.LastMessageAt)
                .ToListAsync();
        }

        public async Task<Account> RegisterShopAsync(Account account, string password)
        {
            account.PasswordHash = password;
            account.ApiKey = Guid.NewGuid();
            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();
            return account;
        }

        public async Task<bool> UpdateShopSettingsAsync(int accountId, string shopName)
        {
            var account = await _context.Accounts.FindAsync(accountId);
            if (account == null) return false;
            account.ShopName = shopName;
            return await _context.SaveChangesAsync() > 0;
        }
    }
}