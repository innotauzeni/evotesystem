namespace EVote.Application.DTOs.QuotationDtos
{
    public class QuotationItemDto
    {
        public int Id { get; set; }
        public int QuotationId { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? ItemType { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
