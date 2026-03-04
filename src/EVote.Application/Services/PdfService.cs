using PdfSharpCore.Pdf;
using PdfSharpCore.Drawing;
using QRCoder;
using EVote.Application.DTOs.InvoiceDtos;
using EVote.Application.DTOs.QuotationDtos;

namespace EVote.Application.Services
{
    public class PdfService
    {
        private readonly XFont _titleFont;
        private readonly XFont _headerFont;
        private readonly XFont _normalFont;
        private readonly XFont _boldFont;
        private readonly XFont _smallFont;
        private readonly XBrush _blackBrush;
        private readonly XBrush _grayBrush;
        private readonly XBrush _blueBrush;
        private readonly XBrush _lightGrayBrush;
        private readonly XPen _blackPen;
        private readonly XPen _grayPen;

        public PdfService()
        {
            // Initialize fonts and brushes
            _titleFont = new XFont("Arial", 24, XFontStyle.Bold);
            _headerFont = new XFont("Arial", 16, XFontStyle.Bold);
            _normalFont = new XFont("Arial", 10, XFontStyle.Regular);
            _boldFont = new XFont("Arial", 10, XFontStyle.Bold);
            _smallFont = new XFont("Arial", 8, XFontStyle.Regular);
            
            _blackBrush = XBrushes.Black;
            _grayBrush = XBrushes.Gray;
            _blueBrush = new XSolidBrush(XColor.FromArgb(0, 102, 204));
            _lightGrayBrush = new XSolidBrush(XColor.FromArgb(245, 245, 245));
            
            _blackPen = XPens.Black;
            _grayPen = new XPen(XColors.Gray, 0.5);
        }

        public async Task<byte[]> GenerateInvoicePdfAsync(InvoiceDto invoice)
        {
            return await Task.Run(() =>
            {
                var document = new PdfDocument();
                document.Info.Title = $"Invoice {invoice.InvoiceNumber}";
                document.Info.Author = "EVote Solutions";
                document.Info.Subject = "Invoice";
                document.Info.Creator = "EVote PDF Service";

                var page = document.AddPage();
                var gfx = XGraphics.FromPdfPage(page);
                
                DrawInvoice(gfx, page, invoice);
                
                using var stream = new MemoryStream();
                document.Save(stream);
                return stream.ToArray();
            });
        }

        public async Task<byte[]> GenerateQuotationPdfAsync(QuotationDto quotation)
        {
            return await Task.Run(() =>
            {
                var document = new PdfDocument();
                document.Info.Title = $"Quotation {quotation.QuotationNumber}";
                document.Info.Author = "EVote Solutions";
                document.Info.Subject = "Quotation";
                document.Info.Creator = "EVote PDF Service";

                var page = document.AddPage();
                var gfx = XGraphics.FromPdfPage(page);
                
                DrawQuotation(gfx, page, quotation);
                
                using var stream = new MemoryStream();
                document.Save(stream);
                return stream.ToArray();
            });
        }

        private void DrawInvoice(XGraphics gfx, PdfPage page, InvoiceDto invoice)
        {
            double yPosition = 50;
            double leftMargin = 50;
            double rightMargin = page.Width - 50;
            double pageWidth = page.Width - 100;

            // Header with company branding
            DrawHeader(gfx, "INVOICE", leftMargin, rightMargin, ref yPosition);
            
            // Company information
            yPosition += 20;
            DrawCompanyInfo(gfx, leftMargin, ref yPosition);
            
            // Invoice details and client info side by side
            yPosition += 20;
            DrawInvoiceDetails(gfx, invoice, leftMargin, rightMargin, ref yPosition);
            
            // Items table
            yPosition += 30;
            DrawInvoiceItemsTable(gfx, invoice, leftMargin, pageWidth, ref yPosition);
            
            // Payment history if exists
            if (invoice.Payments?.Any() == true)
            {
                yPosition += 20;
                DrawPaymentHistory(gfx, invoice.Payments, leftMargin, pageWidth, ref yPosition);
            }
            
            // QR Code
            yPosition += 20;
            DrawQRCode(gfx, $"Invoice: {invoice.InvoiceNumber}, Amount: ${invoice.TotalAmount:F2}", leftMargin, ref yPosition);
            
            // Footer
            DrawFooter(gfx, page, "Thank you for your business!");
        }

