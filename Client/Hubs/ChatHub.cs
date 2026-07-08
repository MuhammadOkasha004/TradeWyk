using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Tradewyk.Domain.Entities;
using Tradewyk.Infrastructure.Repositories;

namespace Tradewyk.Client.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly ChatMessageRepository _chatRepo;

        public ChatHub(ChatMessageRepository chatRepo)
        {
            _chatRepo = chatRepo;
        }

        public async Task SendMessage(int receiverId, string message)
        {
            var senderId = int.Parse(Context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (senderId == 0 || string.IsNullOrWhiteSpace(message)) return;

            var chatMessage = new ChatMessage
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                MessageText = message,
                SentAt = DateTime.UtcNow,
                IsRead = false
            };

            await _chatRepo.AddAsync(chatMessage);

            await Clients.User(receiverId.ToString()).SendAsync("ReceiveMessage", senderId, message, chatMessage.SentAt);
            await Clients.Caller.SendAsync("MessageSent", chatMessage.Id, receiverId, message, chatMessage.SentAt);
        }

        public async Task MarkAsRead(int messageId)
        {
            await _chatRepo.MarkAsReadAsync(messageId);
        }

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
        }
    }
}
