using Microsoft.EntityFrameworkCore;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Infrastructure.Repositories
{
    public class ProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Products
                    .Include(p => p.Images)
                    .Include(p => p.Category)
                    .Include(p => p.Seller)
                    .FirstOrDefaultAsync(p => p.Id == id);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Product>> GetAllAsync()
        {
            try
            {
                return await _context.Products
                    .Include(p => p.Images)
                    .Include(p => p.Category)
                    .Include(p => p.Seller)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetAllAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Product> AddAsync(Product product)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(product.Title))
                    throw new Exception("Product title cannot be empty.");

                if (product.Price <= 0)
                    throw new Exception("Product price must be greater than zero.");

                if (product.Stock < 0)
                    throw new Exception("Product stock cannot be negative.");

                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                return product;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in AddAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Product> UpdateAsync(int id, Product updated)
        {
            try
            {
                var product = await _context.Products
                    .Include(p => p.Images)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (product == null)
                    throw new Exception("Product not found.");

                product.Title = updated.Title;
                product.Description = updated.Description;
                product.Price = updated.Price;
                product.Stock = updated.Stock;
                product.ProductCategoryId = updated.ProductCategoryId;

                product.Images.Clear();
                if (updated.Images != null)
                {
                    foreach (var img in updated.Images)
                        product.Images.Add(new ProductImage { ImageUrl = img.ImageUrl });
                }

                await _context.SaveChangesAsync();
                return product;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in UpdateAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<int> GetTotalCountAsync()
        {
            try
            {
                return await _context.Products.CountAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetTotalCountAsync: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var product = await _context.Products
                    .Include(p => p.Bookings)
                    .Include(p => p.Favorites)
                    .Include(p => p.Orders)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (product == null)
                    throw new Exception("Product not found.");

                foreach (var booking in product.Bookings)
                    booking.ProductId = null;

                _context.Favorites.RemoveRange(product.Favorites);
                _context.ProductOrders.RemoveRange(product.Orders);

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in DeleteAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Product>> SearchAsync(string? keyword, int? categoryId, decimal? minPrice, decimal? maxPrice)
        {
            try
            {
                var query = _context.Products
                    .Include(p => p.Images)
                    .Include(p => p.Category)
                    .Include(p => p.Seller)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var kw = keyword.ToLower();
                    query = query.Where(p => p.Title.ToLower().Contains(kw) ||
                                             p.Description.ToLower().Contains(kw));
                }

                if (categoryId.HasValue)
                    query = query.Where(p => p.ProductCategoryId == categoryId.Value);

                if (minPrice.HasValue)
                    query = query.Where(p => p.Price >= minPrice.Value);

                if (maxPrice.HasValue)
                    query = query.Where(p => p.Price <= maxPrice.Value);

                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in SearchAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Product>> GetBySellerAsync(int sellerId)
        {
            try
            {
                return await _context.Products
                    .Include(p => p.Images)
                    .Where(p => p.SellerId == sellerId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetBySellerAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Product>> GetBySellerIdAsync(int sellerId)
        {
            return await GetBySellerAsync(sellerId);
        }

    }
}
