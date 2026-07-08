using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tradewyk.Domain.Entities;
using Tradewyk.Infrastructure.Repositories;

namespace Tradewyk.Client.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Buyer")]
    public class BuyerDashboardController : ControllerBase
    {
        private readonly BookingRepository _bookingRepo;
        private readonly ProductOrderRepository _orderRepo;
        private readonly FavoriteRepository _favoriteRepo;

        public BuyerDashboardController(
            BookingRepository bookingRepo,
            ProductOrderRepository orderRepo,
            FavoriteRepository favoriteRepo)
        {
            _bookingRepo = bookingRepo;
            _orderRepo = orderRepo;
            _favoriteRepo = favoriteRepo;
        }

        [HttpGet("stats/{buyerId}")]
        public async Task<IActionResult> GetStats(int buyerId)
        {
            try
            {
                var totalBookings = (await _bookingRepo.GetByBuyerAsync(buyerId)).Count;
                var totalOrders = (await _orderRepo.GetByBuyerAsync(buyerId)).Count;
                var totalFavorites = (await _favoriteRepo.GetByUserAsync(buyerId)).Count;

                var pendingBookings = (await _bookingRepo.GetPendingByBuyerAsync(buyerId)).Count;

                return Ok(new
                {
                    totalBookings,
                    totalOrders,
                    totalFavorites,
                    pendingBookings
                });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[BUYERDASHBOARD API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[BUYERDASHBOARD API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[BUYERDASHBOARD API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpGet("recent-activity/{buyerId}")]
        public async Task<IActionResult> GetRecentActivity(int buyerId)
        {
            try
            {
                var bookings = (await _bookingRepo.GetByBuyerAsync(buyerId))
                    .Select(b => new { type = "booking", b.Id, b.CreatedAt, b.Status });
                var orders = (await _orderRepo.GetByBuyerAsync(buyerId))
                    .Select(o => new { type = "order", o.Id, o.CreatedAt, o.Status });

                var recent = bookings.Concat(orders)
                    .OrderByDescending(x => x.CreatedAt)
                    .Take(10)
                    .ToList();

                return Ok(recent);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[BUYERDASHBOARD API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[BUYERDASHBOARD API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[BUYERDASHBOARD API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }
    }
}
