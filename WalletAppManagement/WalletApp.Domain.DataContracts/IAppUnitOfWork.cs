using WalletApp.Domain.DataContracts;
 
namespace WalletApp.Domain.DataContracts;
 
public interface IAppUnitOfWork : IDisposable
{
    IProjectRepository ProjectRepository { get; }
    IAccountRepository AccountRepository { get; }
    ITransactionRepository TransactionRepository { get; }
    IPaymentRequestRepository PaymentRequestRepository { get; }
 
    Task<int> SaveChangesAsync();
}