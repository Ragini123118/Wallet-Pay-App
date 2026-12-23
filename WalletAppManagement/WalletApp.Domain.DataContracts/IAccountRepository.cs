using WalletApp.Domain.Entities;
 
namespace WalletApp.Domain.DataContracts;
 
public interface IAccountRepository : IRepository<Account>
{
    Task<IEnumerable<Account>> GetAccountsByProjectAsync(int projectId);
    Task<IEnumerable<Account>> GetAccountsByManagerAsync(string managerId);
    Task<Account?> GetAccountByNumberAsync(string accountNumber);
    Task<Account?> GetMasterAccountAsync(int projectId);
    Task<IEnumerable<Account>> GetActiveAccountsAsync();
    Task<IEnumerable<Account>> GetAccountsByProjectIdAsync(int projectId);
    Task<IEnumerable<Account>> GetAccountsByManagerIdAsync(string managerId);
}