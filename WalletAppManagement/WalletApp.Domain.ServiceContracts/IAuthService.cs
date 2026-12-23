using WalletApp.Domain.DataContracts;
using WalletApp.Domain.ServiceContracts.Dto;
 
namespace WalletApp.Domain.ServiceContracts
{
    public interface IAuthService
    {
        Task<ApiResponse<UserInfo>> GetCurrentUserAsync(string token);
        Task<ApiResponse<UserInfo>> GetUserByIdAsync(string userId, string token);
        Task<ApiResponse> ValidateTokenAsync(string token);
        Task<ApiResponse> ValidateUserRoleAsync(string userId, string role, string token);
        Task<ApiResponse<List<UserInfo>>> GetUsersWithRoleAsync(string role, string token);
    }
}