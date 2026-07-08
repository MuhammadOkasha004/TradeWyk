using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tradewyk.Infrastructure.Repositories;

namespace Tradewyk.Client.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ManageUsersController : ControllerBase
    {
        private readonly UserRepository _repo;

        public ManageUsersController(UserRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var entities = await _repo.GetAllAsync();
                return Ok(entities);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[MANAGEUSERS API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[MANAGEUSERS API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[MANAGEUSERS API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var entity = await _repo.GetByIdAsync(id);
                if (entity == null) return NotFound();
                return Ok(entity);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[MANAGEUSERS API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[MANAGEUSERS API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[MANAGEUSERS API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpPut("{id}/suspend")]
        public async Task<IActionResult> Suspend(int id)
        {
            try
            {
                var existing = await _repo.GetByIdAsync(id);
                if (existing == null) return NotFound();
                existing.IsSuspended = true;
                await _repo.UpdateAsync(id, existing);
                return Ok(new { message = "User suspended successfully" });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[MANAGEUSERS API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[MANAGEUSERS API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[MANAGEUSERS API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpPut("{id}/unsuspend")]
        public async Task<IActionResult> Unsuspend(int id)
        {
            try
            {
                var existing = await _repo.GetByIdAsync(id);
                if (existing == null) return NotFound();
                existing.IsSuspended = false;
                await _repo.UpdateAsync(id, existing);
                return Ok(new { message = "User unsuspended successfully" });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[MANAGEUSERS API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[MANAGEUSERS API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[MANAGEUSERS API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var existing = await _repo.GetByIdAsync(id);
                if (existing == null) return NotFound();
                await _repo.DeleteAsync(id);
                return Ok(new { message = "User deleted successfully" });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[MANAGEUSERS API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[MANAGEUSERS API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[MANAGEUSERS API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }
    }
}
