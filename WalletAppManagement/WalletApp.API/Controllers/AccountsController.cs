using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WalletApp.Domain.DataContracts;
using WalletApp.Domain.ServiceContracts;
using WalletApp.Domain.ServiceContracts.Dto ;
namespace WalletApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly ILogger<AccountsController> _logger;
       
        public AccountsController(
            IAccountService accountService,
            ILogger<AccountsController> logger)
        {
            _accountService = accountService;
            _logger = logger;
        }
       
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<AccountSummaryDto>>>> GetAccounts()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<List<AccountSummaryDto>>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var pagination = new PaginationRequest();
                var result = await _accountService.GetAccountsAsync(currentUserId, pagination);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving accounts");
                return StatusCode(500, new ApiResponse<List<AccountSummaryDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving accounts"
                });
            }
        }
 
        [HttpGet("all-accessible")]
        public async Task<ActionResult<ApiResponse<List<AccountSummaryDto>>>> GetAllAccessibleAccounts()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<List<AccountSummaryDto>>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var pagination = new PaginationRequest();
                var result = await _accountService.GetAllAccessibleAccountsAsync(currentUserId, pagination);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all accessible accounts");
                return StatusCode(500, new ApiResponse<List<AccountSummaryDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving accounts"
                });
            }
        }
 
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<AccountDto>>> GetAccount(int id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<AccountDto>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var result = await _accountService.GetAccountByIdAsync(id, currentUserId);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return NotFound(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving account {AccountId}", id);
                return StatusCode(500, new ApiResponse<AccountDto>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the account"
                });
            }
        }
 
        [HttpGet("master/{projectId}")]
        public async Task<ActionResult<ApiResponse<AccountDto>>> GetMasterAccount(int projectId)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<AccountDto>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var result = await _accountService.GetMasterAccountByProjectIdAsync(projectId, currentUserId);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return NotFound(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving master account for project {ProjectId}", projectId);
                return StatusCode(500, new ApiResponse<AccountDto>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the master account"
                });
            }
        }
 
        [HttpGet("project/{projectId}")]
        public async Task<ActionResult<ApiResponse<List<AccountDto>>>> GetAccountsByProject(int projectId)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<List<AccountDto>>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var result = await _accountService.GetAccountsByProjectIdAsync(projectId, currentUserId);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving accounts for project {ProjectId}", projectId);
                return StatusCode(500, new ApiResponse<List<AccountDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving project accounts"
                });
            }
        }
 
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> DeleteAccount(int id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var result = await _accountService.DeleteAccountAsync(id, currentUserId);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting account {AccountId}", id);
                return StatusCode(500, new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while deleting the account"
                });
            }
        }
 
        [HttpPost]
        public async Task<ActionResult<ApiResponse<AccountDto>>> CreateAccount(AccountCreateDto createDto)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
               
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<AccountDto>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var result = await _accountService.CreateAccountAsync(createDto, currentUserId);
               
                if (result.Success)
                {
                    return CreatedAtAction(nameof(GetAccount), new { id = result.Data?.Id }, result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating account");
                return StatusCode(500, new ApiResponse<AccountDto>
                {
                    Success = false,
                    Message = "An error occurred while creating the account"
                });
            }
        }
 
        [HttpPost("create-missing-master-accounts")]
        public async Task<ActionResult<ApiResponse>> CreateMissingMasterAccounts()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
               
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
 
                var result = await _accountService.CreateMissingMasterAccountsAsync();
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating missing master accounts");
                return StatusCode(500, new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while creating missing master accounts"
                });
            }
        }
 
        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
        }
    }
}