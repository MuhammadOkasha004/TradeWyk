using Microsoft.EntityFrameworkCore;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Infrastructure.Repositories
{
    public class FavoriteRepository
    {
        private readonly AppDbContext _context;

        public FavoriteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Favorite?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Favorites.FindAsync(id);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Favorite>> GetAllAsync()
        {
            try
            {
                return await _context.Favorites.ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetAllAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Favorite> AddAsync(Favorite favorite)
        {
            try
            {
                _context.Favorites.Add(favorite);
                await _context.SaveChangesAsync();
                return favorite;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in AddAsync: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var favorite = await _context.Favorites.FindAsync(id);

                if (favorite == null)
                    throw new Exception("Favorite not found.");

                _context.Favorites.Remove(favorite);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in DeleteAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Favorite>> GetByUserAsync(int userId)
        {
            try
            {
                return await _context.Favorites
                    .Include(f => f.Product)
                        .ThenInclude(p => p.Images)
                    .Include(f => f.ProviderService)
                        .ThenInclude(ps => ps.Service)
                    .Where(f => f.UserId == userId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByUserAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Favorite>> GetByUserIdAsync(int userId)
        {
            try
            {
                return await _context.Favorites
                    .Include(f => f.Product)
                        .ThenInclude(p => p.Images)
                    .Include(f => f.ProviderService)
                        .ThenInclude(ps => ps.Service)
                    .Where(f => f.UserId == userId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByUserIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> CheckFavoriteAsync(int userId, int productId, int? serviceId)
        {
            try
            {
                return await _context.Favorites
                    .AnyAsync(f => f.UserId == userId &&
                                   f.ProductId == productId &&
                                   f.ProviderServiceId == serviceId);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in CheckFavoriteAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> IsFavoritedAsync(int userId, int? productId, int? providerServiceId)
        {
            try
            {
                return await _context.Favorites
                    .AnyAsync(f => f.UserId == userId &&
                                   f.ProductId == productId &&
                                   f.ProviderServiceId == providerServiceId);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in IsFavoritedAsync: {ex.Message}");
                throw;
            }
        }

        public async Task RemoveAsync(int userId, int? productId, int? providerServiceId)
        {
            try
            {
                var favorite = await _context.Favorites
                    .FirstOrDefaultAsync(f => f.UserId == userId &&
                                              f.ProductId == productId &&
                                              f.ProviderServiceId == providerServiceId);

                if (favorite == null)
                    throw new Exception("Favorite not found.");

                _context.Favorites.Remove(favorite);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in RemoveAsync: {ex.Message}");
                throw;
            }
        }
    }
}
