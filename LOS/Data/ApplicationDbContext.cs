using LOS.Models;
using Microsoft.EntityFrameworkCore;

namespace LOS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {

        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<KYCDocument> KYCDocuments { get; set; }
        public DbSet<CibilReport> CibilReports { get; set; }
        public DbSet<EligibilityResult> EligibilityResults { get; set; }
        public DbSet<ScoreCard> ScoreCards { get; set; }
        public DbSet<LoanDeals> LoanDeals { get; set; }
        public DbSet<DealReviews> DealReviews { get; set; }
        public DbSet<SanctionLetter> SanctionLetters { get; set; }
        public DbSet<Disbursement> Disbursements { get; set; }
        public DbSet<LoanType> LoanTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {

            builder.Entity<KYCDocument>(k =>
            {
                k.HasOne(x => x.Customer)
                .WithMany(x => x.KYCDocument)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<CibilReport>(c =>
            {
                c.HasOne(x => x.Customer)
                .WithMany(x => x.CibilReport)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<ScoreCard>(s =>
            {
                s.HasOne(x => x.Customer)
                .WithMany(x => x.ScoreCard)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<EligibilityResult>(e =>
            {
                e.HasOne(x => x.Customer)
                .WithMany(x => x.EligibilityResult)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<LoanDeals>(l =>
            {
                l.HasOne(x => x.Customer)
                .WithMany(x => x.LoanDeals)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<DealReviews>(d =>
            {
                d.HasOne(x => x.LoanDeals)
                .WithOne(x => x.DealReviews)
                .HasForeignKey<DealReviews>(x => x.LoanDealId)
                .OnDelete(DeleteBehavior.Cascade);

                d.HasOne(x => x.Officer)
                .WithMany(x => x.DealReviews)
                .HasForeignKey(x => x.OfficerId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<SanctionLetter>(s =>
            {
                s.HasOne(x => x.LoanDeals)
                .WithOne(x => x.SanctionLetter)
                .HasForeignKey<SanctionLetter>(x => x.LoanDealId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Disbursement>(d =>
            {
                d.HasOne(x => x.LoanDeals)
                .WithOne(x => x.Disbursement)
                .HasForeignKey<Disbursement>(x => x.LoanDealId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<LoanDeals>(l =>
            {
                l.HasOne(x => x.Customer)
                .WithMany(x => x.LoanDeals)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

                l.HasOne(x => x.LoanType)
                .WithMany(x => x.LoanDeals)
                .HasForeignKey(x => x.LoanTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}