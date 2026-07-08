using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tradewyk.Infrastructure.Repositories;

namespace Tradewyk.Client.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : ControllerBase
    {
        private readonly UserRepository _userRepo;
        private readonly ProductRepository _productRepo;
        private readonly BookingRepository _bookingRepo;
        private readonly ProductOrderRepository _orderRepo;
        private readonly ProviderServiceRepository _providerServiceRepo;

        public AdminDashboardController(
            UserRepository userRepo,
            ProductRepository productRepo,
            BookingRepository bookingRepo,
            ProductOrderRepository orderRepo,
            ProviderServiceRepository providerServiceRepo)
        {
            _userRepo = userRepo;
            _productRepo = productRepo;
            _bookingRepo = bookingRepo;
            _orderRepo = orderRepo;
            _providerServiceRepo = providerServiceRepo;
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            try
            {
                var totalUsers = (await _userRepo.GetAllAsync()).Count;
                var totalProducts = await _productRepo.GetTotalCountAsync();
                var totalBookings = (await _bookingRepo.GetAllAsync()).Count;
                var totalOrders = (await _orderRepo.GetAllAsync()).Count;
                var totalServices = (await _providerServiceRepo.GetAllAsync()).Count;

                return Ok(new
                {
                    totalUsers,
                    totalProducts,
                    totalBookings,
                    totalOrders,
                    totalServices
                });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[ADMINDASHBOARD API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[ADMINDASHBOARD API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[ADMINDASHBOARD API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpGet("recent-users")]
        public async Task<IActionResult> GetRecentUsers()
        {
            try
            {
                var users = await _userRepo.GetAllAsync();
                var recent = users.OrderByDescending(u => u.CreatedAt).Take(10).ToList();
                return Ok(recent);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[ADMINDASHBOARD API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[ADMINDASHBOARD API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[ADMINDASHBOARD API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpGet("recent-listings")]
        public async Task<IActionResult> GetRecentListings()
        {
            try
            {
                var products = await _productRepo.GetAllAsync();
                var recent = products.OrderByDescending(p => p.CreatedAt).Take(10).ToList();
                return Ok(recent);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[ADMINDASHBOARD API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[ADMINDASHBOARD API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[ADMINDASHBOARD API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }
    }
}
