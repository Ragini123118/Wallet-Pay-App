using WalletApp.Domain.DataContracts;
using WalletApp.Domain.ServiceContracts;
using WalletApp.Domain.Entities;
using Microsoft.Extensions.Logging;
using WalletApp.Domain.ServiceContracts.Dto;

namespace WalletApp.Domain.Services
{
    public class PaymentRequestService : IPaymentRequestService
    {
        private readonly IAppUnitOfWork _unitOfWork;
        private readonly ILogger<PaymentRequestService> _logger;

        public PaymentRequestService(IAppUnitOfWork unitOfWork, ILogger<PaymentRequestService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ApiResponse<List<PaymentRequestSummaryDto>>> GetPaymentRequestsByAccessAsync(string currentUserId, string userRole, PaginationRequest pagination)
        {
            try
            {
                _logger.LogInformation("GetPaymentRequestsByAccessAsync called for user: {UserId} with role: {UserRole}", currentUserId, userRole);
                //This code needs to be updated to filter based on access rights 
                //  var paymentRequests = await _unitOfWork.PaymentRequestRepository.GetPaymentRequestsByUserAsync(currentUserId);
                //   _logger.LogInformation("Found {Count} payment requests for user {UserId}", paymentRequests.Count(), currentUserId);
              //new code to get payment requests based on user access
               var paymentRequests = await _unitOfWork.PaymentRequestRepository.GetPaymentRequestsByUserAccessAsync(currentUserId, userRole);
                _logger.LogInformation("Found {Count} payment requests for user {UserId} with role {UserRole}", paymentRequests.Count(), currentUserId, userRole);
                //new code ends here  
                var paymentRequestSummaries = paymentRequests.Select(MapToPaymentRequestSummaryDto).ToList();
                
                return new ApiResponse<List<PaymentRequestSummaryDto>>
                {
                    Success = true,
                    Data = paymentRequestSummaries,
                    Message = "Payment requests retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment requests for user {UserId}", currentUserId);
                return new ApiResponse<List<PaymentRequestSummaryDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving payment requests"
                };
            }
        }

        public async Task<ApiResponse<PaymentRequestDto>> GetPaymentRequestByIdAsync(int paymentRequestId, string currentUserId)
        {
            try
            {
                var paymentRequest = await _unitOfWork.PaymentRequestRepository.GetPaymentRequestWithDetailsAsync(paymentRequestId);
                
                if (paymentRequest == null)
                {
                    return new ApiResponse<PaymentRequestDto>
                    {
                        Success = false,
                        Message = "Payment request not found"
                    };
                }

                // Validate access - user must be the requester, approver, or project admin
                var hasAccess = paymentRequest.RequestedByUserId == currentUserId ||
                               paymentRequest.ApprovedByUserId == currentUserId ||
                               paymentRequest.FromAccount?.AccountManagerId == currentUserId ||
                               paymentRequest.ToAccount?.AccountManagerId == currentUserId ||
                               paymentRequest.Project?.ProjectAdminId == currentUserId;

                if (!hasAccess)
                {
                    return new ApiResponse<PaymentRequestDto>
                    {
                        Success = false,
                        Message = "Access denied"
                    };
                }

                var paymentRequestDto = MapToPaymentRequestDto(paymentRequest);
                
                return new ApiResponse<PaymentRequestDto>
                {
                    Success = true,
                    Data = paymentRequestDto,
                    Message = "Payment request retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment request {PaymentRequestId}", paymentRequestId);
                return new ApiResponse<PaymentRequestDto>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the payment request"
                };
            }
        }

        public async Task<ApiResponse<PaymentRequestDto>> CreatePaymentRequestAsync(PaymentRequestCreateDto createDto, string currentUserId, string currentUserName)
        {
            try
            {
                // Get the accounts to determine the project
                var fromAccount = await _unitOfWork.AccountRepository.GetByIdAsync(createDto.FromAccountId);
                var toAccount = await _unitOfWork.AccountRepository.GetByIdAsync(createDto.ToAccountId);

                if (fromAccount == null)
                {
                    return new ApiResponse<PaymentRequestDto>
                    {
                        Success = false,
                        Message = "Source account not found"
                    };
                }

                if (toAccount == null)
                {
                    return new ApiResponse<PaymentRequestDto>
                    {
                        Success = false,
                        Message = "Destination account not found"
                    };
                }

                // For simplicity, use the from account's project
                var projectId = fromAccount.ProjectId;

                var paymentRequest = new PaymentRequest
                {
                    ProjectId = projectId,
                    FromAccountId = createDto.FromAccountId,
                    ToAccountId = createDto.ToAccountId,
                    Amount = createDto.Amount,
                    Description = createDto.Description,
                    RequestedByUserId = currentUserId,
                    RequestedByUserName = currentUserName,
                    Status = PaymentRequestStatus.Pending,
                    CreatedDate = DateTime.UtcNow,
                    ExpiryDate = createDto.ExpiryDate ?? DateTime.UtcNow.AddDays(30)
                };

                await _unitOfWork.PaymentRequestRepository.AddAsync(paymentRequest);
                await _unitOfWork.SaveChangesAsync();

                // Reload with related data
                var savedPaymentRequest = await _unitOfWork.PaymentRequestRepository.GetPaymentRequestWithDetailsAsync(paymentRequest.Id);
                var paymentRequestDto = MapToPaymentRequestDto(savedPaymentRequest!);

                _logger.LogInformation("Payment request {PaymentRequestId} created by user {UserId}", paymentRequest.Id, currentUserId);

                return new ApiResponse<PaymentRequestDto>
                {
                    Success = true,
                    Data = paymentRequestDto,
                    Message = "Payment request created successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment request");
                return new ApiResponse<PaymentRequestDto>
                {
                    Success = false,
                    Message = "An error occurred while creating the payment request"
                };
            }
        }

