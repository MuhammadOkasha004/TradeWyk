using Microsoft.EntityFrameworkCore;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Infrastructure.Repositories
{
    public class ProductOrderRepository
    {
        private readonly AppDbContext _context;

        public ProductOrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProductOrder?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.ProductOrders
                    .Include(po => po.Buyer)
                    .Include(po => po.Product)
                        .ThenInclude(p => p.Images)
                    .FirstOrDefaultAsync(po => po.Id == id);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<ProductOrder>> GetAllAsync()
        {
            try
            {
                return await _context.ProductOrders
                    .Include(po => po.Buyer)
                    .Include(po => po.Product)
                        .ThenInclude(p => p.Images)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetAllAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<ProductOrder> AddAsync(ProductOrder order)
        {
            try
            {
                if (order.Quantity <= 0)
                    throw new Exception("Quantity must be greater than zero.");

                if (order.TotalPrice < 0)
                    throw new Exception("Total price cannot be negative.");

                _context.ProductOrders.Add(order);
                await _context.SaveChangesAsync();
                return order;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in AddAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<ProductOrder> UpdateAsync(int id, ProductOrder updated)
        {
            try
            {
                var order = await _context.ProductOrders.FindAsync(id);

                if (order == null)
                    throw new Exception("Product order not found.");

                order.BuyerId = updated.BuyerId;
                order.ProductId = updated.ProductId;
                order.Quantity = updated.Quantity;
                order.TotalPrice = updated.TotalPrice;
                order.Status = updated.Status;

                await _context.SaveChangesAsync();
                return order;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in UpdateAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<ProductOrder>> GetByBuyerAsync(int buyerId)
        {
            try
            {
                return await _context.ProductOrders
                    .Include(po => po.Product)
                        .ThenInclude(p => p.Images)
                    .Where(po => po.BuyerId == buyerId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByBuyerAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<ProductOrder>> GetBySellerAsync(int sellerId)
        {
            try
            {
                return await _context.ProductOrders
                    .Include(po => po.Buyer)
                    .Include(po => po.Product)
                    .Where(po => po.Product.SellerId == sellerId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetBySellerAsync: {ex.Message}");
                throw;
            }
        }

        public async Task UpdateStatusAsync(int id, string status)
        {
            try
            {
                var order = await _context.ProductOrders.FindAsync(id);

                if (order == null)
                    throw new Exception("Product order not found.");

                order.Status = status;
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
