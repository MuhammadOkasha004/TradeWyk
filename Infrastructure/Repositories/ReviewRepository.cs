using Microsoft.EntityFrameworkCore;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Infrastructure.Repositories
{
    public class ReviewRepository
    {
        private readonly AppDbContext _context;

        public ReviewRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Review?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Reviews
                    .Include(r => r.Reviewer)
                    .Include(r => r.Reviewee)
                    .FirstOrDefaultAsync(r => r.Id == id);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Review>> GetAllAsync()
        {
            try
            {
                return await _context.Reviews
                    .Include(r => r.Reviewer)
                    .Include(r => r.Reviewee)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetAllAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Review> AddAsync(Review review)
        {
            try
            {
                if (review.Rating < 1 || review.Rating > 5)
                    throw new Exception("Rating must be between 1 and 5.");

                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();
                return review;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in AddAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Review> UpdateAsync(int id, Review updated)
        {
            try
            {
                var review = await _context.Reviews.FindAsync(id);

                if (review == null)
                    throw new Exception("Review not found.");

                review.Rating = updated.Rating;
                review.Comment = updated.Comment;
                review.ReviewerId = updated.ReviewerId;
                review.RevieweeId = updated.RevieweeId;
                review.BookingId = updated.BookingId;
                review.ProductOrderId = updated.ProductOrderId;

                await _context.SaveChangesAsync();
                return review;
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
                var review = await _context.Reviews.FindAsync(id);

                if (review == null)
                    throw new Exception("Review not found.");

                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in DeleteAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Review>> GetByRevieweeAsync(int revieweeId)
        {
            try
            {
                return await _context.Reviews
                    .Include(r => r.Reviewer)
                    .Where(r => r.RevieweeId == revieweeId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByRevieweeAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Review>> GetByReviewerAsync(int reviewerId)
        {
            try
            {
                return await _context.Reviews
                    .Where(r => r.ReviewerId == reviewerId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByReviewerAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<double> GetAverageRatingAsync(int userId)
        {
            try
            {
                return await _context.Reviews
                    .Where(r => r.RevieweeId == userId)
                    .AverageAsync(r => (double)r.Rating);
            }
            catch (InvalidOperationException)
            {
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetAverageRatingAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Review>> GetByBookingAsync(int bookingId)
        {
            try
            {
                return await _context.Reviews
                    .Where(r => r.BookingId == bookingId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByBookingAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Review>> GetByUserIdAsync(int userId)
        {
            return await GetByReviewerAsync(userId);
        }

        public async Task<List<Review>> GetByProductOrderAsync(int productOrderId)
        {
            try
            {
                return await _context.Reviews
                    .Where(r => r.ProductOrderId == productOrderId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByProductOrderAsync: {ex.Message}");
                throw;
            }
        }
    }
}
