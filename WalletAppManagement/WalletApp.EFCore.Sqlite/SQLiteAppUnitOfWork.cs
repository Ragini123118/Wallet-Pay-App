using System;
using System.Threading.Tasks;
using WalletApp.Domain.DataContracts;
 
namespace WalletApp.EFCore.Sqlite
{
    public class SQLiteAppUnitOfWork : IAppUnitOfWork
    {
        private readonly WalletProjectDbContext _context;
        private bool _disposed;
 
        public SQLiteAppUnitOfWork(WalletProjectDbContext context)
        {
            _context = context;
            ProjectRepository = new SQLiteProjectRepository(_context);
            AccountRepository = new SQLiteAccountRepository(_context);
            TransactionRepository = new SQLiteTransactionRepository(_context);
            PaymentRequestRepository = new SQLitePaymentRequestRepository(_context);
        }
 
        public IProjectRepository ProjectRepository { get; private set; }
        public IAccountRepository AccountRepository { get; private set; }
        public ITransactionRepository TransactionRepository { get; private set; }
        public IPaymentRequestRepository PaymentRequestRepository { get; private set; }
 
        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
 
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
                _disposed = true;
            }
        }
 
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}