        private void DrawQuotation(XGraphics gfx, PdfPage page, QuotationDto quotation)
        {
            double yPosition = 50;
            double leftMargin = 50;
            double rightMargin = page.Width - 50;
            double pageWidth = page.Width - 100;

            // Header with company branding
            DrawHeader(gfx, "QUOTATION", leftMargin, rightMargin, ref yPosition);
            
            // Company information
            yPosition += 20;
            DrawCompanyInfo(gfx, leftMargin, ref yPosition);
            
            // Quotation details and client info side by side
            yPosition += 20;
            DrawQuotationDetails(gfx, quotation, leftMargin, rightMargin, ref yPosition);
            
            // Validity notice
            yPosition += 20;
            DrawValidityNotice(gfx, quotation, leftMargin, pageWidth, ref yPosition);
            
            // Items table
            yPosition += 20;
            DrawQuotationItemsTable(gfx, quotation, leftMargin, pageWidth, ref yPosition);
            
            // Terms and conditions
            yPosition += 30;
            DrawTermsAndConditions(gfx, leftMargin, pageWidth, ref yPosition);
            
            // QR Code
            yPosition += 20;
            DrawQRCode(gfx, $"Quotation: {quotation.QuotationNumber}, Amount: ${quotation.TotalAmount:F2}", leftMargin, ref yPosition);
            
            // Footer
            DrawFooter(gfx, page, "We look forward to working with you!");
        }

        private void DrawHeader(XGraphics gfx, string documentType, double leftMargin, double rightMargin, ref double yPosition)
        {
            // Company logo area (placeholder)
            var logoRect = new XRect(leftMargin, yPosition, 100, 40);
            gfx.DrawRectangle(_grayPen, _lightGrayBrush, logoRect);
            gfx.DrawString("EVote", _headerFont, _blueBrush, logoRect, XStringFormats.Center);
            
            // Document title
            gfx.DrawString(documentType, _titleFont, _blueBrush, rightMargin - 150, yPosition + 25, XStringFormats.TopRight);
            
            yPosition += 50;
            
            // Separator line
            gfx.DrawLine(_grayPen, leftMargin, yPosition, rightMargin, yPosition);
        }

        private void DrawCompanyInfo(XGraphics gfx, double leftMargin, ref double yPosition)
        {
            gfx.DrawString("EVote Solutions", _headerFont, _blackBrush, leftMargin, yPosition);
            yPosition += 20;
            
            gfx.DrawString("Electronic Voting Platform", _normalFont, _grayBrush, leftMargin, yPosition);
            yPosition += 15;
            gfx.DrawString("Email: info@evote.com", _normalFont, _grayBrush, leftMargin, yPosition);
            yPosition += 15;
            gfx.DrawString("Phone: +1-555-0123", _normalFont, _grayBrush, leftMargin, yPosition);
            yPosition += 15;
            gfx.DrawString("Website: www.evote.com", _normalFont, _grayBrush, leftMargin, yPosition);
        }

        private void DrawInvoiceDetails(XGraphics gfx, InvoiceDto invoice, double leftMargin, double rightMargin, ref double yPosition)
        {
            // Invoice details (left side)
            gfx.DrawString("Invoice Details:", _boldFont, _blackBrush, leftMargin, yPosition);
            yPosition += 20;
            
            gfx.DrawString($"Invoice #: {invoice.InvoiceNumber}", _normalFont, _blackBrush, leftMargin, yPosition);
            yPosition += 15;
            gfx.DrawString($"Date: {invoice.IssueDate:yyyy-MM-dd}", _normalFont, _blackBrush, leftMargin, yPosition);
            yPosition += 15;
            gfx.DrawString($"Due Date: {invoice.DueDate:yyyy-MM-dd}", _normalFont, _blackBrush, leftMargin, yPosition);
            yPosition += 15;
            
            // Status with color
            var statusColor = GetStatusColor(invoice.Status);
            gfx.DrawString($"Status: {invoice.Status}", _boldFont, statusColor, leftMargin, yPosition);
            
            // Client info (right side)
            double clientX = rightMargin - 200;
            double clientY = yPosition - 60;
            
            gfx.DrawString("Bill To:", _boldFont, _blackBrush, clientX, clientY);
            clientY += 20;
            gfx.DrawString(invoice.CompanyName, _boldFont, _blackBrush, clientX, clientY);
            clientY += 15;
            gfx.DrawString(invoice.BillingContactEmail ?? "N/A", _normalFont, _grayBrush, clientX, clientY);
            clientY += 15;
            gfx.DrawString(invoice.BillingAddress ?? "N/A", _normalFont, _grayBrush, clientX, clientY);
        }

