using System.ComponentModel.DataAnnotations;

namespace EVote.Application.DTOs.InvoiceDtos
{
    public class CreateInvoiceDto
    {
        [Required]
        public int CompanyId { get; set; }
        
        [Required]
        public string Title { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        [Required]
        public DateTime DueDate { get; set; }
        
        public string? Notes { get; set; }
        public string? TermsAndConditions { get; set; }
        
        // System Usage Details
        public int? VoterCount { get; set; }
        public int? ElectionCount { get; set; }
        public long? StorageBytesUsed { get; set; }
        public int SubscriptionMonths { get; set; } = 1;
        public string SubscriptionTier { get; set; } = "Basic";
        
        // Billing Details
        public string? BillingContactName { get; set; }
        public string? BillingContactEmail { get; set; }
        public string? BillingAddress { get; set; }
        
        // Tax
        public decimal TaxRate { get; set; } = 0m;
        
        // Items
        public List<CreateInvoiceItemDto> Items { get; set; } = new List<CreateInvoiceItemDto>();
    }
    
    public class CreateInvoiceItemDto
    {
        [Required]
        public string Description { get; set; } = string.Empty;
        
        public string? ItemType { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; }
    }
}
