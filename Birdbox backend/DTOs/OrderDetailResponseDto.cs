namespace Birdbox.DTOs
{
    public class OrderDetailResponseDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int ProductOptionSelectedId { get; set; }
        public int RecipientId { get; set; }
    }
}