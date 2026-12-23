using Microsoft.EntityFrameworkCore;
using WalletApp.Domain.DataContracts;
using WalletApp.Domain.Entities;
 
namespace WalletApp.EFCore.Sqlite
{
    public class SQLiteAccountRepository : SQLiteGenericRepository<Account>, IAccountRepository
    {
        public SQLiteAccountRepository(IAppDbContext context) : base(context)
        {
        }
 
        public async Task<IEnumerable<Account>> GetAccountsByProjectAsync(int projectId)
        {
            return await _dbSet
                .Where(a => a.ProjectId == projectId)
                .ToListAsync();
        }
 
        public async Task<IEnumerable<Account>> GetAccountsByManagerAsync(string managerId)
        {
            return await _dbSet
                .Where(a => a.AccountManagerId == managerId)
                .ToListAsync();
        }
 
        public async Task<Account?> GetAccountByNumberAsync(string accountNumber)
        {
            return await _dbSet
                .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);
        }
 
        public async Task<Account?> GetMasterAccountAsync(int projectId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(a => a.ProjectId == projectId && a.IsMasterAccount);
        }
 
        public async Task<IEnumerable<Account>> GetActiveAccountsAsync()
        {
            return await _dbSet
                .Where(a => a.IsActive)
                .ToListAsync();
        }
 
        public async Task<IEnumerable<Account>> GetAccountsByProjectIdAsync(int projectId)
        {
            return await _dbSet
                .Where(a => a.ProjectId == projectId)
                .ToListAsync();
        }
 
        public async Task<IEnumerable<Account>> GetAccountsByManagerIdAsync(string managerId)
        {
            return await _dbSet
                .Where(a => a.AccountManagerId == managerId)
                .ToListAsync();
        }
    }
}