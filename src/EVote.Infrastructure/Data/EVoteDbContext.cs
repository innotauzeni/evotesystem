using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EVote.Core.Entities;

namespace EVote.Infrastructure.Data
{
    public class EVoteDbContext : IdentityDbContext<ApplicationUser>
    {
        public EVoteDbContext(DbContextOptions<EVoteDbContext> options) : base(options)
        {
        }

        public DbSet<Company> Companies { get; set; }
        public DbSet<Election> Elections { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Vote> Votes { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }
        public DbSet<InvoicePayment> InvoicePayments { get; set; }
        public DbSet<Quotation> Quotations { get; set; }
        public DbSet<QuotationItem> QuotationItems { get; set; }
        public DbSet<CompanyFolder> CompanyFolders { get; set; }
        public DbSet<CompanyFile> CompanyFiles { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure Company
            builder.Entity<Company>(entity =>
            {
                entity.HasIndex(e => e.Name).IsUnique();
                entity.HasIndex(e => e.Email);
            });

            // Configure Election
            builder.Entity<Election>(entity =>
            {
                entity.HasIndex(e => new { e.CompanyId, e.Title }).IsUnique();
                entity.HasOne(e => e.Company)
                      .WithMany(c => c.Elections)
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Candidate
            builder.Entity<Candidate>(entity =>
            {
                entity.HasIndex(e => new { e.ElectionId, e.Name }).IsUnique();
                entity.HasOne(e => e.Election)
                      .WithMany(c => c.Candidates)
                      .HasForeignKey(e => e.ElectionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Vote
            builder.Entity<Vote>(entity =>
            {
                entity.HasIndex(e => new { e.ElectionId, e.UserId }).IsUnique();
                entity.HasOne(e => e.Election)
                      .WithMany(v => v.Votes)
                      .HasForeignKey(e => e.ElectionId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Candidate)
                      .WithMany(v => v.Votes)
                      .HasForeignKey(e => e.CandidateId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.User)
                      .WithMany(v => v.Votes)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure ApplicationUser
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasOne(e => e.Company)
                      .WithMany(c => c.Users)
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure Invoice
            builder.Entity<Invoice>(entity =>
            {
                entity.HasIndex(e => e.InvoiceNumber).IsUnique();
                entity.HasOne(e => e.Company)
                      .WithMany()
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Quotation)
                      .WithMany()
                      .HasForeignKey(e => e.QuotationId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure InvoiceItem
            builder.Entity<InvoiceItem>(entity =>
            {
                entity.HasOne(e => e.Invoice)
                      .WithMany(i => i.Items)
                      .HasForeignKey(e => e.InvoiceId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure InvoicePayment
            builder.Entity<InvoicePayment>(entity =>
            {
                entity.HasOne(e => e.Invoice)
                      .WithMany(i => i.Payments)
                      .HasForeignKey(e => e.InvoiceId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Quotation
            builder.Entity<Quotation>(entity =>
            {
                entity.HasIndex(e => e.QuotationNumber).IsUnique();
                entity.HasOne(e => e.Company)
                      .WithMany()
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure QuotationItem
            builder.Entity<QuotationItem>(entity =>
            {
                entity.HasOne(e => e.Quotation)
                      .WithMany(q => q.Items)
                      .HasForeignKey(e => e.QuotationId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure CompanyFolder
            builder.Entity<CompanyFolder>(entity =>
            {
                entity.HasOne(e => e.Company)
                      .WithMany()
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.ParentFolder)
                      .WithMany(f => f.SubFolders)
                      .HasForeignKey(e => e.ParentFolderId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure CompanyFile
            builder.Entity<CompanyFile>(entity =>
            {
                entity.HasOne(e => e.Folder)
                      .WithMany(f => f.Files)
                      .HasForeignKey(e => e.FolderId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
