using AutoMapper;
using EVote.Application.DTOs.InvoiceDtos;
using EVote.Application.DTOs.QuotationDtos;
using EVote.Core.Entities;
using EVote.Core.Interfaces;

namespace EVote.Application.Services
{
    public class QuotationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly InvoiceService _invoiceService;
        private readonly IMapper _mapper;

        public QuotationService(IUnitOfWork unitOfWork, InvoiceService invoiceService, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _invoiceService = invoiceService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<QuotationDto>> GetAllQuotationsAsync()
        {
            var quotations = await _unitOfWork.Quotations.GetAllAsync();
            return MapToDtoList(quotations);
        }

        public async Task<QuotationDto?> GetQuotationByIdAsync(int id)
        {
            var quotation = await _unitOfWork.Quotations.GetByIdAsync(id);
            return quotation == null ? null : MapToDto(quotation);
        }

        public async Task<QuotationDto?> GetQuotationByNumberAsync(string quotationNumber)
        {
            var quotation = await _unitOfWork.Quotations.GetByQuotationNumberAsync(quotationNumber);
            return quotation == null ? null : MapToDto(quotation);
        }

        public async Task<IEnumerable<QuotationDto>> GetQuotationsByCompanyIdAsync(int companyId)
        {
            var quotations = await _unitOfWork.Quotations.GetByCompanyIdAsync(companyId);
            return MapToDtoList(quotations);
        }

        public async Task<IEnumerable<QuotationDto>> GetPendingApprovalsAsync()
        {
            var quotations = await _unitOfWork.Quotations.GetPendingApprovalsAsync();
            return MapToDtoList(quotations);
        }

        public async Task<QuotationDto> CreateQuotationAsync(CreateQuotationDto createQuotationDto)
        {
            // Calculate totals
            decimal subTotal = createQuotationDto.Items.Sum(item => item.Quantity * item.UnitPrice);
            decimal taxAmount = subTotal * (createQuotationDto.TaxRate / 100);
            decimal totalAmount = subTotal + taxAmount;

            // Generate quotation number
            string quotationNumber = await GenerateQuotationNumberAsync();

            // Set default valid until (30 days from now)
            DateTime validUntil = createQuotationDto.ValidUntil ?? DateTime.UtcNow.AddDays(30);

            // Map subscription tier
            Enum.TryParse<SubscriptionTier>(createQuotationDto.SubscriptionTier, out var subscriptionTier);

            var quotation = new Quotation
            {
                QuotationNumber = quotationNumber,
                CompanyId = createQuotationDto.CompanyId,
                Title = createQuotationDto.Title,
                Description = createQuotationDto.Description,
                SubTotal = subTotal,
                TaxRate = createQuotationDto.TaxRate,
                TaxAmount = taxAmount,
                TotalAmount = totalAmount,
                IssueDate = DateTime.UtcNow,
                ValidUntil = validUntil,
                ExpiryDate = createQuotationDto.ExpiryDate,
                Notes = createQuotationDto.Notes,
                TermsAndConditions = createQuotationDto.TermsAndConditions,
                EstimatedVoterCount = createQuotationDto.EstimatedVoterCount,
                EstimatedElectionCount = createQuotationDto.EstimatedElectionCount,
                EstimatedStorageBytes = createQuotationDto.EstimatedStorageBytes,
                SubscriptionMonths = createQuotationDto.SubscriptionMonths,
                SubscriptionTier = subscriptionTier,
                Status = QuotationStatus.Draft
            };

            // Add items
            foreach (var itemDto in createQuotationDto.Items)
            {
                quotation.Items.Add(new QuotationItem
                {
                    Description = itemDto.Description,
                    ItemType = itemDto.ItemType,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice,
                    TotalPrice = itemDto.Quantity * itemDto.UnitPrice
                });
            }

            await _unitOfWork.Quotations.AddAsync(quotation);
            await _unitOfWork.CompleteAsync();

            return MapToDto(quotation);
        }

        public async Task<bool> UpdateQuotationAsync(int id, CreateQuotationDto updateQuotationDto)
        {
            var quotation = await _unitOfWork.Quotations.GetByIdAsync(id);
            if (quotation == null) return false;

            // Recalculate totals
            decimal subTotal = updateQuotationDto.Items.Sum(item => item.Quantity * item.UnitPrice);
            decimal taxAmount = subTotal * (updateQuotationDto.TaxRate / 100);
            decimal totalAmount = subTotal + taxAmount;

            quotation.Title = updateQuotationDto.Title;
            quotation.Description = updateQuotationDto.Description;
            quotation.ValidUntil = updateQuotationDto.ValidUntil ?? quotation.ValidUntil;
            quotation.ExpiryDate = updateQuotationDto.ExpiryDate;
            quotation.Notes = updateQuotationDto.Notes;
            quotation.TermsAndConditions = updateQuotationDto.TermsAndConditions;
            quotation.SubTotal = subTotal;
            quotation.TaxRate = updateQuotationDto.TaxRate;
            quotation.TaxAmount = taxAmount;
            quotation.TotalAmount = totalAmount;
            quotation.EstimatedVoterCount = updateQuotationDto.EstimatedVoterCount;
            quotation.EstimatedElectionCount = updateQuotationDto.EstimatedElectionCount;
            quotation.EstimatedStorageBytes = updateQuotationDto.EstimatedStorageBytes;
            quotation.SubscriptionMonths = updateQuotationDto.SubscriptionMonths;
            quotation.SubscriptionTier = Enum.Parse<SubscriptionTier>(updateQuotationDto.SubscriptionTier);

            // Update items
            quotation.Items.Clear();
            foreach (var itemDto in updateQuotationDto.Items)
            {
                quotation.Items.Add(new QuotationItem
                {
                    Description = itemDto.Description,
                    ItemType = itemDto.ItemType,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice,
                    TotalPrice = itemDto.Quantity * itemDto.UnitPrice
                });
            }

            _unitOfWork.Quotations.Update(quotation);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteQuotationAsync(int id)
        {
            var quotation = await _unitOfWork.Quotations.GetByIdAsync(id);
            if (quotation == null) return false;

            _unitOfWork.Quotations.Remove(quotation);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> SendQuotationAsync(int id)
        {
            var quotation = await _unitOfWork.Quotations.GetByIdAsync(id);
            if (quotation == null) return false;

            quotation.Status = QuotationStatus.Sent;
            _unitOfWork.Quotations.Update(quotation);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> ApproveQuotationAsync(int id)
        {
            var quotation = await _unitOfWork.Quotations.GetByIdAsync(id);
            if (quotation == null) return false;

            quotation.Status = QuotationStatus.Approved;
            _unitOfWork.Quotations.Update(quotation);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> RejectQuotationAsync(int id)
        {
            var quotation = await _unitOfWork.Quotations.GetByIdAsync(id);
            if (quotation == null) return false;

            quotation.Status = QuotationStatus.Rejected;
            _unitOfWork.Quotations.Update(quotation);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<InvoiceDto> ConvertToInvoiceAsync(int quotationId, DateTime? dueDate = null)
        {
            var quotation = await _unitOfWork.Quotations.GetByIdAsync(quotationId);
            if (quotation == null)
                throw new InvalidOperationException("Quotation not found");

            if (quotation.Status != QuotationStatus.Approved)
                throw new InvalidOperationException("Only approved quotations can be converted to invoices");

            // Create invoice from quotation
            var createInvoiceDto = new CreateInvoiceDto
            {
                CompanyId = quotation.CompanyId,
                Title = $"Invoice for {quotation.Title}",
                Description = quotation.Description,
                DueDate = dueDate ?? DateTime.UtcNow.AddDays(30),
                Notes = quotation.Notes,
                TermsAndConditions = quotation.TermsAndConditions,
                TaxRate = quotation.TaxRate,
                VoterCount = quotation.EstimatedVoterCount,
                ElectionCount = quotation.EstimatedElectionCount,
                StorageBytesUsed = quotation.EstimatedStorageBytes,
                SubscriptionMonths = quotation.SubscriptionMonths,
                SubscriptionTier = quotation.SubscriptionTier.ToString(),
                Items = quotation.Items.Select(item => new CreateInvoiceItemDto
                {
                    Description = item.Description,
                    ItemType = item.ItemType,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList()
            };

            var invoice = await _invoiceService.CreateInvoiceAsync(createInvoiceDto);

            // Update quotation
            quotation.Status = QuotationStatus.ConvertedToInvoice;
            quotation.ConvertedToInvoiceDate = DateTime.UtcNow;
            quotation.ConvertedToInvoiceId = invoice.Id;
            _unitOfWork.Quotations.Update(quotation);
            await _unitOfWork.CompleteAsync();

            return invoice;
        }

        private async Task<string> GenerateQuotationNumberAsync()
        {
            var year = DateTime.UtcNow.Year;
            var count = await _unitOfWork.Quotations.CountAsync(q => q.IssueDate.Year == year);
            return $"QT-{year}-{count + 1:D4}";
        }

        private IEnumerable<QuotationDto> MapToDtoList(IEnumerable<Quotation> quotations)
        {
            return quotations.Select(MapToDto).ToList();
        }

        private QuotationDto MapToDto(Quotation quotation)
        {
            return new QuotationDto
            {
                Id = quotation.Id,
                QuotationNumber = quotation.QuotationNumber,
                CompanyId = quotation.CompanyId,
                CompanyName = quotation.Company?.Name ?? "",
                Title = quotation.Title,
                Description = quotation.Description,
                SubTotal = quotation.SubTotal,
                TaxRate = quotation.TaxRate,
                TaxAmount = quotation.TaxAmount,
                TotalAmount = quotation.TotalAmount,
                Currency = quotation.Currency,
                IssueDate = quotation.IssueDate,
                ValidUntil = quotation.ValidUntil,
                ExpiryDate = quotation.ExpiryDate,
                Status = quotation.Status.ToString(),
                Notes = quotation.Notes,
                TermsAndConditions = quotation.TermsAndConditions,
                EstimatedVoterCount = quotation.EstimatedVoterCount,
                EstimatedElectionCount = quotation.EstimatedElectionCount,
                EstimatedStorageFormatted = FormatBytes(quotation.EstimatedStorageBytes ?? 0),
                SubscriptionMonths = quotation.SubscriptionMonths,
                SubscriptionTier = quotation.SubscriptionTier.ToString(),
                ConvertedToInvoiceDate = quotation.ConvertedToInvoiceDate,
                ConvertedToInvoiceId = quotation.ConvertedToInvoiceId,
                CreatedAt = quotation.CreatedAt,
                UpdatedAt = quotation.UpdatedAt,
                Items = _mapper.Map<List<QuotationItemDto>>(quotation.Items)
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
