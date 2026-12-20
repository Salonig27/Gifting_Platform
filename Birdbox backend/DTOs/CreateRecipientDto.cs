using System.ComponentModel.DataAnnotations;

namespace Birdbox.DTOs
{
    public class CreateRecipientDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Company { get; set; } = string.Empty;
    }
}