using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Tradewyk.Domain.Entities
{
    public class UserProfile
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [JsonIgnore]
        public User User { get; set; } = null!;

        [StringLength(500)]
        public string? ProfilePictureUrl { get; set; }

        [StringLength(500)]
        public string? Bio { get; set; }

        [StringLength(200)]
        public string? ContactInfo { get; set; }

        [StringLength(200)]
        public string? Location { get; set; }

        [StringLength(500)]
        public string? Skills { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
