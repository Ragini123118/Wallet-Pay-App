using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WalletAuthApi.Models;
using Microsoft.AspNetCore.Identity;
 
namespace WalletAuthApi.Data;
 
public class WalletDbContext : IdentityDbContext<User>
{
    public WalletDbContext(DbContextOptions<WalletDbContext> options)
        : base(options)
    {
    }
     protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
           
           
            // Seed data
            SeedData(modelBuilder);
        }
       
        private static void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Roles with fixed dates and stamps to avoid model changes
            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = "a3729e37-97c4-4e7f-ab6c-f7d7a25f5080",
                    Name = RoleNames.ProjectAdmin,
                    NormalizedName = RoleNames.ProjectAdmin.ToUpperInvariant(),
                   
                    ConcurrencyStamp = "project-admin-stamp-2024"
                },
                new IdentityRole
                {
                    Id = "57976aef-ff04-4a4c-8702-9100faf02306",
                    Name = RoleNames.AccountManager,
                    NormalizedName = RoleNames.AccountManager.ToUpperInvariant(),
                       ConcurrencyStamp = "account-manager-stamp-2024"
                }
            );
        }
    public DbSet<User> User { get; set; }
 
}