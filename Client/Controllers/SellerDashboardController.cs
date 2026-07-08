using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tradewyk.Domain.Entities;
using Tradewyk.Infrastructure.Repositories;

namespace Tradewyk.Client.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Seller")]
    public class SellerDashboardController : ControllerBase
    {
        private readonly ProductRepository _productRepo;
        private readonly ProviderServiceRepository _providerServiceRepo;
        private readonly BookingRepository _bookingRepo;
        private readonly ProductOrderRepository _orderRepo;

        public SellerDashboardController(
            ProductRepository productRepo,
            ProviderServiceRepository providerServiceRepo,
            BookingRepository bookingRepo,
            ProductOrderRepository orderRepo)
        {
            _productRepo = productRepo;
            _providerServiceRepo = providerServiceRepo;
            _bookingRepo = bookingRepo;
            _orderRepo = orderRepo;
        }

        [HttpGet("stats/{sellerId}")]
        public async Task<IActionResult> GetStats(int sellerId)
        {
            try
            {
                var totalProducts = (await _productRepo.GetBySellerAsync(sellerId)).Count;
                var totalServices = (await _providerServiceRepo.GetByProviderAsync(sellerId)).Count;
                var totalBookings = (await _bookingRepo.GetByProviderAsync(sellerId)).Count;
                var totalOrders = (await _orderRepo.GetBySellerAsync(sellerId)).Count;

                var pendingBookings = (await _bookingRepo.GetPendingByProviderAsync(sellerId)).Count;

                return Ok(new
                {
                    totalProducts,
                    totalServices,
                    totalBookings,
                    totalOrders,
                    pendingBookings
                });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[SELLERDASHBOARD API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[SELLERDASHBOARD API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[SELLERDASHBOARD API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpGet("recent-activity/{sellerId}")]
        public async Task<IActionResult> GetRecentActivity(int sellerId)
        {
            try
            {
                var products = (await _productRepo.GetBySellerAsync(sellerId))
                    .Select(p => new { type = "product", p.Id, p.CreatedAt, status = "" });
                var bookings = (await _bookingRepo.GetByProviderAsync(sellerId))
                    .Select(b => new { type = "booking", b.Id, b.CreatedAt, status = b.Status ?? "" });
                var orders = (await _orderRepo.GetBySellerAsync(sellerId))
                    .Select(o => new { type = "order", o.Id, o.CreatedAt, status = o.Status ?? "" });

                var recent = bookings.Concat(orders).Concat(products)
                    .OrderByDescending(x => x.CreatedAt)
                    .Take(10)
                    .ToList();

                return Ok(recent);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[SELLERDASHBOARD API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[SELLERDASHBOARD API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[SELLERDASHBOARD API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }
    }
}
