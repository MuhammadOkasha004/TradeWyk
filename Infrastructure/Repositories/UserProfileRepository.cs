using Microsoft.EntityFrameworkCore;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Infrastructure.Repositories
{
    public class UserProfileRepository
    {
        private readonly AppDbContext _context;

        public UserProfileRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserProfile?> GetByUserIdAsync(int userId)
        {
            try
            {
                return await _context.UserProfiles
                    .FirstOrDefaultAsync(up => up.UserId == userId);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in GetByUserIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<UserProfile> UpsertAsync(UserProfile profile)
        {
            try
            {
                if (profile == null)
                    throw new ArgumentNullException(nameof(profile));

                var existing = await _context.UserProfiles
                    .FirstOrDefaultAsync(up => up.UserId == profile.UserId);

                UserProfile tracked;
                if (existing == null)
                {
                    Console.WriteLine($"[PROFILE REPO] No existing profile for UserId={profile.UserId}; adding new row.");
                    tracked = new UserProfile
                    {
                        UserId = profile.UserId,
                        Bio = profile.Bio,
                        ProfilePictureUrl = profile.ProfilePictureUrl,
                        Location = profile.Location,
                        Skills = profile.Skills,
                        ContactInfo = profile.ContactInfo,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.UserProfiles.Add(tracked);
                }
                else
                {
                    Console.WriteLine($"[PROFILE REPO] Existing profile found (Id={existing.Id}) for UserId={profile.UserId}; updating tracked instance.");
                    tracked = existing;
                    tracked.Bio = profile.Bio;
                    tracked.ProfilePictureUrl = profile.ProfilePictureUrl;
                    tracked.Location = profile.Location;
                    tracked.Skills = profile.Skills;
                    tracked.ContactInfo = profile.ContactInfo;
                }

                var rows = await _context.SaveChangesAsync();
                Console.WriteLine($"[PROFILE REPO] SaveChangesAsync affected {rows} row(s) for UserId={profile.UserId}.");
                if (rows == 0)
                    throw new Exception($"SaveChangesAsync affected 0 rows for UserId={profile.UserId}; profile was not persisted.");

                return tracked;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in UpsertAsync: {ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"Error in UpsertAsync (inner): {ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                throw;
            }
        }
    }
}
