using Microsoft.EntityFrameworkCore;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Infrastructure.Repositories
{
    public class ChatMessageRepository
    {
        private readonly AppDbContext _context;

        public ChatMessageRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ChatMessage?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.ChatMessages.FindAsync(id);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<ChatMessage> AddAsync(ChatMessage message)
        {
            try
            {
                _context.ChatMessages.Add(message);
                await _context.SaveChangesAsync();
                return message;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in AddAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<ChatMessage>> GetConversationAsync(int userId1, int userId2)
        {
            try
            {
                return await _context.ChatMessages
                    .Include(cm => cm.Sender)
                    .Include(cm => cm.Receiver)
                    .Where(cm => (cm.SenderId == userId1 && cm.ReceiverId == userId2) ||
                                 (cm.SenderId == userId2 && cm.ReceiverId == userId1))
                    .OrderBy(cm => cm.SentAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetConversationAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            try
            {
                return await _context.ChatMessages
                    .CountAsync(cm => cm.ReceiverId == userId && !cm.IsRead);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetUnreadCountAsync: {ex.Message}");
                throw;
            }
        }

        public async Task MarkAsReadAsync(int messageId)
        {
            try
            {
                var message = await _context.ChatMessages.FindAsync(messageId);

                if (message == null)
                    throw new Exception("Chat message not found.");

                message.IsRead = true;
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in MarkAsReadAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<ChatMessage>> GetRecentConversationsAsync(int userId)
        {
            try
            {
                var latestMessages = await _context.ChatMessages
                    .Include(cm => cm.Sender)
                    .Include(cm => cm.Receiver)
                    .Where(cm => cm.SenderId == userId || cm.ReceiverId == userId)
                    .GroupBy(cm => cm.SenderId == userId ? cm.ReceiverId : cm.SenderId)
                    .Select(g => g.OrderByDescending(cm => cm.SentAt).First())
                    .ToListAsync();

                return latestMessages;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetRecentConversationsAsync: {ex.Message}");
                throw;
            }
        }
    }
}
