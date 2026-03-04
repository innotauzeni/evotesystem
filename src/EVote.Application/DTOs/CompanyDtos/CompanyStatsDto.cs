namespace EVote.Application.DTOs.CompanyDtos
{
    public class CompanyStatsDto
    {
        public int TotalElections { get; set; }
        public int ActiveElections { get; set; }
        public int TotalCandidates { get; set; }
        public int TotalVotes { get; set; }
        public int TotalUsers { get; set; }
        public int TotalFolders { get; set; }
        public int TotalInvoices { get; set; }
        public int UnpaidInvoices { get; set; }
        public int TotalQuotations { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal PendingPayments { get; set; }
    }
}
