using System.ComponentModel.DataAnnotations;

namespace FlowerShop.Api.DTOs.Flowers
{
    public class CreateFlowerRequest
    {
        [Required]
        [StringLength(100)]
        public string Name { get; init; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Type {  get; init; } = string.Empty;

        [Required]
        [Range(typeof(decimal), "0.01", "99999999.99", ParseLimitsInInvariantCulture = true)]
        public decimal? Price { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }
    }
}
