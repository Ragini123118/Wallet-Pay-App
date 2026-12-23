using WalletApp.Domain.Entities;
 
namespace WalletApp.Domain.DataContracts;
 
public interface ITransactionRepository : IRepository<Transaction>
{
    Task<IEnumerable<Transaction>> GetTransactionsByAccountAsync(int accountId);
    Task<IEnumerable<Transaction>> GetTransactionsByAccountIdAsync(int accountId);
    Task<IEnumerable<Transaction>> GetTransactionsByUserAsync(string userId);
    Task<IEnumerable<Transaction>> GetTransactionsByProjectIdAsync(int projectId);
    Task<IEnumerable<Transaction>> GetTransactionsByTypeAsync(TransactionType type);
    Task<IEnumerable<Transaction>> GetTransactionsByStatusAsync(TransactionStatus status);
    Task<IEnumerable<Transaction>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<Transaction?> GetTransactionWithAccountsAsync(int transactionId);
    Task<decimal> GetAccountBalanceAsync(int accountId);
}