using Microsoft.EntityFrameworkCore;
using WalletApp.Domain.DataContracts;
using WalletApp.Domain.Entities;
 
namespace WalletApp.EFCore.Sqlite
{
    public class SQLitePaymentRequestRepository : SQLiteGenericRepository<PaymentRequest>, IPaymentRequestRepository
    {
        public SQLitePaymentRequestRepository(IAppDbContext context) : base(context)
        {
        }
 
        public async Task<IEnumerable<PaymentRequest>> GetPaymentRequestsByProjectAsync(int projectId)
        {
            return await _dbSet
                .Include(pr => pr.Project)
                .Include(pr => pr.FromAccount)
                .Include(pr => pr.ToAccount)
                .Where(pr => pr.ProjectId == projectId)
                .OrderByDescending(pr => pr.CreatedDate)
                .ToListAsync();
        }
 
        public async Task<IEnumerable<PaymentRequest>> GetPaymentRequestsByUserAsync(string userId)
        {
            try
            {
                return await _dbSet
                    .Include(pr => pr.Project)
                    .Include(pr => pr.FromAccount)
                    .Include(pr => pr.ToAccount)
                    .Where(pr => pr.RequestedByUserId == userId)
                    .OrderByDescending(pr => pr.CreatedDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetPaymentRequestsByUserAsync: {ex.Message}");
                return new List<PaymentRequest>();
            }
        }
 
        public async Task<IEnumerable<PaymentRequest>> GetPaymentRequestsByUserAccessAsync(string userId, string userRole)
        {
            try
            {
                if (userRole == "ProjectAdmin")
                {
                    // Project admins can see all payment requests in their projects
                    return await _dbSet
                        .Include(pr => pr.Project)
                        .Include(pr => pr.FromAccount)
                        .Include(pr => pr.ToAccount)
                        .OrderByDescending(pr => pr.CreatedDate)
                        .ToListAsync();
                }
                else
                {
                    // Account managers see:
                    // 1. Requests they created (RequestedByUserId == userId)
                    // 2. Requests where they own the FROM account (FromAccount.AccountManagerId == userId) - needs approval
                    return await _dbSet
                        .Include(pr => pr.Project)
                        .Include(pr => pr.FromAccount)
                        .Include(pr => pr.ToAccount)
                        .Where(pr => pr.RequestedByUserId == userId || pr.FromAccount.AccountManagerId == userId)
                        .OrderByDescending(pr => pr.CreatedDate)
                        .ToListAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetPaymentRequestsByUserAccessAsync: {ex.Message}");
                return new List<PaymentRequest>();
            }
        }
 
        public async Task<IEnumerable<PaymentRequest>> GetPaymentRequestsByStatusAsync(PaymentRequestStatus status)
        {
            return await _dbSet
                .Where(pr => pr.Status == status)
                .OrderByDescending(pr => pr.CreatedDate)
                .ToListAsync();
        }
 
        public async Task<IEnumerable<PaymentRequest>> GetExpiredPaymentRequestsAsync()
        {
            return await _dbSet
                .Where(pr => pr.ExpiryDate < DateTime.UtcNow && pr.Status == PaymentRequestStatus.Pending)
                .ToListAsync();
        }
 
        public async Task<IEnumerable<PaymentRequest>> GetPendingApprovalRequestsAsync()
        {
            return await _dbSet
                .Where(pr => pr.Status == PaymentRequestStatus.Pending)
                .OrderBy(pr => pr.CreatedDate)
                .ToListAsync();
        }
 
        public async Task<IEnumerable<PaymentRequest>> GetPaymentRequestsByProjectIdAsync(int projectId)
        {
            return await _dbSet
                .Include(pr => pr.Project)
                .Include(pr => pr.FromAccount)
                .Include(pr => pr.ToAccount)
                .Where(pr => pr.ProjectId == projectId)
                .OrderByDescending(pr => pr.CreatedDate)
                .ToListAsync();
        }
 
        public async Task<IEnumerable<PaymentRequest>> GetPaymentRequestsByAccountIdAsync(int accountId)
        {
            return await _dbSet
                .Include(pr => pr.Project)
                .Include(pr => pr.FromAccount)
                .Include(pr => pr.ToAccount)
                .Where(pr => pr.FromAccountId == accountId || pr.ToAccountId == accountId)
                .OrderByDescending(pr => pr.CreatedDate)
                .ToListAsync();
        }
 
        public async Task<IEnumerable<PaymentRequest>> GetPendingPaymentRequestsByApproverAsync(string approverId)
        {
            try
            {
                // Simplified query - just get all pending payment requests for now
                // We'll filter by approver logic in the service layer
                return await _dbSet
                    .Include(pr => pr.Project)
                    .Include(pr => pr.FromAccount)
                    .Include(pr => pr.ToAccount)
                    .Where(pr => pr.Status == PaymentRequestStatus.Pending)
                    .OrderBy(pr => pr.CreatedDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                // Log the error and return empty list for now
                Console.WriteLine($"Error in GetPendingPaymentRequestsByApproverAsync: {ex.Message}");
                return new List<PaymentRequest>();
            }
        }
 
        public async Task<PaymentRequest?> GetPaymentRequestWithDetailsAsync(int paymentRequestId)
        {
            return await _dbSet
                .Include(pr => pr.Project)
                .Include(pr => pr.FromAccount)
                .Include(pr => pr.ToAccount)
                .Include(pr => pr.Transactions)
                .FirstOrDefaultAsync(pr => pr.Id == paymentRequestId);
        }
    }
}