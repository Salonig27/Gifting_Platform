using System.ComponentModel.DataAnnotations;

namespace Birdbox.DTOs
{
    public class UpdateProductDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        public int ProcessingTime { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;

        public string? ImagePath { get; set; }
    }
}