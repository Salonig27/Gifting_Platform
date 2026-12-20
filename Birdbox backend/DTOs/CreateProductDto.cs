using System.ComponentModel.DataAnnotations;

namespace Birdbox.DTOs
{
    public class CreateProductDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        [Range(0, int.MaxValue)]
        public int ProcessingTime { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        public string ImagePath { get; set; } = string.Empty;

        public List<CreateProductOptionGroupDto> OptionGroups { get; set; } = new();
    }
}