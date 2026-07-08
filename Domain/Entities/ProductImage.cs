using System.ComponentModel.DataAnnotations;

namespace Tradewyk.Domain.Entities
{
    public class ProductImage
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;

        [Required]
        [Url]
        [StringLength(1000)]
        public string ImageUrl { get; set; } = string.Empty;
    }
}
