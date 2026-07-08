using System.ComponentModel.DataAnnotations;
using Tradewyk.Domain.Rules;

namespace Tradewyk.Domain.Entities
{
    public class ProductOrder
    {
        public int Id { get; set; }

        public int BuyerId { get; set; }

        public User Buyer { get; set; } = null!;

        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0, double.MaxValue)]
        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = ProductOrderStatuses.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
