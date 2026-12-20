using System.ComponentModel.DataAnnotations;

namespace Birdbox.DTOs
{
    public class CreateAddressDto
    {
        [Range(1, int.MaxValue)]
        public int RecipientId { get; set; }

        [Required]
        public string AddressLine1 { get; set; } = string.Empty;

        public string? AddressLine2 { get; set; }

        [Required]
        public string Country { get; set; } = string.Empty;

        [Required]
        public string ZipCode { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string State { get; set; } = string.Empty;
    }
}