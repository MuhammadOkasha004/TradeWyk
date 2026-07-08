using System.ComponentModel.DataAnnotations;

namespace Tradewyk.Domain.Entities
{
    public class Service
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        public int ServiceCategoryId { get; set; }

        public ServiceCategory ServiceCategory { get; set; } = null!;

        public ICollection<ProviderService> ProviderServices { get; set; } = new List<ProviderService>();
    }
}
