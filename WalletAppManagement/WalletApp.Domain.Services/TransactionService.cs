using WalletApp.Domain.DataContracts;
using WalletApp.Domain.ServiceContracts;
using WalletApp.Domain.Entities;
using Microsoft.Extensions.Logging;
using WalletApp.Domain.ServiceContracts.Dto;
namespace WalletApp.Domain.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly IAppUnitOfWork _unitOfWork;
        private readonly ILogger<TransactionService> _logger;
 
        public TransactionService(IAppUnitOfWork unitOfWork, ILogger<TransactionService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
 
        public async Task<ApiResponse<List<TransactionSummaryDto>>> GetTransactionsAsync(string currentUserId, PaginationRequest pagination)
        {
            try
            {
                _logger.LogInformation("GetTransactionsAsync called for user: {UserId}", currentUserId);
 
                var transactions = await _unitOfWork.TransactionRepository.GetTransactionsByUserAsync(currentUserId);
                _logger.LogInformation("Found {Count} transactions for user {UserId}", transactions.Count(), currentUserId);
 
                // Remove duplicates by keeping only unique transaction IDs
                var uniqueTransactions = transactions
                    .GroupBy(t => t.Id)
                    .Select(g => g.First())
                    .OrderByDescending(t => t.CreatedDate)
                    .ToList();
 
                var transactionSummaries = uniqueTransactions.Select(MapToTransactionSummaryDto).ToList();
 
                return new ApiResponse<List<TransactionSummaryDto>>
                {
                    Success = true,
                    Data = transactionSummaries,
                    Message = "Transactions retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transactions for user {UserId}", currentUserId);
                return new ApiResponse<List<TransactionSummaryDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving transactions"
                };
            }
        }
 
        public async Task<ApiResponse<TransactionDto>> CreateWithdrawalAsync(WithdrawRequestDto withdrawRequest, string currentUserId, string currentUserName)
        {
            try
            {
                var account = await _unitOfWork.AccountRepository.GetByIdAsync(withdrawRequest.AccountId);
                if (account == null)
                {
                    return new ApiResponse<TransactionDto>
                    {
                        Success = false,
                        Message = "Account not found"
                    };
                }
 
                // Check user has permission (account manager or project admin)
                if (account.AccountManagerId != currentUserId)
                {
                    var project = await _unitOfWork.ProjectRepository.GetByIdAsync(account.ProjectId);
                    if (project == null || project.ProjectAdminId != currentUserId)
                    {
                        return new ApiResponse<TransactionDto>
                        {
                            Success = false,
                            Message = "Access denied"
                        };
                    }
                }
 
                // Check sufficient balance
                if (account.Balance < withdrawRequest.Amount)
                {
                    return new ApiResponse<TransactionDto>
                    {
                        Success = false,
                        Message = "Insufficient balance"
                    };
                }
 
                var transaction = new Transaction
                {
                    FromAccountId = withdrawRequest.AccountId,
                    ToAccountId = null,
                    Amount = withdrawRequest.Amount,
                    Type = TransactionType.Withdrawal,
                    Description = withdrawRequest.Description,
                    Reference = withdrawRequest.Reference,
                    InitiatedByUserId = currentUserId,
                    InitiatedByUserName = currentUserName,
                    Status = TransactionStatus.Completed,
                    CreatedDate = DateTime.UtcNow,
                    CompletedDate = DateTime.UtcNow
                };
 
                // Update account balance
                account.Balance -= withdrawRequest.Amount;
                await _unitOfWork.AccountRepository.UpdateAsync(account);
 
                await _unitOfWork.TransactionRepository.AddAsync(transaction);
                await _unitOfWork.SaveChangesAsync();
 
                // Reload transaction with related data
                var savedTransaction = await _unitOfWork.TransactionRepository.GetTransactionWithAccountsAsync(transaction.Id);
                var transactionDto = MapToTransactionDto(savedTransaction!);
 
                _logger.LogInformation("Withdrawal transaction {TransactionId} created for account {AccountId}", transaction.Id, withdrawRequest.AccountId);
 
                return new ApiResponse<TransactionDto>
                {
                    Success = true,
                    Data = transactionDto,
                    Message = "Withdrawal completed successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating withdrawal for account {AccountId}", withdrawRequest.AccountId);
                return new ApiResponse<TransactionDto>
                {
                    Success = false,
                    Message = "An error occurred while processing the withdrawal"
                };
            }
        }
 
        public async Task<ApiResponse<TransactionDto>> CreateTransferAsync(TransferRequestDto transferRequest, string currentUserId, string currentUserName)
        {
            try
            {
                 // Validate that from and to accounts are different
                if (transferRequest.FromAccountId == transferRequest.ToAccountId)
                {
                    return new ApiResponse<TransactionDto>
                    {
                        Success = false,
                        Message = "Source and destination accounts cannot be the same"
                    };
                }
 
                var fromAccount = await _unitOfWork.AccountRepository.GetByIdAsync(transferRequest.FromAccountId);
                var toAccount = await _unitOfWork.AccountRepository.GetByIdAsync(transferRequest.ToAccountId);
 
                if (fromAccount == null)
                {
                    return new ApiResponse<TransactionDto>
                    {
                        Success = false,
                        Message = "Source account not found"
                    };
                }
 
                if (toAccount == null)
                {
                    return new ApiResponse<TransactionDto>
                    {
                        Success = false,
                        Message = "Destination account not found"
                    };
                }
 
                // Check user has permission on source account
                if (fromAccount.AccountManagerId != currentUserId)
                {
                    var project = await _unitOfWork.ProjectRepository.GetByIdAsync(fromAccount.ProjectId);
                    if (project == null || project.ProjectAdminId != currentUserId)
                    {
                        return new ApiResponse<TransactionDto>
                        {
                            Success = false,
                            Message = "Access denied for source account"
                        };
                    }
                }
 
                // Check sufficient balance
                if (fromAccount.Balance < transferRequest.Amount)
                {
                    return new ApiResponse<TransactionDto>
                    {
                        Success = false,
                        Message = "Insufficient balance in source account"
                    };
                }
 
                var transaction = new Transaction
                {
                    FromAccountId = transferRequest.FromAccountId,
                    ToAccountId = transferRequest.ToAccountId,
                    Amount = transferRequest.Amount,
                    Type = TransactionType.Transfer,
                    Description = transferRequest.Description,
                    Reference = transferRequest.Reference,
                    InitiatedByUserId = currentUserId,
                    InitiatedByUserName = currentUserName,
                    Status = TransactionStatus.Completed,
                    CreatedDate = DateTime.UtcNow,
                    CompletedDate = DateTime.UtcNow
                };
 
                // Update account balances
                fromAccount.Balance -= transferRequest.Amount;
                toAccount.Balance += transferRequest.Amount;
 
                await _unitOfWork.AccountRepository.UpdateAsync(fromAccount);
                await _unitOfWork.AccountRepository.UpdateAsync(toAccount);
 
                await _unitOfWork.TransactionRepository.AddAsync(transaction);
                await _unitOfWork.SaveChangesAsync();
 
                // Reload transaction with related data
                var savedTransaction = await _unitOfWork.TransactionRepository.GetTransactionWithAccountsAsync(transaction.Id);
                var transactionDto = MapToTransactionDto(savedTransaction!);
 
                _logger.LogInformation("Transfer transaction {TransactionId} created from account {FromAccountId} to {ToAccountId}",
                    transaction.Id, transferRequest.FromAccountId, transferRequest.ToAccountId);
 
                return new ApiResponse<TransactionDto>
                {
                    Success = true,
                    Data = transactionDto,
                    Message = "Transfer completed successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating transfer from account {FromAccountId} to {ToAccountId}",
                    transferRequest.FromAccountId, transferRequest.ToAccountId);
                return new ApiResponse<TransactionDto>
                {
                    Success = false,
                    Message = "An error occurred while processing the transfer"
                };
            }
        }
 
        private TransactionSummaryDto MapToTransactionSummaryDto(Transaction transaction)
        {
            return new TransactionSummaryDto
            {
                Id = transaction.Id,
                Type = transaction.Type.ToString(),
                Amount = transaction.Amount,
                Description = transaction.Description,
                Status = transaction.Status.ToString(),
                CreatedDate = transaction.CreatedDate,
                InitiatedByUserName = transaction.InitiatedByUserName
            };
        }
 
        private TransactionDto MapToTransactionDto(Transaction transaction)
        {
            return new TransactionDto
            {
                Id = transaction.Id,
                FromAccountId = transaction.FromAccountId,
                FromAccountName = transaction.FromAccount?.AccountName ?? "External",
                ToAccountId = transaction.ToAccountId,
                ToAccountName = transaction.ToAccount?.AccountName ?? "External",
                Amount = transaction.Amount,
                Type = transaction.Type.ToString(),
                Status = transaction.Status.ToString(),
                Description = transaction.Description,
                Reference = transaction.Reference,
                InitiatedByUserId = transaction.InitiatedByUserId,
                InitiatedByUserName = transaction.InitiatedByUserName,
                CreatedDate = transaction.CreatedDate,
                CompletedDate = transaction.CompletedDate,
                Notes = transaction.Notes
            };
        }
        //Eg of Testing
       /*  public int Add(int a, int b)
        {
            return a + b;
        }
         public async Task<decimal> CheckAccountChange (int accountid)
        {
            //this external dependency
            //external depandency should be replaced with mocked object _unitOfwork
           var result = await _unitOfWork.TransactionRepository.GetAccountBalanceAsync(accountid);
            return  result;
        } */
    }
}