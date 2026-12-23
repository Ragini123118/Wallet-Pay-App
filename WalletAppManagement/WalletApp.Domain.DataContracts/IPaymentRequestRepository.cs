using WalletApp.Domain.Entities;
 
namespace WalletApp.Domain.DataContracts;
 
public interface IPaymentRequestRepository : IRepository<PaymentRequest>
{
    Task<IEnumerable<PaymentRequest>> GetPaymentRequestsByProjectAsync(int projectId);
    Task<IEnumerable<PaymentRequest>> GetPaymentRequestsByProjectIdAsync(int projectId);
    Task<IEnumerable<PaymentRequest>> GetPaymentRequestsByAccountIdAsync(int accountId);
    Task<IEnumerable<PaymentRequest>> GetPaymentRequestsByUserAsync(string userId);
    Task<IEnumerable<PaymentRequest>> GetPaymentRequestsByUserAccessAsync(string userId, string userRole);
    Task<IEnumerable<PaymentRequest>> GetPaymentRequestsByStatusAsync(PaymentRequestStatus status);
    Task<IEnumerable<PaymentRequest>> GetExpiredPaymentRequestsAsync();
    Task<IEnumerable<PaymentRequest>> GetPendingApprovalRequestsAsync();
    Task<IEnumerable<PaymentRequest>> GetPendingPaymentRequestsByApproverAsync(string approverId);
    Task<PaymentRequest?> GetPaymentRequestWithDetailsAsync(int paymentRequestId);
}