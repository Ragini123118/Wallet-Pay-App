using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WalletApp.Domain.DataContracts;
using WalletApp.Domain.ServiceContracts;
using WalletApp.Domain.ServiceContracts.Dto;
namespace WalletApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;
        private readonly ILogger<TransactionsController> _logger;
       
        public TransactionsController(
            ITransactionService transactionService,
            ILogger<TransactionsController> logger)
        {
            _transactionService = transactionService;
            _logger = logger;
        }
       
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<TransactionSummaryDto>>>> GetTransactions()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<List<TransactionSummaryDto>>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var pagination = new PaginationRequest();
                var result = await _transactionService.GetTransactionsAsync(currentUserId, pagination);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transactions");
                return StatusCode(500, new ApiResponse<List<TransactionSummaryDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving transactions"
                });
            }
        }
 
        [HttpPost("withdraw")]
        public async Task<ActionResult<ApiResponse<TransactionDto>>> CreateWithdrawal([FromBody] WithdrawRequestDto withdrawDto)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var currentUserName = GetCurrentUserName();
               
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<TransactionDto>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var result = await _transactionService.CreateWithdrawalAsync(withdrawDto, currentUserId, currentUserName);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating withdrawal");
                return StatusCode(500, new ApiResponse<TransactionDto>
                {
                    Success = false,
                    Message = "An error occurred while creating the withdrawal"
                });
            }
        }
 
        [HttpPost("transfer")]
        public async Task<ActionResult<ApiResponse<TransactionDto>>> CreateTransfer([FromBody] TransferRequestDto transferDto)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var currentUserName = GetCurrentUserName();
               
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<TransactionDto>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var result = await _transactionService.CreateTransferAsync(transferDto, currentUserId, currentUserName);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating transfer");
                return StatusCode(500, new ApiResponse<TransactionDto>
                {
                    Success = false,
                    Message = "An error occurred while creating the transfer"
                });
            }
        }
 
        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
        }

        private string GetCurrentUserName()
        {
            return User.FindFirst(ClaimTypes.Name)?.Value ?? User.FindFirst("preferred_username")?.Value ?? "Unknown User";
        }
        // public int Add(int a, int b)
        // {
        //     return a + b;
        // }
        //  public async Task<decimal> CheckAccountChange (int accountid)
        // {
        //    var result = await _unitOfWork.TransactionRepository.GetAccountBalanceAsync(accountid);
        //     return  result;
        // }
    }
}