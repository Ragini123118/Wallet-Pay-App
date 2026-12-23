using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WalletApp.Domain.DataContracts;
using WalletApp.Domain.ServiceContracts;
using WalletApp.Domain.ServiceContracts.Dto;
namespace WalletApp.API.Controllers
{
    [ApiController]
    [Route("api/payment-requests")]
    [Authorize]
    public class PaymentRequestsController : ControllerBase
    {
        private readonly IPaymentRequestService _paymentRequestService;
        private readonly ILogger<PaymentRequestsController> _logger;
       
        public PaymentRequestsController(
            IPaymentRequestService paymentRequestService,
            ILogger<PaymentRequestsController> logger)
        {
            _paymentRequestService = paymentRequestService;
            _logger = logger;
        }
       
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<PaymentRequestDto>>>> GetPaymentRequests()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var currentUserRole = GetCurrentUserRole();
                _logger.LogInformation("GetPaymentRequests called for user: {UserId} with role: {UserRole}", currentUserId, currentUserRole);
               
                if (string.IsNullOrEmpty(currentUserId))
                {
                    _logger.LogWarning("No user ID found in token");
                    return Unauthorized(new ApiResponse<List<PaymentRequestDto>>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var pagination = new PaginationRequest();
                var result = await _paymentRequestService.GetPaymentRequestsByAccessAsync(currentUserId, currentUserRole, pagination);
               
                if (result.Success)
                {
                    _logger.LogInformation("Successfully retrieved {Count} payment request summaries", result.Data?.Count ?? 0);
                   
                    // Convert summaries to full DTOs by fetching detailed data
                    var fullPaymentRequests = new List<PaymentRequestDto>();
                   
                    if (result.Data != null)
                    {
                        foreach (var summary in result.Data)
                        {
                            var detailResult = await _paymentRequestService.GetPaymentRequestByIdAsync(summary.Id, currentUserId);
                            if (detailResult.Success && detailResult.Data != null)
                            {
                                fullPaymentRequests.Add(detailResult.Data);
                            }
                        }
                    }
                   
                    var fullResult = new ApiResponse<List<PaymentRequestDto>>
                    {
                        Success = true,
                        Message = "Payment requests retrieved successfully",
                        Data = fullPaymentRequests
                    };
                   
                    _logger.LogInformation("Successfully converted {Count} payment requests to full DTOs", fullPaymentRequests.Count);
                    return Ok(fullResult);
                }
               
                _logger.LogWarning("Failed to retrieve payment requests: {Message}", result.Message);
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment requests");
                return StatusCode(500, new ApiResponse<List<PaymentRequestDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving payment requests"
                });
            }
        }
 
        [HttpGet("pending")]
        public async Task<ActionResult<ApiResponse<List<PaymentRequestDto>>>> GetPendingPaymentRequests()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<List<PaymentRequestDto>>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var pagination = new PaginationRequest();
                var result = await _paymentRequestService.GetPendingPaymentRequestsAsync(currentUserId, pagination);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving pending payment requests");
                return StatusCode(500, new ApiResponse<List<PaymentRequestDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving pending payment requests"
                });
            }
        }
 
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<PaymentRequestDto>>> GetPaymentRequest(int id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<PaymentRequestDto>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var result = await _paymentRequestService.GetPaymentRequestByIdAsync(id, currentUserId);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return NotFound(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment request {PaymentRequestId}", id);
                return StatusCode(500, new ApiResponse<PaymentRequestDto>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the payment request"
                });
            }
        }
 
        [HttpPost]
        public async Task<ActionResult<ApiResponse<PaymentRequestDto>>> CreatePaymentRequest(PaymentRequestCreateDto createDto)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var currentUserName = GetCurrentUserName();
               
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<PaymentRequestDto>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                _logger.LogInformation("CreatePaymentRequest called by user {UserId} for amount {Amount}", currentUserId, createDto.Amount);
               
                var result = await _paymentRequestService.CreatePaymentRequestAsync(createDto, currentUserId, currentUserName);
               
                if (result.Success)
                {
                    return CreatedAtAction(nameof(GetPaymentRequest), new { id = result.Data?.Id }, result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment request");
                return StatusCode(500, new ApiResponse<PaymentRequestDto>
                {
                    Success = false,
                    Message = "An error occurred while creating the payment request"
                });
            }
        }
 
        [HttpPost("{id}/approve")]
        public async Task<ActionResult<ApiResponse<PaymentRequestDto>>> ApprovePaymentRequest(int id, PaymentRequestActionDto actionDto)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var currentUserName = GetCurrentUserName();
               
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<PaymentRequestDto>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var result = await _paymentRequestService.ApprovePaymentRequestAsync(id, actionDto, currentUserId, currentUserName);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving payment request {PaymentRequestId}", id);
                return StatusCode(500, new ApiResponse<PaymentRequestDto>
                {
                    Success = false,
                    Message = "An error occurred while approving the payment request"
                });
            }
        }
 
        [HttpPost("{id}/reject")]
        public async Task<ActionResult<ApiResponse<PaymentRequestDto>>> RejectPaymentRequest(int id, PaymentRequestActionDto actionDto)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var currentUserName = GetCurrentUserName();
               
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<PaymentRequestDto>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var result = await _paymentRequestService.RejectPaymentRequestAsync(id, actionDto, currentUserId, currentUserName);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rejecting payment request {PaymentRequestId}", id);
                return StatusCode(500, new ApiResponse<PaymentRequestDto>
                {
                    Success = false,
                    Message = "An error occurred while rejecting the payment request"
                });
            }
        }
 
        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
        }
       
        private string GetCurrentUserName()
        {
            return User.FindFirst(ClaimTypes.Name)?.Value ?? "";
        }
       
        private string GetCurrentUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? "";
        }
    }
}