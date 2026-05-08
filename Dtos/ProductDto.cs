using System.ComponentModel.DataAnnotations;

namespace catalog_api.Dtos
{
    public class ProductDto
    {
        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public long? Price { get; set; }
    }
}