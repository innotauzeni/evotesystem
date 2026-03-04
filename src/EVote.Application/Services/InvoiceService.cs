using AutoMapper;
using EVote.Application.DTOs.InvoiceDtos;
using EVote.Core.Entities;
using EVote.Core.Interfaces;

namespace EVote.Application.Services
{
    public class InvoiceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public InvoiceService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InvoiceDto>> GetAllInvoicesAsync()
        {
            var invoices = await _unitOfWork.Invoices.GetAllAsync();
            return MapToDtoList(invoices);
        }

        public async Task<InvoiceDto?> GetInvoiceByIdAsync(int id)
        {
            var invoice = await _unitOfWork.Invoices.GetByIdAsync(id);
            return invoice == null ? null : MapToDto(invoice);
        }

        public async Task<InvoiceDto?> GetInvoiceByNumberAsync(string invoiceNumber)
        {
            var invoice = await _unitOfWork.Invoices.GetByInvoiceNumberAsync(invoiceNumber);
            return invoice == null ? null : MapToDto(invoice);
        }

        public async Task<IEnumerable<InvoiceDto>> GetInvoicesByCompanyIdAsync(int companyId)
        {
            var invoices = await _unitOfWork.Invoices.GetByCompanyIdAsync(companyId);
            return MapToDtoList(invoices);
        }

        public async Task<IEnumerable<InvoiceDto>> GetOverdueInvoicesAsync()
        {
            var invoices = await _unitOfWork.Invoices.GetOverdueInvoicesAsync();
            return MapToDtoList(invoices);
        }

        public async Task<IEnumerable<InvoiceDto>> GetPendingPaymentsAsync()
        {
            var invoices = await _unitOfWork.Invoices.GetPendingPaymentsAsync();
            return MapToDtoList(invoices);
        }

        public async Task<InvoiceDto> CreateInvoiceAsync(CreateInvoiceDto createInvoiceDto)
        {
            // Calculate totals
            decimal subTotal = createInvoiceDto.Items.Sum(item => item.Quantity * item.UnitPrice);
            decimal taxAmount = subTotal * (createInvoiceDto.TaxRate / 100);
            decimal totalAmount = subTotal + taxAmount;

            // Generate invoice number
            string invoiceNumber = await GenerateInvoiceNumberAsync();

            // Map subscription tier
            Enum.TryParse<SubscriptionTier>(createInvoiceDto.SubscriptionTier, out var subscriptionTier);

            var invoice = new Invoice
            {
                InvoiceNumber = invoiceNumber,
                CompanyId = createInvoiceDto.CompanyId,
                Title = createInvoiceDto.Title,
                Description = createInvoiceDto.Description,
                SubTotal = subTotal,
                TaxRate = createInvoiceDto.TaxRate,
                TaxAmount = taxAmount,
                TotalAmount = totalAmount,
                AmountPaid = 0,
                AmountDue = totalAmount,
                DueDate = createInvoiceDto.DueDate,
                Notes = createInvoiceDto.Notes,
                TermsAndConditions = createInvoiceDto.TermsAndConditions,
                VoterCount = createInvoiceDto.VoterCount,
                ElectionCount = createInvoiceDto.ElectionCount,
                StorageBytesUsed = createInvoiceDto.StorageBytesUsed,
                SubscriptionMonths = createInvoiceDto.SubscriptionMonths,
                SubscriptionTier = subscriptionTier,
                BillingContactName = createInvoiceDto.BillingContactName,
                BillingContactEmail = createInvoiceDto.BillingContactEmail,
                BillingAddress = createInvoiceDto.BillingAddress,
                Status = InvoiceStatus.Draft
            };

            // Add items
            foreach (var itemDto in createInvoiceDto.Items)
            {
                invoice.Items.Add(new InvoiceItem
                {
                    Description = itemDto.Description,
                    ItemType = itemDto.ItemType,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice,
                    TotalPrice = itemDto.Quantity * itemDto.UnitPrice
                });
            }

            await _unitOfWork.Invoices.AddAsync(invoice);
            await _unitOfWork.CompleteAsync();

            return MapToDto(invoice);
        }

