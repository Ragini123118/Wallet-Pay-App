using Microsoft.EntityFrameworkCore;
using WalletApp.Domain.DataContracts;
using WalletApp.Domain.Entities;
 
namespace WalletApp.EFCore.Sqlite
{
    public class SQLiteTransactionRepository : SQLiteGenericRepository<Transaction>, ITransactionRepository
    {
        public SQLiteTransactionRepository(IAppDbContext context) : base(context)
        {
        }
 
        public async Task<IEnumerable<Transaction>> GetTransactionsByAccountAsync(int accountId)
        {
            return await _dbSet
                .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();
        }
 
        public async Task<IEnumerable<Transaction>> GetTransactionsByUserAsync(string userId)
        {
            return await _dbSet
                .Where(t => t.InitiatedByUserId == userId)
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();
        }
 
        public async Task<IEnumerable<Transaction>> GetTransactionsByTypeAsync(TransactionType type)
        {
            return await _dbSet
                .Where(t => t.Type == type)
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();
        }
 
        public async Task<IEnumerable<Transaction>> GetTransactionsByStatusAsync(TransactionStatus status)
        {
            return await _dbSet
                .Where(t => t.Status == status)
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();
        }
 
        public async Task<IEnumerable<Transaction>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Where(t => t.CreatedDate >= startDate && t.CreatedDate <= endDate)
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();
        }
 
        public async Task<IEnumerable<Transaction>> GetTransactionsByAccountIdAsync(int accountId)
        {
            return await _dbSet
                .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();
        }
 
        public async Task<IEnumerable<Transaction>> GetTransactionsByProjectIdAsync(int projectId)
        {
            return await _dbSet
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .Where(t => (t.FromAccount != null && t.FromAccount.ProjectId == projectId) ||
                           (t.ToAccount != null && t.ToAccount.ProjectId == projectId))
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();
        }
 
        public async Task<Transaction?> GetTransactionWithAccountsAsync(int transactionId)
        {
            return await _dbSet
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .Include(t => t.PaymentRequest)
                .FirstOrDefaultAsync(t => t.Id == transactionId);
        }
 
        public async Task<decimal> GetAccountBalanceAsync(int accountId)
        {
            var credits = await _dbSet
                .Where(t => t.ToAccountId == accountId && t.Status == TransactionStatus.Completed)
                .SumAsync(t => t.Amount);
 
            var debits = await _dbSet
                .Where(t => t.FromAccountId == accountId && t.Status == TransactionStatus.Completed)
                .SumAsync(t => t.Amount);
 
            return credits - debits;
        }
    }
}