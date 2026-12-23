using WalletApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
 
namespace WalletApp.Domain.DataContracts
{
    public interface IAppDbContext
    {
        IQueryable<Project> Projects { get; }
        IQueryable<Account> Accounts { get; }
        IQueryable<Transaction> Transactions { get; }
        IQueryable<PaymentRequest> PaymentRequests { get; }
    }
}