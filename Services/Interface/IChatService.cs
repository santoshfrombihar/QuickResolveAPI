using QuickResolveAPI.Models;

namespace QuickResolveAPI.Services.Interface
{
    public interface IChatService
    {
        Task<Conversation> GetOrCreateConversationAsync(string sessionId, Guid apiKey);
        Task<Message> SaveMessageAsync(int conversationId, string senderType, string content);
        Task<List<Message>> GetChatHistoryAsync(int conversationId);
        Task<bool> CloseConversationAsync(int conversationId);
    }
}