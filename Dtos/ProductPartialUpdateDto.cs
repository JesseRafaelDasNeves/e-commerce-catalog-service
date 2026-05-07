using System.ComponentModel.DataAnnotations;

namespace catalog_api.Dtos
{
    public class ProductPartialUpdateDto
    {
        [MaxLength(100)]
        public string? Name { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public decimal? Price { get; set; }
    }
}