        public async Task<bool> UpdateInvoiceAsync(int id, CreateInvoiceDto updateInvoiceDto)
        {
            var invoice = await _unitOfWork.Invoices.GetByIdAsync(id);
            if (invoice == null) return false;

            // Recalculate totals
            decimal subTotal = updateInvoiceDto.Items.Sum(item => item.Quantity * item.UnitPrice);
            decimal taxAmount = subTotal * (updateInvoiceDto.TaxRate / 100);
            decimal totalAmount = subTotal + taxAmount;

            invoice.Title = updateInvoiceDto.Title;
            invoice.Description = updateInvoiceDto.Description;
            invoice.DueDate = updateInvoiceDto.DueDate;
            invoice.Notes = updateInvoiceDto.Notes;
            invoice.TermsAndConditions = updateInvoiceDto.TermsAndConditions;
            invoice.SubTotal = subTotal;
            invoice.TaxRate = updateInvoiceDto.TaxRate;
            invoice.TaxAmount = taxAmount;
            invoice.TotalAmount = totalAmount;
            invoice.AmountDue = totalAmount - invoice.AmountPaid;
            invoice.VoterCount = updateInvoiceDto.VoterCount;
            invoice.ElectionCount = updateInvoiceDto.ElectionCount;
            invoice.StorageBytesUsed = updateInvoiceDto.StorageBytesUsed;
            invoice.SubscriptionMonths = updateInvoiceDto.SubscriptionMonths;
            invoice.SubscriptionTier = Enum.Parse<SubscriptionTier>(updateInvoiceDto.SubscriptionTier);
            invoice.BillingContactName = updateInvoiceDto.BillingContactName;
            invoice.BillingContactEmail = updateInvoiceDto.BillingContactEmail;
            invoice.BillingAddress = updateInvoiceDto.BillingAddress;

            // Update items (remove old and add new)
            invoice.Items.Clear();
            foreach (var itemDto in updateInvoiceDto.Items)
            {
                invoice.Items.Add(new InvoiceItem
                {
                    Description = itemDto.Description,
                    ItemType = itemDto.ItemType,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice,
                    TotalPrice = itemDto.Quantity * itemDto.UnitPrice
                });
            }

            _unitOfWork.Invoices.Update(invoice);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteInvoiceAsync(int id)
        {
            var invoice = await _unitOfWork.Invoices.GetByIdAsync(id);
            if (invoice == null) return false;

            _unitOfWork.Invoices.Remove(invoice);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> SendInvoiceAsync(int id)
        {
            var invoice = await _unitOfWork.Invoices.GetByIdAsync(id);
            if (invoice == null) return false;

            invoice.Status = InvoiceStatus.Sent;
            _unitOfWork.Invoices.Update(invoice);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> CancelInvoiceAsync(int id)
        {
            var invoice = await _unitOfWork.Invoices.GetByIdAsync(id);
            if (invoice == null) return false;

            invoice.Status = InvoiceStatus.Cancelled;
            _unitOfWork.Invoices.Update(invoice);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<InvoicePaymentDto> RecordPaymentAsync(CreatePaymentDto createPaymentDto)
        {
            var invoice = await _unitOfWork.Invoices.GetByIdAsync(createPaymentDto.InvoiceId);
            if (invoice == null)
                throw new InvalidOperationException("Invoice not found");

            var paymentMethod = Enum.Parse<PaymentMethod>(createPaymentDto.PaymentMethod);
            
            var payment = new InvoicePayment
            {
                InvoiceId = createPaymentDto.InvoiceId,
                Amount = createPaymentDto.Amount,
                PaymentMethod = paymentMethod,
                PaymentStatus = PaymentStatus.Completed,
                PaymentDate = DateTime.UtcNow,
                PaymentReference = createPaymentDto.PaymentReference,
                PaymentNote = createPaymentDto.PaymentNote,
                OnlinePaymentGateway = createPaymentDto.OnlinePaymentGateway,
                OnlineTransactionId = createPaymentDto.OnlineTransactionId,
                OnlinePaymentResponse = createPaymentDto.OnlinePaymentResponse,
                ReceivedBy = createPaymentDto.ReceivedBy,
                ReceiptNumber = createPaymentDto.ReceiptNumber,
                Location = createPaymentDto.Location
            };

            // Update invoice
            invoice.AmountPaid += createPaymentDto.Amount;
            invoice.AmountDue -= createPaymentDto.Amount;
            invoice.PaymentMethod = paymentMethod;
            invoice.PaymentReference = createPaymentDto.PaymentReference;

            if (invoice.AmountPaid >= invoice.TotalAmount)
            {
                invoice.Status = InvoiceStatus.Paid;
                invoice.PaidDate = DateTime.UtcNow;
            }
            else if (invoice.AmountPaid > 0)
            {
                invoice.Status = InvoiceStatus.PartialPayment;
            }

            _unitOfWork.Invoices.Update(invoice);
            
            await _unitOfWork.Invoices.SaveChangesAsync(); // Save invoice changes first
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<InvoicePaymentDto>(payment);
        }

        private async Task<string> GenerateInvoiceNumberAsync()
        {
            var year = DateTime.UtcNow.Year;
            var count = await _unitOfWork.Invoices.CountAsync(i => i.IssueDate.Year == year);
            return $"INV-{year}-{count + 1:D4}";
        }

        private IEnumerable<InvoiceDto> MapToDtoList(IEnumerable<Invoice> invoices)
        {
            return invoices.Select(MapToDto).ToList();
        }

        private InvoiceDto MapToDto(Invoice invoice)
        {
            return new InvoiceDto
            {
                Id = invoice.Id,
                InvoiceNumber = invoice.InvoiceNumber,
                QuotationId = invoice.QuotationId,
                CompanyId = invoice.CompanyId,
                CompanyName = invoice.Company?.Name ?? "",
                Title = invoice.Title,
                Description = invoice.Description,
                SubTotal = invoice.SubTotal,
                TaxRate = invoice.TaxRate,
                TaxAmount = invoice.TaxAmount,
                TotalAmount = invoice.TotalAmount,
                AmountPaid = invoice.AmountPaid,
                AmountDue = invoice.AmountDue,
                Currency = invoice.Currency,
                IssueDate = invoice.IssueDate,
                DueDate = invoice.DueDate,
                PaidDate = invoice.PaidDate,
                Status = invoice.Status.ToString(),
                PaymentMethod = invoice.PaymentMethod?.ToString(),
                PaymentReference = invoice.PaymentReference,
                Notes = invoice.Notes,
                VoterCount = invoice.VoterCount,
                ElectionCount = invoice.ElectionCount,
                StorageUsedFormatted = FormatBytes(invoice.StorageBytesUsed ?? 0),
                SubscriptionMonths = invoice.SubscriptionMonths,
                SubscriptionTier = invoice.SubscriptionTier.ToString(),
                BillingContactName = invoice.BillingContactName,
                BillingContactEmail = invoice.BillingContactEmail,
                BillingAddress = invoice.BillingAddress,
                CreatedAt = invoice.CreatedAt,
                UpdatedAt = invoice.UpdatedAt,
                Items = _mapper.Map<List<InvoiceItemDto>>(invoice.Items),
                Payments = _mapper.Map<List<InvoicePaymentDto>>(invoice.Payments)
            };
        }

        private static string FormatBytes(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }
}
