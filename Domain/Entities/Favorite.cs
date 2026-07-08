namespace Tradewyk.Domain.Entities
{
    public class Favorite
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public int? ProductId { get; set; }

        public Product? Product { get; set; }

        public int? ProviderServiceId { get; set; }

        public ProviderService? ProviderService { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
