using WalletApp.Domain.DataContracts;
using WalletApp.Domain.ServiceContracts.Dto;
 
namespace WalletApp.Domain.ServiceContracts
{
    public interface IPaymentRequestService
    {
        Task<ApiResponse<List<PaymentRequestSummaryDto>>> GetPaymentRequestsByAccessAsync(string currentUserId, string userRole, PaginationRequest pagination);
        Task<ApiResponse<PaymentRequestDto>> GetPaymentRequestByIdAsync(int paymentRequestId, string currentUserId);
        Task<ApiResponse<PaymentRequestDto>> CreatePaymentRequestAsync(PaymentRequestCreateDto createDto, string currentUserId, string currentUserName);
        Task<ApiResponse<PaymentRequestDto>> ApprovePaymentRequestAsync(int paymentRequestId, PaymentRequestActionDto actionDto, string currentUserId, string currentUserName);
        Task<ApiResponse<PaymentRequestDto>> RejectPaymentRequestAsync(int paymentRequestId, PaymentRequestActionDto actionDto, string currentUserId, string currentUserName);
        Task<ApiResponse<List<PaymentRequestDto>>> GetPendingPaymentRequestsAsync(string currentUserId, PaginationRequest pagination);
    }
}