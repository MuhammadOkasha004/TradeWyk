using System.ComponentModel.DataAnnotations;

namespace Tradewyk.Domain.Entities
{
    public class ProviderService
    {
        public int Id { get; set; }

        public int ProviderId { get; set; }

        public User Provider { get; set; } = null!;

        public int ServiceId { get; set; }

        public Service Service { get; set; } = null!;

        [StringLength(2000)]
        public string? Description { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(1, 365)]
        public int DeliveryTimeInDays { get; set; }

        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<PortfolioImage> PortfolioImages { get; set; } = new List<PortfolioImage>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
