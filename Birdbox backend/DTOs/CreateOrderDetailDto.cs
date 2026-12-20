using System.ComponentModel.DataAnnotations;

namespace Birdbox.DTOs
{
    public class CreateOrderDetailDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int ProductOptionSelectedId { get; set; }

        [Range(1, int.MaxValue)]
        public int RecipientId { get; set; }
    }
}