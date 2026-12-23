using WalletApp.Domain.DataContracts;
using WalletApp.Domain.ServiceContracts.Dto;
 
namespace WalletApp.Domain.ServiceContracts
{
    public interface ITransactionService
    {
        Task<ApiResponse<List<TransactionSummaryDto>>> GetTransactionsAsync(string currentUserId, PaginationRequest pagination);
        Task<ApiResponse<TransactionDto>> CreateWithdrawalAsync(WithdrawRequestDto withdrawDto, string currentUserId, string currentUserName);
        Task<ApiResponse<TransactionDto>> CreateTransferAsync(TransferRequestDto transferDto, string currentUserId, string currentUserName);
    }
}