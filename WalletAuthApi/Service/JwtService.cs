using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using WalletAuthApi.DTO;
using WalletAuthApi.Models;
using WalletAuthApi.Service;

namespace WalletAuthApi.Service
{
    public class JwtService : IJwtService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly ILogger<JwtService> _logger;
        private static readonly Dictionary<string, RefreshTokenInfo> _refreshTokens = new();

        public JwtService(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration, ILogger<JwtService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _logger = logger;
        }
        public async Task<LoginResponseDto?> AuthenticateAsync(LoginRequestDto loginRequest)
        {
            try
            {
                var user = await _userManager.FindByNameAsync(loginRequest.Username);

                if (user == null || !user.IsActive || !await _userManager.CheckPasswordAsync(user, loginRequest.Password))
                {
                    return null;
                }

                // Update last login
                user.LastLoginDate = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);

                var claims = await GetUserClaimsAsync(user);
                var token = GenerateJwtToken(user, claims);
                var refreshToken = GenerateRefreshToken();

                // Store refresh token
                _refreshTokens[refreshToken] = new RefreshTokenInfo
                {
                    UserId = user.Id,
                    ExpiryDate = DateTime.UtcNow.AddDays(7)
                };

                return new LoginResponseDto
                {
                    Token = token,
                    RefreshToken = refreshToken,
                    Expiration = DateTime.UtcNow.AddMinutes(GetJwtExpiryMinutes()),
                    User = await MapToUserDtoAsync(user)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during authentication");
                return null;
            }

        }
        public async Task<bool> RegisterAsync(RegisterRequestDto registerRequest)
        {
            try
            {
                // Check if user already exists
                var existingUser = await _userManager.FindByNameAsync(registerRequest.Username);
                if (existingUser != null)
                {
                    return false;
                }

                existingUser = await _userManager.FindByEmailAsync(registerRequest.Email);
                if (existingUser != null)
                {
                    return false;
                }

                // Check if role exists
                var roleExists = await _roleManager.RoleExistsAsync(registerRequest.Role);
                if (!roleExists)
                {
                    _logger.LogError("Role {RoleName} not found during registration", registerRequest.Role);
                    return false;
                }

                var user = new User
                {
                    UserName = registerRequest.Username,
                    Email = registerRequest.Email,
                    FirstName = registerRequest.FirstName,
                    LastName = registerRequest.LastName,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(user, registerRequest.Password);
                if (!result.Succeeded)
                {
                    _logger.LogError("Failed to create user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                    return false;
                }

                // Assign role to user
                var roleResult = await _userManager.AddToRoleAsync(user, registerRequest.Role);
                if (!roleResult.Succeeded)
                {
                    _logger.LogError("Failed to assign role to user: {Errors}", string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                    // Consider rolling back user creation here
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration");
                return false;
            }
        }


        public async Task<LoginResponseDto?> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                if (!_refreshTokens.TryGetValue(refreshToken, out var tokenInfo) ||
                    tokenInfo.ExpiryDate < DateTime.UtcNow)
                {
                    return null;
                }

                var user = await _userManager.FindByIdAsync(tokenInfo.UserId);

                if (user == null || !user.IsActive)
                {
                    return null;
                }

                var claims = await GetUserClaimsAsync(user);
                var newToken = GenerateJwtToken(user, claims);
                var newRefreshToken = GenerateRefreshToken();

                // Remove old refresh token and add new one
                _refreshTokens.Remove(refreshToken);
                _refreshTokens[newRefreshToken] = new RefreshTokenInfo
                {
                    UserId = user.Id,
                    ExpiryDate = DateTime.UtcNow.AddDays(7)
                };

                return new LoginResponseDto
                {
                    Token = newToken,
                    RefreshToken = newRefreshToken,
                    Expiration = DateTime.UtcNow.AddMinutes(GetJwtExpiryMinutes()),
                    User = await MapToUserDtoAsync(user)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during token refresh");
                return null;
            }
        }

        public async Task<bool> RevokeTokenAsync(string refreshToken)
        {
            await Task.CompletedTask;
            return _refreshTokens.Remove(refreshToken);
        }

        public string GenerateJwtToken(User user, List<Claim> claims)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(GetJwtSecret()));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: GetJwtIssuer(),
                audience: GetJwtAudience(),
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(GetJwtExpiryMinutes()),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        public async Task<List<Claim>> GetUserClaimsAsync(User user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Name, user.UserName ?? ""),
                new(ClaimTypes.Email, user.Email ?? ""),
                new("FirstName", user.FirstName),
                new("LastName", user.LastName)
            };

            // Add role claims
            var userRoles = await _userManager.GetRolesAsync(user);
            foreach (var role in userRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            return claims;
        }

        private async Task<UserDto> MapToUserDtoAsync(User user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            return new UserDto
            {
                Id = user.Id,
                Username = user.UserName ?? "",
                Email = user.Email ?? "",
                FirstName = user.FirstName,
                LastName = user.LastName,
                IsActive = user.IsActive,
                Roles = roles.ToList(),
                CreatedDate = user.CreatedDate,
                LastLoginDate = user.LastLoginDate
            };
        }

        private string GetJwtSecret()
        {
            return _configuration["Jwt:Secret"] ?? "YourSuperSecretKeyThatIsAtLeast32CharactersLongForSecurity!";
        }

        private string GetJwtIssuer()
        {
            return _configuration["Jwt:Issuer"] ?? "WalletAuthApi";
        }

        private string GetJwtAudience()
        {
            return _configuration["Jwt:Audience"] ?? "WalletAuthApi";
        }

        private int GetJwtExpiryMinutes()
        {
            return int.Parse(_configuration["Jwt:ExpiryMinutes"] ?? "60");
        }

        private class RefreshTokenInfo
        {
            public string UserId { get; set; }
            public DateTime ExpiryDate { get; set; }
        }

    }
}