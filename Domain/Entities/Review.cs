using System.ComponentModel.DataAnnotations;

namespace Tradewyk.Domain.Entities
{
    public class Review
    {
        public int Id { get; set; }

        public int ReviewerId { get; set; }

        public User Reviewer { get; set; } = null!;

        public int RevieweeId { get; set; }

        public User Reviewee { get; set; } = null!;

        public int? BookingId { get; set; }

        public Booking? Booking { get; set; }

        public int? ProductOrderId { get; set; }

        public ProductOrder? ProductOrder { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [StringLength(1000)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
