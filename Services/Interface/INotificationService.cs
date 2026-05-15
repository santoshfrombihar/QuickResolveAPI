namespace QuickResolveAPI.Services.Interface
{
    public interface INotificationService
    {
        Task NotifyNewMessageAsync(int conversationId, string senderType, string message);
        Task NotifyAdminNewChatAsync(int accountId, int conversationId);
        Task NotifyPresenceStatusAsync(int userId, bool isOnline);
    }
}