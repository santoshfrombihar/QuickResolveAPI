using Microsoft.AspNetCore.SignalR;
using QuickResolveAPI.Hubs;
using QuickResolveAPI.Services.Interface;

namespace QuickResolveAPI.Services.Implementation
{
    public class NotificationService : INotificationService
    {
        private readonly IHubContext<ChatHub> _hubContext;

        public NotificationService(IHubContext<ChatHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task NotifyNewMessageAsync(int conversationId, string senderType, string message)
        {
            await _hubContext.Clients.Group(conversationId.ToString())
                .SendAsync("ReceiveMessage", senderType, message);
        }

        public async Task NotifyAdminNewChatAsync(int accountId, int conversationId)
        {
            await _hubContext.Clients.User(accountId.ToString())
                .SendAsync("NewChatAlert", conversationId);
        }

        public async Task NotifyPresenceStatusAsync(int userId, bool isOnline)
        {
            await _hubContext.Clients.All.SendAsync("UserStatusChanged", userId, isOnline);
        }
    }
}