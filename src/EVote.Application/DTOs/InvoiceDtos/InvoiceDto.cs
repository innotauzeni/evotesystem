namespace EVote.Application.DTOs.InvoiceDtos
{
    public class InvoiceDto
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public int? QuotationId { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        
        // Pricing
        public decimal SubTotal { get; set; }
        public decimal TaxRate { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal AmountDue { get; set; }
        public string Currency { get; set; } = "ZAR";
        
        // Dates
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? PaidDate { get; set; }
        
        // Status
        public string Status { get; set; } = string.Empty;
        public string? PaymentMethod { get; set; }
        public string? PaymentReference { get; set; }
        public string? Notes { get; set; }
        
        // System Usage Details
        public int? VoterCount { get; set; }
        public int? ElectionCount { get; set; }
        public string? StorageUsedFormatted { get; set; }
        public int SubscriptionMonths { get; set; }
        public string SubscriptionTier { get; set; } = string.Empty;
        
        // Billing Details
        public string? BillingContactName { get; set; }
        public string? BillingContactEmail { get; set; }
        public string? BillingAddress { get; set; }
        
        // Created/Updated
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // Items and Payments
        public List<InvoiceItemDto> Items { get; set; } = new List<InvoiceItemDto>();
        public List<InvoicePaymentDto> Payments { get; set; } = new List<InvoicePaymentDto>();
    }
}
