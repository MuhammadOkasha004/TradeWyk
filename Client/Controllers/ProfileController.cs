using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Tradewyk.Domain.Entities;
using Tradewyk.Infrastructure.Repositories;

namespace Tradewyk.Client.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfileController : ControllerBase
    {
        private readonly UserProfileRepository _profileRepo;
        private readonly UserRepository _userRepo;

        public ProfileController(UserProfileRepository profileRepo, UserRepository userRepo)
        {
            _profileRepo = profileRepo;
            _userRepo = userRepo;
        }

        [HttpGet("{userId}")]
        [Authorize]
        public async Task<IActionResult> GetByUser(int userId)
        {
            try
            {
                var profile = await _profileRepo.GetByUserIdAsync(userId);
                if (profile == null) return Ok(null);
                return Ok(profile);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[PROFILE API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[PROFILE API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[PROFILE API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] UserProfile profile)
        {
            try
            {
                Console.WriteLine($"[PROFILE API] Create body -> Id={profile?.Id}, UserId={profile?.UserId}, Bio={profile?.Bio}, Pic={profile?.ProfilePictureUrl}, Loc={profile?.Location}, Skills={profile?.Skills}, Contact={profile?.ContactInfo}");

                if (profile == null) return BadRequest(new { message = "Profile is required." });

                if (!ModelState.IsValid)
                {
                    var errors = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    Console.Error.WriteLine($"[PROFILE API] Create ModelState invalid: {errors}");
                    return BadRequest(ModelState);
                }

                NormalizeProfilePicture(profile);

                var userId = GetUserIdFromClaims();
                if (userId <= 0) return Unauthorized(new { message = "Unable to determine user from token." });
                profile.UserId = userId;

                Console.WriteLine($"[PROFILE API] Create/Upsert requested for UserId={userId}");
                var saved = await _profileRepo.UpsertAsync(profile);
                Console.WriteLine($"[PROFILE API] Create/Upsert succeeded for UserId={userId}, ProfileId={saved.Id}");
                return Ok(saved);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[PROFILE API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[PROFILE API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[PROFILE API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] UserProfile updated)
        {
            try
            {
                Console.WriteLine($"[PROFILE API] Update RAW body -> {System.Text.Json.JsonSerializer.Serialize(updated)}");

                if (!ModelState.IsValid) return BadRequest(ModelState);

                NormalizeProfilePicture(updated);

                var userId = GetUserIdFromClaims();
                if (userId <= 0) return Unauthorized(new { message = "Unable to determine user from token." });
                updated.UserId = userId;

                // Preserve the existing picture when the client re-saves without supplying a new one.
                if (string.IsNullOrEmpty(updated.ProfilePictureUrl))
                {
                    var existing = await _profileRepo.GetByUserIdAsync(userId);
                    if (existing != null)
                        updated.ProfilePictureUrl = existing.ProfilePictureUrl;
                }

                Console.WriteLine($"[PROFILE API] Update/Upsert requested for UserId={userId} (route id={id})");
                var saved = await _profileRepo.UpsertAsync(updated);
                Console.WriteLine($"[PROFILE API] Update/Upsert succeeded for UserId={userId}, ProfileId={saved.Id}");
                return Ok(saved);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[PROFILE API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[PROFILE API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[PROFILE API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }

        private static void NormalizeProfilePicture(UserProfile? profile)
        {
            if (profile == null) return;
            if (string.IsNullOrWhiteSpace(profile.ProfilePictureUrl))
                profile.ProfilePictureUrl = null;
        }

        private int GetUserIdFromClaims()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out var id) ? id : 0;
        }

        [HttpPut("user/{userId}/fullname")]
        [Authorize]
        public async Task<IActionResult> UpdateFullName(int userId, [FromBody] User entity)
        {
            try
            {
                Console.WriteLine($"[PROFILE API] UpdateFullName RAW -> {System.Text.Json.JsonSerializer.Serialize(entity)}");

                if (!ModelState.IsValid)
                {
                    Console.Error.WriteLine($"[PROFILE API] UpdateFullName ModelState invalid: {string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))}");
                    return BadRequest(ModelState);
                }

                var authUserId = GetUserIdFromClaims();
                if (authUserId <= 0) return Unauthorized(new { message = "Unable to determine user from token." });

                Console.WriteLine($"[PROFILE API] UpdateFullName for UserId={authUserId}, FullName={entity.FullName}, Phone={entity.PhoneNumber}");

                await _userRepo.UpdateAsync(authUserId, entity);
                Console.WriteLine($"[PROFILE API] UpdateFullName succeeded for UserId={authUserId}");
                return Ok(new { message = "Profile updated successfully" });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[PROFILE API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[PROFILE API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[PROFILE API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message, errorType = ex.GetType().Name });
            }
        }
    }
}
