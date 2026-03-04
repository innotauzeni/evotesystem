namespace EVote.Application.DTOs.InvoiceDtos
{
    public class InvoicePaymentDto
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        
        // Payment details
        public DateTime PaymentDate { get; set; }
        public string? PaymentReference { get; set; }
        public string? PaymentNote { get; set; }
        
        // For online payments
        public string? OnlinePaymentGateway { get; set; }
        public string? OnlineTransactionId { get; set; }
        
        // For cash/cheque payments at office
        public string? ReceivedBy { get; set; }
        public string? ReceiptNumber { get; set; }
        public string? Location { get; set; }
    }
}
