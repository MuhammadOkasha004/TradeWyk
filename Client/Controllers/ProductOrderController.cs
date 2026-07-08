using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Tradewyk.Domain.Entities;
using Tradewyk.Infrastructure.Repositories;

namespace Tradewyk.Client.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductOrderController : ControllerBase
    {
        private readonly ProductOrderRepository _repo;

        public ProductOrderController(ProductOrderRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var entities = await _repo.GetAllAsync();
                return Ok(entities);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[PRODUCTORDER API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[PRODUCTORDER API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[PRODUCTORDER API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpGet("{id}")]
        [Authorize]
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
                Console.Error.WriteLine($"[PRODUCTORDER API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[PRODUCTORDER API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[PRODUCTORDER API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Buyer")]
        public async Task<IActionResult> Create([FromBody] ProductOrder entity)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var id = await _repo.AddAsync(entity);
                return CreatedAtAction(nameof(GetById), new { id }, entity);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[PRODUCTORDER API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[PRODUCTORDER API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[PRODUCTORDER API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpGet("my")]
        [Authorize(Roles = "Buyer")]
        public async Task<IActionResult> GetMyOrders()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var entities = await _repo.GetByBuyerAsync(userId);
                return Ok(entities);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[PRODUCTORDER API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[PRODUCTORDER API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[PRODUCTORDER API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpGet("sales")]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> GetSales()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var entities = await _repo.GetBySellerAsync(userId);
                return Ok(entities);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[PRODUCTORDER API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[PRODUCTORDER API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[PRODUCTORDER API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            try
            {
                var existing = await _repo.GetByIdAsync(id);
                if (existing == null) return NotFound();
                await _repo.UpdateStatusAsync(id, status);
                return Ok(new { message = "Order status updated successfully" });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[PRODUCTORDER API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[PRODUCTORDER API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[PRODUCTORDER API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }
    }
}
