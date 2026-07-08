using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tradewyk.Domain.Entities;
using Tradewyk.Infrastructure.Repositories;

namespace Tradewyk.Client.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly NotificationRepository _repo;

        public NotificationController(NotificationRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("user/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetByUser(int userId)
        {
            try
            {
                var entities = (await _repo.GetAllAsync()).Where(n => n.UserId == userId);
                return Ok(entities);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[NOTIFICATION API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[NOTIFICATION API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[NOTIFICATION API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpGet("unread/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetUnread(int userId)
        {
            try
            {
                var entities = (await _repo.GetAllAsync()).Where(n => n.UserId == userId && !n.IsRead);
                return Ok(entities);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[NOTIFICATION API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[NOTIFICATION API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[NOTIFICATION API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpPut("{id}/read")]
        [Authorize]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            try
            {
                await _repo.MarkAsReadAsync(id);
                return Ok(new { message = "Notification marked as read" });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[NOTIFICATION API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[NOTIFICATION API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[NOTIFICATION API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpPut("read-all/{userId}")]
        [Authorize]
        public async Task<IActionResult> MarkAllAsRead(int userId)
        {
            try
            {
                await _repo.MarkAllAsReadAsync(userId);
                return Ok(new { message = "All notifications marked as read" });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[NOTIFICATION API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[NOTIFICATION API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[NOTIFICATION API ERROR] StackTrace={ex.StackTrace}");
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
                Console.Error.WriteLine($"[NOTIFICATION API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[NOTIFICATION API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[NOTIFICATION API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }
    }
}
