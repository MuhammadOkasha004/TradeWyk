using Microsoft.EntityFrameworkCore;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Infrastructure.Repositories
{
    public class BookingRepository
    {
        private readonly AppDbContext _context;

        public BookingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Booking?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Bookings
                    .Include(b => b.Buyer)
                    .Include(b => b.ProviderService)
                        .ThenInclude(ps => ps.Service)
                    .Include(b => b.ProviderService)
                        .ThenInclude(ps => ps.Provider)
                    .Include(b => b.Product)
                        .ThenInclude(p => p.Seller)
                    .FirstOrDefaultAsync(b => b.Id == id);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Booking>> GetAllAsync()
        {
            try
            {
                return await _context.Bookings
                    .Include(b => b.Buyer)
                    .Include(b => b.ProviderService)
                        .ThenInclude(ps => ps.Service)
                    .Include(b => b.ProviderService)
                        .ThenInclude(ps => ps.Provider)
                    .Include(b => b.Product)
                        .ThenInclude(p => p.Seller)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetAllAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Booking> AddAsync(Booking booking)
        {
            try
            {
                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();
                return booking;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in AddAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Booking> UpdateAsync(int id, Booking updated)
        {
            try
            {
                var booking = await _context.Bookings.FindAsync(id);

                if (booking == null)
                    throw new Exception("Booking not found.");

                booking.BuyerId = updated.BuyerId;
                booking.ProviderServiceId = updated.ProviderServiceId;
                booking.ProductId = updated.ProductId;
                booking.Status = updated.Status;
                booking.BookingDate = updated.BookingDate;

                await _context.SaveChangesAsync();
                return booking;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in UpdateAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Booking>> GetByBuyerAsync(int buyerId)
        {
            try
            {
                return await _context.Bookings
                    .Include(b => b.ProviderService)
                        .ThenInclude(ps => ps.Service)
                    .Include(b => b.ProviderService)
                        .ThenInclude(ps => ps.Provider)
                    .Include(b => b.Product)
                        .ThenInclude(p => p.Seller)
                    .Where(b => b.BuyerId == buyerId)
                    .OrderByDescending(b => b.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByBuyerAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Booking>> GetByProviderAsync(int providerId)
        {
            try
            {
                return await _context.Bookings
                    .Include(b => b.Buyer)
                    .Include(b => b.ProviderService)
                        .ThenInclude(ps => ps.Service)
                    .Include(b => b.Product)
                        .ThenInclude(p => p.Seller)
                    .Where(b => b.ProviderService != null && b.ProviderService.ProviderId == providerId
                             || b.Product != null && b.Product.SellerId == providerId)
                    .OrderByDescending(b => b.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByProviderAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Booking>> GetByProviderAllAsync(int providerId)
        {
            try
            {
                return await _context.Bookings
                    .Include(b => b.Buyer)
                    .Include(b => b.ProviderService)
                        .ThenInclude(ps => ps.Service)
                    .Include(b => b.Product)
                        .ThenInclude(p => p.Seller)
                    .Where(b => b.ProviderService != null && b.ProviderService.ProviderId == providerId
                             || b.Product != null && b.Product.SellerId == providerId)
                    .OrderByDescending(b => b.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByProviderAllAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Booking>> GetPendingByProviderAsync(int providerId)
        {
            try
            {
                return await _context.Bookings
                    .Include(b => b.Buyer)
                    .Include(b => b.ProviderService)
                        .ThenInclude(ps => ps.Service)
                    .Include(b => b.Product)
                        .ThenInclude(p => p.Seller)
                    .Where(b => b.Status == "Pending" && (
                        b.ProviderService != null && b.ProviderService.ProviderId == providerId
                     || b.Product != null && b.Product.SellerId == providerId))
                    .OrderByDescending(b => b.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetPendingByProviderAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Booking>> GetPendingByBuyerAsync(int buyerId)
        {
            try
            {
                return await _context.Bookings
                    .Include(b => b.ProviderService)
                        .ThenInclude(ps => ps.Service)
                    .Include(b => b.ProviderService)
                        .ThenInclude(ps => ps.Provider)
                    .Include(b => b.Product)
                        .ThenInclude(p => p.Seller)
                    .Where(b => b.BuyerId == buyerId && b.Status == "Pending")
                    .OrderByDescending(b => b.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetPendingByBuyerAsync: {ex.Message}");
                throw;
            }
        }

        public async Task UpdateStatusAsync(int id, string status)
        {
            try
            {
                var booking = await _context.Bookings.FindAsync(id);

                if (booking == null)
                    throw new Exception("Booking not found.");

                booking.Status = status;
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in UpdateStatusAsync: {ex.Message}");
                throw;
            }
        }
    }
}
