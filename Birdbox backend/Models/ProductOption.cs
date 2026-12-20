namespace Birdbox.Models
{
    public class ProductOption
    {
        public int Id { get; set; }

        public int ProductOptionGroupId { get; set; }

        public string Value { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string? ModifiedBy { get; set; }

        public string? ImagePath { get; set; }

        public bool Deleted { get; set; }
    }
}