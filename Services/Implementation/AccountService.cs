using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using QuickResolveAPI.Models;
using QuickResolveAPI.Models.Db;
using QuickResolveAPI.Services.Interface;

namespace QuickResolveAPI.Services.Implementation
{
    public class AccountService : IAccountService
    {
        private readonly QuickResolveDb _context;
        private readonly ILogger<AccountService> _logger;

        public AccountService(QuickResolveDb context, ILogger<AccountService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Hash password using PBKDF2
        private string HashPassword(string password)
        {
            using (var rng = new Rfc2898DeriveBytes(password, 16, 10000, HashAlgorithmName.SHA256))
            {
                byte[] salt = rng.Salt;
                byte[] hash = rng.GetBytes(32);

                byte[] hashWithSalt = new byte[48];
                Array.Copy(salt, 0, hashWithSalt, 0, 16);
                Array.Copy(hash, 0, hashWithSalt, 16, 32);

                return Convert.ToBase64String(hashWithSalt);
            }
        }

        // Verify password
        private bool VerifyPassword(string password, string hash)
        {
            byte[] hashWithSalt = Convert.FromBase64String(hash);
            byte[] salt = new byte[16];
            Array.Copy(hashWithSalt, 0, salt, 0, 16);

            using (var rng = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256))
            {
                byte[] hash2 = rng.GetBytes(32);
                for (int i = 0; i < 32; i++)
                {
                    if (hashWithSalt[i + 16] != hash2[i])
                        return false;
                }
            }
            return true;
        }

        public async Task<Account> AuthenticateAsync(string email, string password)
        {
            try
            {
                var account = await _context.Accounts
                    .FirstOrDefaultAsync(a => a.Email.ToLower() == email.ToLower());

                if (account == null || !VerifyPassword(password, account.PasswordHash))
                {
                    _logger.LogWarning("Authentication failed for email: {Email}", email);
                    return null;
                }

                return account;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during authentication for email: {Email}", email);
                throw;
            }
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
            try
            {
                // Check for duplicate email
                var existingAccount = await _context.Accounts
                    .FirstOrDefaultAsync(a => a.Email.ToLower() == account.Email.ToLower());

                if (existingAccount != null)
                {
                    _logger.LogWarning("Registration attempt with existing email: {Email}", account.Email);
                    return null;
                }

                // Validate inputs
                if (string.IsNullOrWhiteSpace(account.ShopName) || string.IsNullOrWhiteSpace(password))
                {
                    _logger.LogWarning("Invalid registration data provided");
                    return null;
                }

                account.PasswordHash = HashPassword(password);
                account.ApiKey = Guid.NewGuid();
                account.Email = account.Email.ToLower(); // Store emails in lowercase

                _context.Accounts.Add(account);
                await _context.SaveChangesAsync();

                _logger.LogInformation("New shop registered successfully: {ShopName} ({Email})", 
                    account.ShopName, account.Email);

                return account;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during shop registration for: {ShopName}", account.ShopName);
                throw;
            }
        }

        public async Task<bool> UpdateShopSettingsAsync(int accountId, string shopName)
        {
            try
            {
                var account = await _context.Accounts.FindAsync(accountId);
                if (account == null)
                {
                    _logger.LogWarning("Account not found: {AccountId}", accountId);
                    return false;
                }

                account.ShopName = shopName;
                var result = await _context.SaveChangesAsync() > 0;

                if (result)
                    _logger.LogInformation("Shop settings updated for account: {AccountId}", accountId);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating shop settings for account: {AccountId}", accountId);
                throw;
            }
        }
    }
}