        public async Task<ApiResponse<PaymentRequestDto>> ApprovePaymentRequestAsync(int paymentRequestId, PaymentRequestActionDto actionDto, string currentUserId, string currentUserName)
        {
            try
            {
                var paymentRequest = await _unitOfWork.PaymentRequestRepository.GetPaymentRequestWithDetailsAsync(paymentRequestId);
                
                if (paymentRequest == null)
                {
                    return new ApiResponse<PaymentRequestDto>
                    {
                        Success = false,
                        Message = "Payment request not found"
                    };
                }

                if (paymentRequest.Status != PaymentRequestStatus.Pending)
                {
                    return new ApiResponse<PaymentRequestDto>
                    {
                        Success = false,
                        Message = "Payment request is not in pending status"
                    };
                }

                // Validate user can approve this request
                var canApprove = paymentRequest.FromAccount?.AccountManagerId == currentUserId ||
                               paymentRequest.ToAccount?.AccountManagerId == currentUserId ||
                               paymentRequest.Project?.ProjectAdminId == currentUserId;

                if (!canApprove)
                {
                    return new ApiResponse<PaymentRequestDto>
                    {
                        Success = false,
                        Message = "You don't have permission to approve this payment request"
                    };
                }

                // Check sufficient balance in source account
                if (paymentRequest.FromAccount != null && paymentRequest.FromAccount.Balance < paymentRequest.Amount)
                {
                    return new ApiResponse<PaymentRequestDto>
                    {
                        Success = false,
                        Message = "Insufficient balance in source account"
                    };
                }

                // Process the transfer
                if (paymentRequest.FromAccount != null)
                {
                    paymentRequest.FromAccount.Balance -= paymentRequest.Amount;
                    await _unitOfWork.AccountRepository.UpdateAsync(paymentRequest.FromAccount);
                }

                if (paymentRequest.ToAccount != null)
                {
                    paymentRequest.ToAccount.Balance += paymentRequest.Amount;
                    await _unitOfWork.AccountRepository.UpdateAsync(paymentRequest.ToAccount);
                }

                // Update payment request
                paymentRequest.Status = PaymentRequestStatus.Approved;
                paymentRequest.ApprovedByUserId = currentUserId;
                paymentRequest.ApprovedByUserName = currentUserName;
                paymentRequest.ApprovedDate = DateTime.UtcNow;
                paymentRequest.ApprovalNotes = actionDto.Notes;

                await _unitOfWork.PaymentRequestRepository.UpdateAsync(paymentRequest);
                await _unitOfWork.SaveChangesAsync();

                var updatedPaymentRequest = await _unitOfWork.PaymentRequestRepository.GetPaymentRequestWithDetailsAsync(paymentRequestId);
                var paymentRequestDto = MapToPaymentRequestDto(updatedPaymentRequest!);

                _logger.LogInformation("Payment request {PaymentRequestId} approved by user {UserId}", paymentRequestId, currentUserId);

                return new ApiResponse<PaymentRequestDto>
                {
                    Success = true,
                    Data = paymentRequestDto,
                    Message = "Payment request approved successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving payment request {PaymentRequestId}", paymentRequestId);
                return new ApiResponse<PaymentRequestDto>
                {
                    Success = false,
                    Message = "An error occurred while approving the payment request"
                };
            }
        }

