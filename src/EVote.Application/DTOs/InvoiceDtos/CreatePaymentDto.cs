using System.ComponentModel.DataAnnotations;

namespace EVote.Application.DTOs.InvoiceDtos
{
    public class CreatePaymentDto
    {
        [Required]
        public int InvoiceId { get; set; }
        
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }
        
        [Required]
        public string PaymentMethod { get; set; } = string.Empty;
        
        public string? PaymentReference { get; set; }
        public string? PaymentNote { get; set; }
        
        // For online payments
        public string? OnlinePaymentGateway { get; set; }
        public string? OnlineTransactionId { get; set; }
        public string? OnlinePaymentResponse { get; set; }
        
        // For cash/cheque payments at office
        public string? ReceivedBy { get; set; }
        public string? ReceiptNumber { get; set; }
        public string? Location { get; set; }
    }
}
