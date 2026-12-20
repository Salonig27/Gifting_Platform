using System.ComponentModel.DataAnnotations;

namespace Birdbox.DTOs
{
    public class CreateProductOptionGroupDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        public List<string> Values { get; set; } = new();
    }
}