        public async Task<ApiResponse<PaymentRequestDto>> RejectPaymentRequestAsync(int paymentRequestId, PaymentRequestActionDto actionDto, string currentUserId, string currentUserName)
        {
            try
            {
                var paymentRequest = await _unitOfWork.PaymentRequestRepository.GetPaymentRequestWithDetailsAsync(paymentRequestId);
                
                if (paymentRequest == null)
                {
                    return new ApiResponse<PaymentRequestDto>
                    {
                        Success = false,
                        Message = "Payment request not found"
                    };
                }

                if (paymentRequest.Status != PaymentRequestStatus.Pending)
                {
                    return new ApiResponse<PaymentRequestDto>
                    {
                        Success = false,
                        Message = "Payment request is not in pending status"
                    };
                }

                // Validate user can reject this request (same logic as approve)
                var canReject = paymentRequest.FromAccount?.AccountManagerId == currentUserId ||
                              paymentRequest.ToAccount?.AccountManagerId == currentUserId ||
                              paymentRequest.Project?.ProjectAdminId == currentUserId;

                if (!canReject)
                {
                    return new ApiResponse<PaymentRequestDto>
                    {
                        Success = false,
                        Message = "You don't have permission to reject this payment request"
                    };
                }

                // Update payment request
                paymentRequest.Status = PaymentRequestStatus.Rejected;
                paymentRequest.ApprovedByUserId = currentUserId;
                paymentRequest.ApprovedByUserName = currentUserName;
                paymentRequest.ApprovedDate = DateTime.UtcNow;
                paymentRequest.RejectionNotes = actionDto.Notes;

                await _unitOfWork.PaymentRequestRepository.UpdateAsync(paymentRequest);
                await _unitOfWork.SaveChangesAsync();

                var updatedPaymentRequest = await _unitOfWork.PaymentRequestRepository.GetPaymentRequestWithDetailsAsync(paymentRequestId);
                var paymentRequestDto = MapToPaymentRequestDto(updatedPaymentRequest!);

                _logger.LogInformation("Payment request {PaymentRequestId} rejected by user {UserId}", paymentRequestId, currentUserId);

                return new ApiResponse<PaymentRequestDto>
                {
                    Success = true,
                    Data = paymentRequestDto,
                    Message = "Payment request rejected successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rejecting payment request {PaymentRequestId}", paymentRequestId);
                return new ApiResponse<PaymentRequestDto>
                {
                    Success = false,
                    Message = "An error occurred while rejecting the payment request"
                };
            }
        }

        public async Task<ApiResponse<List<PaymentRequestDto>>> GetPendingPaymentRequestsAsync(string currentUserId, PaginationRequest pagination)
        {
            try
            {
                var allRequests = await _unitOfWork.PaymentRequestRepository.GetPaymentRequestsByUserAsync(currentUserId);
                var pendingRequests = allRequests.Where(pr => pr.Status == PaymentRequestStatus.Pending).ToList();
                
                var paymentRequestDtos = pendingRequests.Select(MapToPaymentRequestDto).ToList();
                
                return new ApiResponse<List<PaymentRequestDto>>
                {
                    Success = true,
                    Data = paymentRequestDtos,
                    Message = "Pending payment requests retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving pending payment requests for user {UserId}", currentUserId);
                return new ApiResponse<List<PaymentRequestDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving pending payment requests"
                };
            }
        }

        private PaymentRequestSummaryDto MapToPaymentRequestSummaryDto(PaymentRequest paymentRequest)
        {
            return new PaymentRequestSummaryDto
            {
                Id = paymentRequest.Id,
                FromAccountName = paymentRequest.FromAccount?.AccountName ?? "Unknown",
                ToAccountName = paymentRequest.ToAccount?.AccountName ?? "Unknown",
                FromAccountManagerId = paymentRequest.FromAccount?.AccountManagerId ?? "",
                RequestedByUserId = paymentRequest.RequestedByUserId,
                Amount = paymentRequest.Amount,
                Status = paymentRequest.Status.ToString(),
                CreatedDate = paymentRequest.CreatedDate,
                ExpiryDate = paymentRequest.ExpiryDate,
                RequestedByUserName = paymentRequest.RequestedByUserName
            };
        }

        private PaymentRequestDto MapToPaymentRequestDto(PaymentRequest paymentRequest)
        {
            return new PaymentRequestDto
            {
                Id = paymentRequest.Id,
                ProjectId = paymentRequest.ProjectId,
                ProjectName = paymentRequest.Project?.Name ?? "",
                ProjectAdminId = paymentRequest.Project?.ProjectAdminId ?? "",
                FromAccountId = paymentRequest.FromAccountId,
                FromAccountName = paymentRequest.FromAccount?.AccountName ?? "Unknown",
                FromAccountManagerId = paymentRequest.FromAccount?.AccountManagerId ?? "",
                IsFromMasterAccount = paymentRequest.FromAccount?.IsMasterAccount ?? false,
                IsFromAccountActive = paymentRequest.FromAccount?.IsActive ?? false,
                ToAccountId = paymentRequest.ToAccountId,
                ToAccountName = paymentRequest.ToAccount?.AccountName ?? "Unknown",
                IsToAccountActive = paymentRequest.ToAccount?.IsActive ?? false,
                Amount = paymentRequest.Amount,
                Description = paymentRequest.Description,
                Status = paymentRequest.Status.ToString(),
                RequestedByUserId = paymentRequest.RequestedByUserId,
                RequestedByUserName = paymentRequest.RequestedByUserName,
                ApprovedByUserId = paymentRequest.ApprovedByUserId,
                ApprovedByUserName = paymentRequest.ApprovedByUserName,
                CreatedDate = paymentRequest.CreatedDate,
                ApprovedDate = paymentRequest.ApprovedDate,
                ExpiryDate = paymentRequest.ExpiryDate,
                ApprovalNotes = paymentRequest.ApprovalNotes,
                RejectionNotes = paymentRequest.RejectionNotes
            };
        }
    }
}