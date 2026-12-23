using System.Security.Claims;
using WalletAuthApi.DTO;
using WalletAuthApi.Models;
namespace WalletAuthApi.Service
{
    public interface IJwtService
    {
      Task<LoginResponseDto?> AuthenticateAsync(LoginRequestDto loginRequest);
      Task<bool> RegisterAsync(RegisterRequestDto registerRequest);
        Task<LoginResponseDto?> RefreshTokenAsync(string refreshToken);
        Task<bool> RevokeTokenAsync(string refreshToken);
        string GenerateJwtToken(User user, List<Claim> claims);
        string GenerateRefreshToken();
        Task<List<Claim>> GetUserClaimsAsync(User user);
    }
 
}