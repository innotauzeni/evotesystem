using EVote.Core.Common;

namespace EVote.Core.Entities
{
    /// <summary>
    /// Represents an invoice for system usage
    /// </summary>
    public class Invoice : BaseEntity
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        public int? QuotationId { get; set; } // Link back to quotation if converted
        public int CompanyId { get; set; }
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
        public DateTime IssueDate { get; set; } = DateTime.UtcNow;
        public DateTime DueDate { get; set; }
        public DateTime? PaidDate { get; set; }
        
        // Status
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Draft;
        public PaymentMethod? PaymentMethod { get; set; }
        public string? PaymentReference { get; set; }
        public string? Notes { get; set; }
        public string? TermsAndConditions { get; set; }
        
        // System Usage Details
        public int? VoterCount { get; set; }
        public int? ElectionCount { get; set; }
        public long? StorageBytesUsed { get; set; }
        public int SubscriptionMonths { get; set; } = 1;
        public SubscriptionTier SubscriptionTier { get; set; } = SubscriptionTier.Basic;
        
        // Owner/Billing Details
        public string? BillingContactName { get; set; }
        public string? BillingContactEmail { get; set; }
        public string? BillingAddress { get; set; }
        
        // Reminder tracking
        public DateTime? FirstReminderDate { get; set; }
        public DateTime? SecondReminderDate { get; set; }
        public DateTime? FinalReminderDate { get; set; }
        public int ReminderCount { get; set; } = 0;
        
        // Navigation properties
        public Company? Company { get; set; }
        public Quotation? Quotation { get; set; }
        public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
        public ICollection<InvoicePayment> Payments { get; set; } = new List<InvoicePayment>();
    }

    /// <summary>
    /// Represents an item in an invoice
    /// </summary>
    public class InvoiceItem : BaseEntity
    {
        public int InvoiceId { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? ItemType { get; set; } // "Subscription", "Storage", "AdditionalVoters", etc.
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        
        // Navigation property
        public Invoice? Invoice { get; set; }
    }

    /// <summary>
    /// Represents a payment for an invoice
    /// </summary>
    public class InvoicePayment : BaseEntity
    {
        public int InvoiceId { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        
        // Payment details
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        public string? PaymentReference { get; set; } // Transaction reference, receipt number, etc.
        public string? PaymentNote { get; set; }
        
        // For online payments
        public string? OnlinePaymentGateway { get; set; }
        public string? OnlineTransactionId { get; set; }
        public string? OnlinePaymentResponse { get; set; }
        
        // For cash/cheque payments at office
        public string? ReceivedBy { get; set; } // Staff member who received payment
        public string? ReceiptNumber { get; set; }
        public string? Location { get; set; } // Office location where payment was received
        
        // Navigation property
        public Invoice? Invoice { get; set; }
    }

    public enum InvoiceStatus
    {
        Draft = 0,
        Sent = 1,
        Viewed = 2,
        PartialPayment = 3,
        Paid = 4,
        Overdue = 5,
        Cancelled = 6,
        Refunded = 7
    }

    public enum PaymentMethod
    {
        None = 0,
        OnlineCreditCard = 1,
        OnlineBankTransfer = 2,
        OnlinePayPal = 3,
        OnlineOther = 4,
        CashAtOffice = 5,
        ChequeAtOffice = 6,
        BankTransferAtOffice = 7,
        DirectBankTransfer = 8
    }

    public enum PaymentStatus
    {
        Pending = 0,
        Processing = 1,
        Completed = 2,
        Failed = 3,
        Refunded = 4,
        Cancelled = 5
    }
}
