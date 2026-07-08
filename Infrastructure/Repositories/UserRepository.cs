using Microsoft.EntityFrameworkCore;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Infrastructure.Repositories
{
    public class UserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Users.FindAsync(id);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            try
            {
                return await _context.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByEmailAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<User>> GetAllAsync()
        {
            try
            {
                return await _context.Users.ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetAllAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<User> RegisterAsync(User user)
        {
            try
            {
                var existing = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == user.Email.ToLower());

                if (existing != null)
                    throw new Exception("A user with this email already exists.");

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return user;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in RegisterAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<User> UpdateAsync(int id, User updated)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);

                if (user == null)
                    throw new Exception("User not found.");

                user.Email = updated.Email;
                user.FullName = updated.FullName;
                user.PasswordHash = updated.PasswordHash;
                user.Role = updated.Role;
                user.IsSuspended = updated.IsSuspended;

                await _context.SaveChangesAsync();
                return user;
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
                var user = await _context.Users.FindAsync(id);

                if (user == null)
                    throw new Exception("User not found.");

                _context.Users.Remove(user);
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
