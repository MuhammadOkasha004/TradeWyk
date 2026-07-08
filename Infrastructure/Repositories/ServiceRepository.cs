using Microsoft.EntityFrameworkCore;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Infrastructure.Repositories
{
    public class ServiceRepository
    {
        private readonly AppDbContext _context;

        public ServiceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Service?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Services
                    .Include(s => s.ServiceCategory)
                    .FirstOrDefaultAsync(s => s.Id == id);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Service>> GetAllAsync()
        {
            try
            {
                return await _context.Services
                    .Include(s => s.ServiceCategory)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetAllAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Service> AddAsync(Service service)
        {
            try
            {
                _context.Services.Add(service);
                await _context.SaveChangesAsync();
                return service;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in AddAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Service> UpdateAsync(int id, Service updated)
        {
            try
            {
                var service = await _context.Services.FindAsync(id);

                if (service == null)
                    throw new Exception("Service not found.");

                service.Name = updated.Name;
                service.Description = updated.Description;
                service.ServiceCategoryId = updated.ServiceCategoryId;

                await _context.SaveChangesAsync();
                return service;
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
                var service = await _context.Services.FindAsync(id);

                if (service == null)
                    throw new Exception("Service not found.");

                _context.Services.Remove(service);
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
