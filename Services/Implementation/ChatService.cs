using Microsoft.EntityFrameworkCore;
using QuickResolveAPI.Models;
using QuickResolveAPI.Models.Db;
using QuickResolveAPI.Services.Interface;

namespace QuickResolveAPI.Services.Implementation
{
    public class ChatService : IChatService
    {
        private readonly QuickResolveDb _context;

        public ChatService(QuickResolveDb context)
        {
            _context = context;
        }

        public async Task<Conversation> GetOrCreateConversationAsync(string sessionId, Guid apiKey)
        {
            var conversation = await _context.Conversations
                .FirstOrDefaultAsync(c => c.Customer.SessionId == sessionId && c.Account.ApiKey == apiKey && c.IsActive);

            if (conversation != null) return conversation;

            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.ApiKey == apiKey);
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.SessionId == sessionId);

            if (customer == null)
            {
                customer = new Customer { SessionId = sessionId, CreatedAt = DateTime.Now };
                _context.Customers.Add(customer);
            }

            conversation = new Conversation
            {
                AccountId = account.Id,
                Customer = customer,
                IsActive = true,
                LastMessageAt = DateTime.Now
            };

            _context.Conversations.Add(conversation);
            await _context.SaveChangesAsync();
            return conversation;
        }

        public async Task<Message> SaveMessageAsync(int conversationId, string senderType, string content)
        {
            var message = new Message
            {
                ConversationId = conversationId,
                SenderType = senderType,
                Content = content,
                TimeStamp = DateTime.Now
            };

            _context.Messages.Add(message);

            var conv = await _context.Conversations.FindAsync(conversationId);
            if (conv != null) conv.LastMessageAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return message;
        }

        public async Task<List<Message>> GetChatHistoryAsync(int conversationId)
        {
            return await _context.Messages
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.TimeStamp)
                .ToListAsync();
        }

        public async Task<bool> CloseConversationAsync(int conversationId)
        {
            var conv = await _context.Conversations.FindAsync(conversationId);
            if (conv == null) return false;

            conv.IsActive = false;
            return await _context.SaveChangesAsync() > 0;
        }
    }
}