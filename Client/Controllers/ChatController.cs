using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tradewyk.Infrastructure.Repositories;

namespace Tradewyk.Client.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly ChatMessageRepository _repo;

        public ChatController(ChatMessageRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("conversation")]
        [Authorize]
        public async Task<IActionResult> GetConversation([FromQuery] int userId1, [FromQuery] int userId2)
        {
            try
            {
                var messages = await _repo.GetConversationAsync(userId1, userId2);
                return Ok(messages);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[CHAT API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[CHAT API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[CHAT API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpGet("unread-count/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetUnreadCount(int userId)
        {
            try
            {
                var count = await _repo.GetUnreadCountAsync(userId);
                return Ok(new { userId, unreadCount = count });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[CHAT API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[CHAT API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[CHAT API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpGet("recent/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetRecent(int userId)
        {
            try
            {
                var conversations = await _repo.GetRecentConversationsAsync(userId);
                return Ok(conversations);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[CHAT API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[CHAT API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[CHAT API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }
    }
}