        private void DrawQuotationDetails(XGraphics gfx, QuotationDto quotation, double leftMargin, double rightMargin, ref double yPosition)
        {
            // Quotation details (left side)
            gfx.DrawString("Quotation Details:", _boldFont, _blackBrush, leftMargin, yPosition);
            yPosition += 20;
            
            gfx.DrawString($"Quotation #: {quotation.QuotationNumber}", _normalFont, _blackBrush, leftMargin, yPosition);
            yPosition += 15;
            gfx.DrawString($"Date: {quotation.IssueDate:yyyy-MM-dd}", _normalFont, _blackBrush, leftMargin, yPosition);
            yPosition += 15;
            gfx.DrawString($"Valid Until: {quotation.ValidUntil:yyyy-MM-dd}", _normalFont, _blackBrush, leftMargin, yPosition);
            yPosition += 15;
            
            // Status with color
            var statusColor = GetStatusColor(quotation.Status);
            gfx.DrawString($"Status: {quotation.Status}", _boldFont, statusColor, leftMargin, yPosition);
            
            // Client info (right side)
            double clientX = rightMargin - 200;
            double clientY = yPosition - 60;
            
            gfx.DrawString("Prepared For:", _boldFont, _blackBrush, clientX, clientY);
            clientY += 20;
            gfx.DrawString(quotation.CompanyName, _boldFont, _blackBrush, clientX, clientY);
            clientY += 15;
            gfx.DrawString("Contact information not available", _normalFont, _grayBrush, clientX, clientY);
            clientY += 15;
            gfx.DrawString("Address not available", _normalFont, _grayBrush, clientX, clientY);
        }

        private void DrawValidityNotice(XGraphics gfx, QuotationDto quotation, double leftMargin, double pageWidth, ref double yPosition)
        {
            var noticeRect = new XRect(leftMargin, yPosition, pageWidth, 30);
            gfx.DrawRectangle(new XPen(XColor.FromArgb(255, 193, 7)), new XSolidBrush(XColor.FromArgb(255, 243, 205)), noticeRect);
            
            var noticeText = $"Important: This quotation is valid until {quotation.ValidUntil:MMMM dd, yyyy}. Prices may change after this date.";
            gfx.DrawString(noticeText, _normalFont, _blackBrush, noticeRect, XStringFormats.CenterLeft);
            
            yPosition += 35;
        }

        private void DrawInvoiceItemsTable(XGraphics gfx, InvoiceDto invoice, double leftMargin, double pageWidth, ref double yPosition)
        {
            // Table headers
            double[] columnWidths = { pageWidth * 0.5, pageWidth * 0.15, pageWidth * 0.175, pageWidth * 0.175 };
            string[] headers = { "Description", "Quantity", "Unit Price", "Total" };
            
            DrawTableHeader(gfx, headers, columnWidths, leftMargin, ref yPosition);
            
            // Table rows
            foreach (var item in invoice.Items)
            {
                string[] rowData = {
                    item.Description,
                    item.Quantity.ToString(),
                    $"${item.UnitPrice:F2}",
                    $"${item.TotalPrice:F2}"
                };
                DrawTableRow(gfx, rowData, columnWidths, leftMargin, ref yPosition);
            }
            
            // Totals section
            yPosition += 10;
            DrawInvoiceTotals(gfx, invoice, leftMargin, pageWidth, ref yPosition);
        }

        private void DrawQuotationItemsTable(XGraphics gfx, QuotationDto quotation, double leftMargin, double pageWidth, ref double yPosition)
        {
            // Table headers
            double[] columnWidths = { pageWidth * 0.5, pageWidth * 0.15, pageWidth * 0.175, pageWidth * 0.175 };
            string[] headers = { "Description", "Quantity", "Unit Price", "Total" };
            
            DrawTableHeader(gfx, headers, columnWidths, leftMargin, ref yPosition);
            
            // Table rows
            foreach (var item in quotation.Items)
            {
                string[] rowData = {
                    item.Description,
                    item.Quantity.ToString(),
                    $"${item.UnitPrice:F2}",
                    $"${item.TotalPrice:F2}"
                };
                DrawTableRow(gfx, rowData, columnWidths, leftMargin, ref yPosition);
            }
            
            // Totals section
            yPosition += 10;
            DrawQuotationTotals(gfx, quotation, leftMargin, pageWidth, ref yPosition);
        }

