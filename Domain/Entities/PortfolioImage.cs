using System.ComponentModel.DataAnnotations;

namespace Tradewyk.Domain.Entities
{
    public class PortfolioImage
    {
        public int Id { get; set; }

        public int ProviderServiceId { get; set; }

        public ProviderService ProviderService { get; set; } = null!;

        [Required]
        [Url]
        [StringLength(1000)]
        public string ImageUrl { get; set; } = string.Empty;
    }
}
