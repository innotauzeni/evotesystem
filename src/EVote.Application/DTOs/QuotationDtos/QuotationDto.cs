namespace EVote.Application.DTOs.QuotationDtos
{
    public class QuotationDto
    {
        public int Id { get; set; }
        public string QuotationNumber { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        
        // Pricing
        public decimal SubTotal { get; set; }
        public decimal TaxRate { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = "ZAR";
        
        // Validity
        public DateTime IssueDate { get; set; }
        public DateTime ValidUntil { get; set; }
        public DateTime? ExpiryDate { get; set; }
        
        // Status
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public string? TermsAndConditions { get; set; }
        
        // System Usage Details
        public int? EstimatedVoterCount { get; set; }
        public int? EstimatedElectionCount { get; set; }
        public string? EstimatedStorageFormatted { get; set; }
        public int SubscriptionMonths { get; set; }
        public string SubscriptionTier { get; set; } = string.Empty;
        
        // Conversion tracking
        public DateTime? ConvertedToInvoiceDate { get; set; }
        public int? ConvertedToInvoiceId { get; set; }
        
        // Created/Updated
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // Items
        public List<QuotationItemDto> Items { get; set; } = new List<QuotationItemDto>();
    }
}