        private void DrawTableHeader(XGraphics gfx, string[] headers, double[] columnWidths, double leftMargin, ref double yPosition)
        {
            var headerRect = new XRect(leftMargin, yPosition, columnWidths.Sum(), 25);
            gfx.DrawRectangle(_blackPen, _lightGrayBrush, headerRect);
            
            double x = leftMargin;
            for (int i = 0; i < headers.Length; i++)
            {
                var cellRect = new XRect(x, yPosition, columnWidths[i], 25);
                gfx.DrawString(headers[i], _boldFont, _blackBrush, cellRect, XStringFormats.CenterLeft);
                gfx.DrawLine(_blackPen, x + columnWidths[i], yPosition, x + columnWidths[i], yPosition + 25);
                x += columnWidths[i];
            }
            
            yPosition += 25;
        }

        private void DrawTableRow(XGraphics gfx, string[] rowData, double[] columnWidths, double leftMargin, ref double yPosition)
        {
            double x = leftMargin;
            for (int i = 0; i < rowData.Length; i++)
            {
                var cellRect = new XRect(x, yPosition, columnWidths[i], 20);
                gfx.DrawRectangle(_grayPen, XBrushes.Transparent, cellRect);
                
                var alignment = i == 0 ? XStringFormats.CenterLeft : XStringFormats.CenterRight;
                gfx.DrawString(rowData[i], _normalFont, _blackBrush, cellRect, alignment);
                x += columnWidths[i];
            }
            
            yPosition += 20;
        }

        private void DrawInvoiceTotals(XGraphics gfx, InvoiceDto invoice, double leftMargin, double pageWidth, ref double yPosition)
        {
            double totalX = leftMargin + pageWidth * 0.65;
            double totalWidth = pageWidth * 0.35;
            
            // Subtotal
            DrawTotalLine(gfx, "Subtotal:", $"${invoice.SubTotal:F2}", totalX, totalWidth, ref yPosition, false);
            
            // Tax
            if (invoice.TaxAmount > 0)
            {
                DrawTotalLine(gfx, $"Tax ({invoice.TaxRate:F1}%):", $"${invoice.TaxAmount:F2}", totalX, totalWidth, ref yPosition, false);
            }
            
            // Total
            DrawTotalLine(gfx, "Total Amount:", $"${invoice.TotalAmount:F2}", totalX, totalWidth, ref yPosition, true);
        }

        private void DrawQuotationTotals(XGraphics gfx, QuotationDto quotation, double leftMargin, double pageWidth, ref double yPosition)
        {
            double totalX = leftMargin + pageWidth * 0.65;
            double totalWidth = pageWidth * 0.35;
            
            // Subtotal
            DrawTotalLine(gfx, "Subtotal:", $"${quotation.SubTotal:F2}", totalX, totalWidth, ref yPosition, false);
            
            // Tax
            if (quotation.TaxAmount > 0)
            {
                DrawTotalLine(gfx, $"Tax ({quotation.TaxRate:F1}%):", $"${quotation.TaxAmount:F2}", totalX, totalWidth, ref yPosition, false);
            }
            
            // Total
            DrawTotalLine(gfx, "Total Amount:", $"${quotation.TotalAmount:F2}", totalX, totalWidth, ref yPosition, true);
        }

        private void DrawTotalLine(XGraphics gfx, string label, string amount, double x, double width, ref double yPosition, bool isTotal)
        {
            var font = isTotal ? _boldFont : _normalFont;
            var brush = isTotal ? _blackBrush : _grayBrush;
            
            if (isTotal)
            {
                var totalRect = new XRect(x, yPosition, width, 25);
                gfx.DrawRectangle(_blackPen, _lightGrayBrush, totalRect);
            }
            
            gfx.DrawString(label, font, brush, x + 5, yPosition + (isTotal ? 15 : 12));
            gfx.DrawString(amount, font, brush, x + width - 5, yPosition + (isTotal ? 15 : 12), XStringFormats.TopRight);
            
            yPosition += isTotal ? 25 : 20;
        }

