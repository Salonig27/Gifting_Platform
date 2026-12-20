namespace Birdbox.DTOs
{
    public class ProductResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int CategoryId { get; set; }

        public int? ProcessingTime { get; set; }

        public decimal Price { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? ImagePath { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}