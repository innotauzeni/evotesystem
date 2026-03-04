using EVote.Core.Common;

namespace EVote.Core.Entities
{
    /// <summary>
    /// Represents a quotation for system usage
    /// </summary>
    public class Quotation : BaseEntity
    {
        public string QuotationNumber { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        
        // Pricing
        public decimal SubTotal { get; set; }
        public decimal TaxRate { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = "ZAR";
        
        // Validity
        public DateTime IssueDate { get; set; } = DateTime.UtcNow;
        public DateTime ValidUntil { get; set; }
        public DateTime? ExpiryDate { get; set; }
        
        // Status
        public QuotationStatus Status { get; set; } = QuotationStatus.Draft;
        public string? Notes { get; set; }
        public string? TermsAndConditions { get; set; }
        
        // System Usage Details
        public int? EstimatedVoterCount { get; set; }
        public int? EstimatedElectionCount { get; set; }
        public long? EstimatedStorageBytes { get; set; }
        public int SubscriptionMonths { get; set; } = 1;
        public SubscriptionTier SubscriptionTier { get; set; } = SubscriptionTier.Basic;
        
        // Conversion tracking
        public DateTime? ConvertedToInvoiceDate { get; set; }
        public int? ConvertedToInvoiceId { get; set; }
        
        // Navigation properties
        public Company? Company { get; set; }
        public ICollection<QuotationItem> Items { get; set; } = new List<QuotationItem>();
    }

    /// <summary>
    /// Represents an item in a quotation
    /// </summary>
    public class QuotationItem : BaseEntity
    {
        public int QuotationId { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? ItemType { get; set; } // "Subscription", "Storage", "AdditionalVoters", etc.
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        
        // Navigation property
        public Quotation? Quotation { get; set; }
    }

    public enum QuotationStatus
    {
        Draft = 0,
        Sent = 1,
        Viewed = 2,
        Approved = 3,
        Rejected = 4,
        Expired = 5,
        ConvertedToInvoice = 6,
        Cancelled = 7
    }
}
