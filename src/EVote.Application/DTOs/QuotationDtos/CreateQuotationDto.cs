using System.ComponentModel.DataAnnotations;

namespace EVote.Application.DTOs.QuotationDtos
{
    public class CreateQuotationDto
    {
        [Required]
        public int CompanyId { get; set; }
        
        [Required]
        public string Title { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public DateTime? ValidUntil { get; set; }
        public DateTime? ExpiryDate { get; set; }
        
        public string? Notes { get; set; }
        public string? TermsAndConditions { get; set; }
        
        // System Usage Details
        public int? EstimatedVoterCount { get; set; }
        public int? EstimatedElectionCount { get; set; }
        public long? EstimatedStorageBytes { get; set; }
        public int SubscriptionMonths { get; set; } = 1;
        public string SubscriptionTier { get; set; } = "Basic";
        
        // Tax
        public decimal TaxRate { get; set; } = 0m;
        
        // Items
        public List<CreateQuotationItemDto> Items { get; set; } = new List<CreateQuotationItemDto>();
    }
    
    public class CreateQuotationItemDto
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
