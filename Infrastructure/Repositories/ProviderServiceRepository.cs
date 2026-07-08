using Microsoft.EntityFrameworkCore;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Infrastructure.Repositories
{
    public class ProviderServiceRepository
    {
        private readonly AppDbContext _context;

        public ProviderServiceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProviderService?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.ProviderServices
                    .Include(ps => ps.Provider)
                    .Include(ps => ps.Service)
                    .Include(ps => ps.PortfolioImages)
                    .FirstOrDefaultAsync(ps => ps.Id == id);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<ProviderService>> GetAllAsync()
        {
            try
            {
                return await _context.ProviderServices
                    .Include(ps => ps.Provider)
                    .Include(ps => ps.Service)
                    .Include(ps => ps.PortfolioImages)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetAllAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<ProviderService> AddAsync(ProviderService ps)
        {
            try
            {
                if (ps.DeliveryTimeInDays < 1 || ps.DeliveryTimeInDays > 365)
                    throw new Exception("Delivery time must be between 1 and 365 days.");

                if (ps.Price <= 0)
                    throw new Exception("Price must be greater than zero.");

                _context.ProviderServices.Add(ps);
                await _context.SaveChangesAsync();
                return ps;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in AddAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<ProviderService> UpdateAsync(int id, ProviderService updated)
        {
            try
            {
                var ps = await _context.ProviderServices
                    .Include(x => x.PortfolioImages)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (ps == null)
                    throw new Exception("Provider service not found.");

                ps.ProviderId = updated.ProviderId;
                ps.ServiceId = updated.ServiceId;
                ps.Price = updated.Price;
                ps.Description = updated.Description;
                ps.DeliveryTimeInDays = updated.DeliveryTimeInDays;
                ps.IsAvailable = updated.IsAvailable;

                ps.PortfolioImages.Clear();
                if (updated.PortfolioImages != null)
                {
                    foreach (var img in updated.PortfolioImages)
                        ps.PortfolioImages.Add(new PortfolioImage { ImageUrl = img.ImageUrl });
                }

                await _context.SaveChangesAsync();
                return ps;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in UpdateAsync: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var ps = await _context.ProviderServices
                    .Include(ps => ps.Bookings)
                    .Include(ps => ps.Favorites)
                    .FirstOrDefaultAsync(ps => ps.Id == id);

                if (ps == null)
                    throw new Exception("Provider service not found.");

                foreach (var booking in ps.Bookings)
                    booking.ProviderServiceId = null;

                _context.Favorites.RemoveRange(ps.Favorites);

                _context.ProviderServices.Remove(ps);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in DeleteAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<ProviderService>> SearchAsync(string? keyword, int? categoryId, decimal? minPrice, decimal? maxPrice)
        {
            try
            {
                var query = _context.ProviderServices
                    .Include(ps => ps.Provider)
                    .Include(ps => ps.Service)
                    .Include(ps => ps.PortfolioImages)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var kw = keyword.ToLower();
                    query = query.Where(ps => ps.Service.Name.ToLower().Contains(kw) ||
                                              ps.Description.ToLower().Contains(kw));
                }

                if (categoryId.HasValue)
                    query = query.Where(ps => ps.Service.ServiceCategoryId == categoryId.Value);

                if (minPrice.HasValue)
                    query = query.Where(ps => ps.Price >= minPrice.Value);

                if (maxPrice.HasValue)
                    query = query.Where(ps => ps.Price <= maxPrice.Value);

                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in SearchAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<ProviderService>> GetByProviderAsync(int providerId)
        {
            try
            {
                return await _context.ProviderServices
                    .Include(ps => ps.Service)
                    .Include(ps => ps.PortfolioImages)
                    .Where(ps => ps.ProviderId == providerId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByProviderAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<ProviderService>> GetByProviderIdAsync(int providerId)
        {
            return await GetByProviderAsync(providerId);
        }

        public async Task<List<ProviderService>> GetAvailableAsync()
        {
            try
            {
                return await _context.ProviderServices
                    .Include(ps => ps.Provider)
                    .Include(ps => ps.Service)
                    .Include(ps => ps.PortfolioImages)
                    .Where(ps => ps.IsAvailable)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetAvailableAsync: {ex.Message}");
                throw;
            }
        }

    }
}
