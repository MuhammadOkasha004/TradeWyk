using System.ComponentModel.DataAnnotations;
using Tradewyk.Domain.Rules;

namespace Tradewyk.Domain.Entities
{
    public class Booking
    {
        public int Id { get; set; }

        public int BuyerId { get; set; }

        public User Buyer { get; set; } = null!;

        public int? ProviderServiceId { get; set; }

        public ProviderService? ProviderService { get; set; }

        public int? ProductId { get; set; }

        public Product? Product { get; set; }

        [Required]
        public DateTime BookingDate { get; set; }

        public TimeSpan? BookingTime { get; set; }

        public string Status { get; set; } = BookingStatuses.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
