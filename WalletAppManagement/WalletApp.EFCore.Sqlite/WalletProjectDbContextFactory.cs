using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
 
namespace WalletApp.EFCore.Sqlite
{
    public class WalletProjectDbContextFactory : IDesignTimeDbContextFactory<WalletProjectDbContext>
    {
        public WalletProjectDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<WalletProjectDbContext>();
           
            // Use a default connection string for design-time
            optionsBuilder.UseSqlite("Data Source=WalletProject.db");
 
            return new WalletProjectDbContext(optionsBuilder.Options);
        }
    }
}