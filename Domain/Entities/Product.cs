using System.ComponentModel.DataAnnotations;

namespace Tradewyk.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }

        public int SellerId { get; set; }

        public User Seller { get; set; } = null!;

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        public int ProductCategoryId { get; set; }

        public ProductCategory Category { get; set; } = null!;

        public bool IsApproved { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public ICollection<ProductOrder> Orders { get; set; } = new List<ProductOrder>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
