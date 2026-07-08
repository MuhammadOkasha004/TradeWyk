using Microsoft.EntityFrameworkCore;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Infrastructure.Repositories
{
    public class ProductCategoryRepository
    {
        private readonly AppDbContext _context;

        public ProductCategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductCategory>> GetAllAsync()
        {
            try
            {
                return await _context.ProductCategories.ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetAllAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<ProductCategory?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.ProductCategories.FindAsync(id);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<ProductCategory> AddAsync(ProductCategory category)
        {
            try
            {
                _context.ProductCategories.Add(category);
                await _context.SaveChangesAsync();
                return category;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in AddAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<ProductCategory> UpdateAsync(int id, ProductCategory updated)
        {
            try
            {
                var category = await _context.ProductCategories.FindAsync(id);

                if (category == null)
                    throw new Exception("Product category not found.");

                category.Name = updated.Name;
                category.Description = updated.Description;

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
                var category = await _context.ProductCategories.FindAsync(id);

                if (category == null)
                    throw new Exception("Product category not found.");

                _context.ProductCategories.Remove(category);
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
