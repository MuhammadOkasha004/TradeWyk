using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Tradewyk.Client.Hubs;
using Tradewyk.Domain.Entities;
using Tradewyk.Domain.Rules;
using Tradewyk.Infrastructure.Repositories;

namespace Tradewyk.Client.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly BookingRepository _repo;
        private readonly NotificationRepository _notifRepo;
        private readonly ProviderServiceRepository _psRepo;
        private readonly ProductRepository _productRepo;
        private readonly IHubContext<NotificationHub> _hubContext;

        public BookingController(
            BookingRepository repo,
            NotificationRepository notifRepo,
            ProviderServiceRepository psRepo,
            ProductRepository productRepo,
            IHubContext<NotificationHub> hubContext)
        {
            _repo = repo;
            _notifRepo = notifRepo;
            _psRepo = psRepo;
            _productRepo = productRepo;
            _hubContext = hubContext;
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
                Console.Error.WriteLine($"[BOOKING API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[BOOKING API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[BOOKING API ERROR] StackTrace={ex.StackTrace}");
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
                Console.Error.WriteLine($"[BOOKING API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[BOOKING API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[BOOKING API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Buyer")]
        public async Task<IActionResult> Create([FromBody] Booking entity)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);

                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                entity.BuyerId = userId;
                entity.Status = BookingStatuses.Pending;
                entity.CreatedAt = DateTime.UtcNow;
                entity.BookingDate = DateTime.SpecifyKind(entity.BookingDate, DateTimeKind.Utc);

                string itemName = "";
                int sellerId = 0;

                if (entity.ProviderServiceId.HasValue)
                {
                    var ps = await _psRepo.GetByIdAsync(entity.ProviderServiceId.Value);
                    if (ps == null)
                        return BadRequest(new { message = "Service not found." });
                    sellerId = ps.ProviderId;
                    itemName = ps.Service?.Name ?? "Service";
                }
                else if (entity.ProductId.HasValue)
                {
                    var product = await _productRepo.GetByIdAsync(entity.ProductId.Value);
                    if (product == null)
                        return BadRequest(new { message = "Product not found." });
                    sellerId = product.SellerId;
                    itemName = product.Title;
                }
                else
                {
                    return BadRequest(new { message = "Either ServiceId or ProductId is required." });
                }

                var created = await _repo.AddAsync(entity);

                var notif = new Notification
                {
                    UserId = sellerId,
                    Type = NotificationTypes.Booking,
                    Message = $"New booking request for {itemName}"
                };
                await _notifRepo.AddAsync(notif);

                await _hubContext.Clients.User(sellerId.ToString()).SendAsync("ReceiveNotification", notif);

                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[BOOKING API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[BOOKING API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[BOOKING API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpGet("my")]
        [Authorize(Roles = "Buyer")]
        public async Task<IActionResult> GetMyBookings()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var entities = await _repo.GetByBuyerAsync(userId);
                return Ok(entities);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[BOOKING API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[BOOKING API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[BOOKING API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpGet("requests")]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> GetRequests()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var entities = await _repo.GetPendingByProviderAsync(userId);
                return Ok(entities);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[BOOKING API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[BOOKING API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[BOOKING API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpGet("requests/all")]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> GetAllRequests()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var entities = await _repo.GetByProviderAllAsync(userId);
                return Ok(entities);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[BOOKING API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[BOOKING API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[BOOKING API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpPut("{id}/status")]
        [Authorize]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var isBuyer = User.IsInRole("Buyer");
                var isSeller = User.IsInRole("Seller");

                var booking = await _repo.GetByIdAsync(id);
                if (booking == null) return NotFound();

                string itemName = booking.ProviderService?.Service?.Name
                    ?? booking.Product?.Title
                    ?? "Booking";

                if (isBuyer)
                {
                    if (booking.BuyerId != userId)
                        return Forbid();

                    if (status == BookingStatuses.Cancelled)
                    {
                        if (booking.Status != BookingStatuses.Pending && booking.Status != BookingStatuses.Confirmed)
                            return BadRequest(new { message = "Can only cancel Pending or Confirmed bookings." });

                        int sellerId = booking.ProviderService?.ProviderId
                            ?? booking.Product?.SellerId
                            ?? 0;
                        if (sellerId > 0)
                        {
                            var notif = new Notification
                            {
                                UserId = sellerId,
                                Type = NotificationTypes.Booking,
                                Message = $"Booking for {itemName} was cancelled by the buyer."
                            };
                            await _notifRepo.AddAsync(notif);
                            await _hubContext.Clients.User(sellerId.ToString()).SendAsync("ReceiveNotification", notif);
                        }
                    }
                    else
                    {
                        return BadRequest(new { message = "Buyer can only cancel bookings." });
                    }
                }
                else if (isSeller)
                {
                    int sellerId = booking.ProviderService?.ProviderId
                        ?? booking.Product?.SellerId
                        ?? 0;
                    if (sellerId != userId)
                        return Forbid();

                    if (status == BookingStatuses.Confirmed && booking.Status != BookingStatuses.Pending)
                        return BadRequest(new { message = "Can only accept Pending bookings." });
                    if (status == BookingStatuses.Rejected && booking.Status != BookingStatuses.Pending)
                        return BadRequest(new { message = "Can only reject Pending bookings." });
                    if (status == BookingStatuses.Cancelled && booking.Status != BookingStatuses.Confirmed)
                        return BadRequest(new { message = "Can only cancel Confirmed bookings." });
                    if (status == BookingStatuses.Completed && booking.Status != BookingStatuses.Confirmed)
                        return BadRequest(new { message = "Can only complete Confirmed bookings." });

                    int targetUserId = booking.BuyerId;
                    Notification? statusNotif = null;

                    if (status == BookingStatuses.Confirmed)
                    {
                        statusNotif = new Notification
                        {
                            UserId = booking.BuyerId,
                            Type = NotificationTypes.Booking,
                            Message = $"Your booking for {itemName} was accepted."
                        };
                    }
                    else if (status == BookingStatuses.Rejected)
                    {
                        statusNotif = new Notification
                        {
                            UserId = booking.BuyerId,
                            Type = NotificationTypes.Booking,
                            Message = $"Your booking for {itemName} was rejected."
                        };
                    }
                    else if (status == BookingStatuses.Cancelled)
                    {
                        statusNotif = new Notification
                        {
                            UserId = booking.BuyerId,
                            Type = NotificationTypes.Booking,
                            Message = $"Booking for {itemName} was cancelled by the seller."
                        };
                    }

                    if (statusNotif != null)
                    {
                        await _notifRepo.AddAsync(statusNotif);
                        await _hubContext.Clients.User(targetUserId.ToString()).SendAsync("ReceiveNotification", statusNotif);
                    }
                }
                else
                {
                    return Forbid();
                }

                await _repo.UpdateStatusAsync(id, status);
                return Ok(new { message = "Booking status updated successfully" });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[BOOKING API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[BOOKING API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[BOOKING API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }
    }
}
