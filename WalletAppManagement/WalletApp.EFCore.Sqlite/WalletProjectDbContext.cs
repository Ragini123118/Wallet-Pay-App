using Microsoft.EntityFrameworkCore;
using WalletApp.Domain.Entities;
using WalletApp.Domain.DataContracts;
 
namespace WalletApp.EFCore.Sqlite
{
    public class WalletProjectDbContext : DbContext, IAppDbContext
    {
        public WalletProjectDbContext(DbContextOptions<WalletProjectDbContext> options) : base(options)
        {
        }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<PaymentRequest> PaymentRequests { get; set; }
              // IAppDbContext implementation
        IQueryable<Project> IAppDbContext.Projects => Projects;
        IQueryable<Account> IAppDbContext.Accounts => Accounts;
        IQueryable<Transaction> IAppDbContext.Transactions => Transactions;
        IQueryable<PaymentRequest> IAppDbContext.PaymentRequests => PaymentRequests;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
 
            base.OnModelCreating(modelBuilder);
            // Additional configurations can be added here
            // Project configuration
            modelBuilder.Entity<Project>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Name);
 
                // Configure decimal precision for SQLite
                entity.Property(e => e.Budget)
                    .HasColumnType("DECIMAL(18,2)");
 
                entity.HasMany(e => e.Accounts)
                    .WithOne(e => e.Project)
                    .HasForeignKey(e => e.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);
 
                entity.HasMany(e => e.PaymentRequests)
                    .WithOne(e => e.Project)
                    .HasForeignKey(e => e.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
 
            // Account configuration
            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.AccountNumber).IsUnique();
                entity.HasIndex(e => new { e.ProjectId, e.IsMasterAccount });
 
                // Configure decimal precision for SQLite
                entity.Property(e => e.Balance)
                    .HasColumnType("DECIMAL(18,2)");
 
                entity.HasMany(e => e.FromTransactions)
                    .WithOne(e => e.FromAccount)
                    .HasForeignKey(e => e.FromAccountId)
                    .OnDelete(DeleteBehavior.NoAction);
 
                entity.HasMany(e => e.ToTransactions)
                    .WithOne(e => e.ToAccount)
                    .HasForeignKey(e => e.ToAccountId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
 
            // Transaction configuration
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.CreatedDate);
                entity.HasIndex(e => e.InitiatedByUserId);
 
                // Configure decimal precision for SQLite
                entity.Property(e => e.Amount)
                    .HasColumnType("DECIMAL(18,2)");
 
                entity.HasOne(e => e.PaymentRequest)
                    .WithMany(e => e.Transactions)
                    .HasForeignKey(e => e.PaymentRequestId)
                    .OnDelete(DeleteBehavior.SetNull);
 
                // Convert enums to strings
                entity.Property(e => e.Type)
                    .HasConversion<string>();
 
                entity.Property(e => e.Status)
                    .HasConversion<string>();
            });
 
            // PaymentRequest configuration
            modelBuilder.Entity<PaymentRequest>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.CreatedDate);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.ExpiryDate);
 
                // Configure decimal precision for SQLite
                entity.Property(e => e.Amount)
                    .HasColumnType("DECIMAL(18,2)");
 
                // Configure foreign key relationships
                entity.HasOne(e => e.Project)
                    .WithMany(p => p.PaymentRequests)
                    .HasForeignKey(e => e.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);
 
                entity.HasOne(e => e.FromAccount)
                    .WithMany()
                    .HasForeignKey(e => e.FromAccountId)
                    .OnDelete(DeleteBehavior.NoAction);
 
                entity.HasOne(e => e.ToAccount)
                    .WithMany()
                    .HasForeignKey(e => e.ToAccountId)
                    .OnDelete(DeleteBehavior.NoAction);
 
                // Convert enum to string
                entity.Property(e => e.Status)
                    .HasConversion<string>();
            });
 
            // Add some constraints using new EF Core syntax
            modelBuilder.Entity<Account>()
                .ToTable(t => t.HasCheckConstraint("CK_Account_Balance", "Balance >= 0"));
 
            modelBuilder.Entity<Transaction>()
                .ToTable(t => t.HasCheckConstraint("CK_Transaction_Amount", "Amount > 0"));
 
            modelBuilder.Entity<PaymentRequest>()
                .ToTable(t => t.HasCheckConstraint("CK_PaymentRequest_Amount", "Amount > 0"));
        }
    }
}