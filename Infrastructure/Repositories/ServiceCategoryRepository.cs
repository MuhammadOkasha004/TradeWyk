using Microsoft.EntityFrameworkCore;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Infrastructure.Repositories
{
    public class ServiceCategoryRepository
    {
        private readonly AppDbContext _context;

        public ServiceCategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ServiceCategory>> GetAllAsync()
        {
            try
            {
                return await _context.ServiceCategories.ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetAllAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<ServiceCategory?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.ServiceCategories.FindAsync(id);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<ServiceCategory> AddAsync(ServiceCategory category)
        {
            try
            {
                _context.ServiceCategories.Add(category);
                await _context.SaveChangesAsync();
                return category;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in AddAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<ServiceCategory> UpdateAsync(int id, ServiceCategory updated)
        {
            try
            {
                var category = await _context.ServiceCategories.FindAsync(id);

                if (category == null)
                    throw new Exception("Service category not found.");

                category.Name = updated.Name;

                await _context.SaveChangesAsync();
                return category;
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
                var category = await _context.ServiceCategories.FindAsync(id);

                if (category == null)
                    throw new Exception("Service category not found.");

                _context.ServiceCategories.Remove(category);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in DeleteAsync: {ex.Message}");
                throw;
            }
        }
    }
}