        private void DrawPaymentHistory(XGraphics gfx, IEnumerable<InvoicePaymentDto> payments, double leftMargin, double pageWidth, ref double yPosition)
        {
            gfx.DrawString("Payment History:", _boldFont, _blackBrush, leftMargin, yPosition);
            yPosition += 20;
            
            // Payment table headers
            double[] columnWidths = { pageWidth * 0.25, pageWidth * 0.25, pageWidth * 0.25, pageWidth * 0.25 };
            string[] headers = { "Date", "Amount", "Method", "Reference" };
            
            DrawTableHeader(gfx, headers, columnWidths, leftMargin, ref yPosition);
            
            // Payment rows
            foreach (var payment in payments)
            {
                string[] rowData = {
                    payment.PaymentDate.ToString("yyyy-MM-dd"),
                    $"${payment.Amount:F2}",
                    payment.PaymentMethod,
                    payment.PaymentReference ?? "N/A"
                };
                DrawTableRow(gfx, rowData, columnWidths, leftMargin, ref yPosition);
            }
        }

        private void DrawTermsAndConditions(XGraphics gfx, double leftMargin, double pageWidth, ref double yPosition)
        {
            gfx.DrawString("Terms and Conditions:", _boldFont, _blackBrush, leftMargin, yPosition);
            yPosition += 20;
            
            string[] terms = {
                "• This quotation is valid for 30 days from the date of issue.",
                "• Prices are subject to change without notice after the validity period.",
                "• Payment terms: Net 30 days from invoice date.",
                "• All services are subject to our standard terms and conditions."
            };
            
            foreach (var term in terms)
            {
                gfx.DrawString(term, _normalFont, _blackBrush, leftMargin, yPosition);
                yPosition += 15;
            }
        }

        private void DrawQRCode(XGraphics gfx, string text, double leftMargin, ref double yPosition)
        {
            try
            {
                using var qrGenerator = new QRCodeGenerator();
                var qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
                using var qrCode = new PngByteQRCode(qrCodeData);
                var qrCodeBytes = qrCode.GetGraphic(20);
                
                // Create XImage from byte array
                var qrImage = XImage.FromStream(() => new MemoryStream(qrCodeBytes));
                
                // Draw QR code
                var qrRect = new XRect(leftMargin, yPosition, 100, 100);
                gfx.DrawImage(qrImage, qrRect);
                
                // Add label
                gfx.DrawString("Scan for details", _smallFont, _grayBrush, leftMargin + 110, yPosition + 50);
                
                yPosition += 110;
            }
            catch
            {
                // If QR code generation fails, just add some space
                yPosition += 20;
            }
        }

        private void DrawFooter(XGraphics gfx, PdfPage page, string message)
        {
            double footerY = page.Height - 80;
            double centerX = page.Width / 2;
            
            // Separator line
            gfx.DrawLine(_grayPen, 50, footerY - 20, page.Width - 50, footerY - 20);
            
            // Footer message
            gfx.DrawString(message, _normalFont, _blueBrush, centerX, footerY, XStringFormats.TopCenter);
            
            // Generation timestamp
            var timestamp = $"Generated on {DateTime.Now:yyyy-MM-dd HH:mm}";
            gfx.DrawString(timestamp, _smallFont, _grayBrush, centerX, footerY + 20, XStringFormats.TopCenter);
        }

        private XBrush GetStatusColor(string status)
        {
            return status.ToLower() switch
            {
                "paid" => new XSolidBrush(XColor.FromArgb(40, 167, 69)),
                "pending" => new XSolidBrush(XColor.FromArgb(255, 193, 7)),
                "overdue" => new XSolidBrush(XColor.FromArgb(220, 53, 69)),
                "cancelled" => new XSolidBrush(XColor.FromArgb(108, 117, 125)),
                "approved" => new XSolidBrush(XColor.FromArgb(40, 167, 69)),
                "rejected" => new XSolidBrush(XColor.FromArgb(220, 53, 69)),
                "sent" => new XSolidBrush(XColor.FromArgb(23, 162, 184)),
                "draft" => new XSolidBrush(XColor.FromArgb(108, 117, 125)),
                _ => _blackBrush
            };
        }
    }
}