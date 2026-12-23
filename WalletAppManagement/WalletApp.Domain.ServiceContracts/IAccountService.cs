using WalletApp.Domain.DataContracts;
using WalletApp.Domain.ServiceContracts.Dto;
 
namespace WalletApp.Domain.ServiceContracts
{
    public interface IAccountService
    {
        Task<ApiResponse<List<AccountSummaryDto>>> GetAccountsAsync(string currentUserId, PaginationRequest pagination);
        Task<ApiResponse<List<AccountSummaryDto>>> GetAllAccessibleAccountsAsync(string currentUserId, PaginationRequest pagination);
        Task<ApiResponse<AccountDto>> CreateAccountAsync(AccountCreateDto createDto, string currentUserId);
        Task<ApiResponse<AccountDto>> GetAccountByIdAsync(int accountId, string currentUserId);
        Task<ApiResponse<List<AccountDto>>> GetAccountsByProjectIdAsync(int projectId, string currentUserId);
        Task<ApiResponse<AccountDto>> UpdateAccountAsync(int accountId, AccountUpdateDto updateDto, string currentUserId);
        Task<ApiResponse> DeleteAccountAsync(int accountId, string currentUserId);
        Task<ApiResponse> ChangeAccountOwnerAsync(int accountId, ChangeAccountOwnerDto changeOwnerDto, string currentUserId);
        Task<ApiResponse<AccountDto>> GetMasterAccountByProjectIdAsync(int projectId, string currentUserId);
        Task<ApiResponse<List<AccountSummaryDto>>> GetUserManagedAccountsAsync(string currentUserId);
        Task<ApiResponse> ValidateAccountAccessAsync(int accountId, string userId, string requiredRole);
        Task<ApiResponse> CreateMissingMasterAccountsAsync();
    }
}