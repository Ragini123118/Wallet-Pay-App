using WalletApp.Domain.DataContracts;
using WalletApp.Domain.ServiceContracts;
using WalletApp.Domain.Entities;
using Microsoft.Extensions.Logging;
using WalletApp.Domain.ServiceContracts.Dto;
namespace WalletApp.Domain.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAppUnitOfWork _unitOfWork;
        //private readonly IAuthService _authService;
        private readonly ILogger<AccountService> _logger;
 
      //  public AccountService(IAppUnitOfWork unitOfWork, IAuthService authService, ILogger<AccountService> logger)
          public AccountService(IAppUnitOfWork unitOfWork, ILogger<AccountService> logger)
          {
            _unitOfWork = unitOfWork;
        //    _authService = authService;
            _logger = logger;
        }
 
        public async Task<ApiResponse<List<AccountSummaryDto>>> GetAccountsAsync(string currentUserId, PaginationRequest pagination)
        {
            try
            {
                var accounts = await _unitOfWork.AccountRepository.GetAccountsByManagerIdAsync(currentUserId);
               
                // Get unique project IDs and load project details
                var projectIds = accounts.Select(a => a.ProjectId).Distinct().ToList();
                var projects = new Dictionary<int, (string Name, string AdminId, string AdminName)>();
               
                foreach (var projectId in projectIds)
                {
                    var project = await _unitOfWork.ProjectRepository.GetByIdAsync(projectId);
                    if (project != null)
                    {
                        projects[projectId] = (project.Name, project.ProjectAdminId, project.ProjectAdminName);
                    }
                }
               
                var accountSummaries = accounts.Select(account =>
                {
                    var projectInfo = projects.GetValueOrDefault(account.ProjectId, ("Unknown Project", "", ""));
                    return MapToAccountSummaryDto(account, projectInfo.Item1, projectInfo.Item2, projectInfo.Item3);
                }).ToList();
               
                return new ApiResponse<List<AccountSummaryDto>>
                {
                    Success = true,
                    Data = accountSummaries,
                    Message = "Accounts retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving accounts for user {UserId}", currentUserId);
                return new ApiResponse<List<AccountSummaryDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving accounts"
                };
            }
        }
 
        // Get all accounts accessible to user for payment requests (includes accounts from all projects they have access to)
        public async Task<ApiResponse<List<AccountSummaryDto>>> GetAllAccessibleAccountsAsync(string currentUserId, PaginationRequest pagination)
        {
            try
            {
                _logger.LogInformation("GetAllAccessibleAccountsAsync called for user: {UserId}", currentUserId);
               
                // Get user's managed accounts first
                var userManagedAccounts = await _unitOfWork.AccountRepository.GetAccountsByManagerIdAsync(currentUserId);
                _logger.LogInformation("User manages {Count} accounts", userManagedAccounts.Count());
               
                // Get all projects the user has access to
                var projectIds = userManagedAccounts.Select(a => a.ProjectId).Distinct().ToList();
                _logger.LogInformation("User has access to projects: {ProjectIds}", string.Join(", ", projectIds));
               
                // Get ALL accounts from those projects
                var allAccessibleAccounts = new List<WalletApp.Domain.Entities.Account>();
                var projects = new Dictionary<int, (string Name, string AdminId, string AdminName)>();
               
                foreach (var projectId in projectIds)
                {
                    var project = await _unitOfWork.ProjectRepository.GetByIdAsync(projectId);
                    if (project != null)
                    {
                        projects[projectId] = (project.Name, project.ProjectAdminId, project.ProjectAdminName);
                       
                        // Get ALL accounts in this project (not just user's accounts)
                        var projectAccounts = await _unitOfWork.AccountRepository.GetAccountsByProjectIdAsync(projectId);
                        allAccessibleAccounts.AddRange(projectAccounts);
                        _logger.LogInformation("Project {ProjectId} has {Count} accounts", projectId, projectAccounts.Count());
                    }
                }
               
                _logger.LogInformation("Total accessible accounts: {Count}", allAccessibleAccounts.Count);
               
                var accountSummaries = allAccessibleAccounts.Select(account =>
                {
                    var projectInfo = projects.GetValueOrDefault(account.ProjectId, ("Unknown Project", "", ""));
                    return MapToAccountSummaryDto(account, projectInfo.Item1, projectInfo.Item2, projectInfo.Item3);
                }).ToList();
               
                return new ApiResponse<List<AccountSummaryDto>>
                {
                    Success = true,
                    Data = accountSummaries,
                    Message = "All accessible accounts retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all accessible accounts for user {UserId}", currentUserId);
                return new ApiResponse<List<AccountSummaryDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving accounts"
                };
            }
        }
 
        public async Task<ApiResponse<AccountDto>> CreateAccountAsync(AccountCreateDto createDto, string currentUserId)
        {
            try
            {
                // Validate project exists and user has access
                var project = await _unitOfWork.ProjectRepository.GetByIdAsync(createDto.ProjectId);
                if (project == null)
                {
                    return new ApiResponse<AccountDto>
                    {
                        Success = false,
                        Message = "Project not found"
                    };
                }
 
                // Get user info for account manager name if not provided
                var accountManagerName = createDto.AccountManagerName;
                if (string.IsNullOrEmpty(accountManagerName))
                {
                    /*  var userResponse = await _authService.GetUserByIdAsync(createDto.AccountManagerId, "");
                     accountManagerName = userResponse?.Success == true && userResponse.Data != null
                         ? $"{userResponse.Data.FirstName} {userResponse.Data.LastName}".Trim()
                         : "Unknown User"; */
                    accountManagerName = "Unknown User";
                }
               
                // Generate unique account number
                var accountNumber = await GenerateAccountNumberAsync(createDto.ProjectId);
 
                var account = new Account
                {
                    AccountName = createDto.AccountName,
                    AccountNumber = accountNumber,
                    ProjectId = createDto.ProjectId,
                    AccountManagerId = createDto.AccountManagerId, // Use from DTO, not currentUserId
                    AccountManagerName = accountManagerName, // Use from DTO or fetched name
                    Balance = createDto.InitialBalance,
                    IsMasterAccount = createDto.IsMasterAccount,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                };
 
                await _unitOfWork.AccountRepository.AddAsync(account);
                await _unitOfWork.SaveChangesAsync();
 
                var accountDto = MapToAccountDto(account, project.Name, project.ProjectAdminId, project.ProjectAdminName);
               
                return new ApiResponse<AccountDto>
                {
                    Success = true,
                    Data = accountDto,
                    Message = "Account created successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating account");
                return new ApiResponse<AccountDto>
                {
                    Success = false,
                    Message = "An error occurred while creating the account"
                };
            }
        }
 
        public async Task<ApiResponse<AccountDto>> GetAccountByIdAsync(int accountId, string currentUserId)
        {
            try
            {
                var account = await _unitOfWork.AccountRepository.GetByIdAsync(accountId);
               
                if (account == null)
                {
                    return new ApiResponse<AccountDto>
                    {
                        Success = false,
                        Message = "Account not found"
                    };
                }
 
                // Check access: user must be account manager or project admin
                var project = await _unitOfWork.ProjectRepository.GetByIdAsync(account.ProjectId);
                if (account.AccountManagerId != currentUserId && project?.ProjectAdminId != currentUserId)
                {
                    return new ApiResponse<AccountDto>
                    {
                        Success = false,
                        Message = "Access denied"
                    };
                }
 
                var accountDto = MapToAccountDto(account, project?.Name ?? "", project?.ProjectAdminId ?? "", project?.ProjectAdminName ?? "");
               
                return new ApiResponse<AccountDto>
                {
                    Success = true,
                    Data = accountDto,
                    Message = "Account retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving account {AccountId}", accountId);
                return new ApiResponse<AccountDto>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the account"
                };
            }
        }
 
        public async Task<ApiResponse<List<AccountDto>>> GetAccountsByProjectIdAsync(int projectId, string currentUserId)
        {
            try
            {
                // Validate project access
                var project = await _unitOfWork.ProjectRepository.GetByIdAsync(projectId);
                if (project == null)
                {
                    return new ApiResponse<List<AccountDto>>
                    {
                        Success = false,
                        Message = "Project not found"
                    };
                }
 
                // Check if user has access to this project
                if (project.ProjectAdminId != currentUserId)
                {
                    // Check if user has accounts in this project
                    var userAccounts = await _unitOfWork.AccountRepository.GetAccountsByManagerIdAsync(currentUserId);
                    if (!userAccounts.Any(a => a.ProjectId == projectId))
                    {
                        return new ApiResponse<List<AccountDto>>
                        {
                            Success = false,
                            Message = "Access denied"
                        };
                    }
                }
 
                var accounts = await _unitOfWork.AccountRepository.GetAccountsByProjectIdAsync(projectId);
                var accountDtos = accounts.Select(a => MapToAccountDto(a, project.Name, project.ProjectAdminId, project.ProjectAdminName)).ToList();
               
                return new ApiResponse<List<AccountDto>>
                {
                    Success = true,
                    Data = accountDtos,
                    Message = "Project accounts retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving accounts for project {ProjectId}", projectId);
                return new ApiResponse<List<AccountDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving project accounts"
                };
            }
        }
 
        public async Task<ApiResponse<AccountDto>> UpdateAccountAsync(int accountId, AccountUpdateDto updateDto, string currentUserId)
        {
            try
            {
                var account = await _unitOfWork.AccountRepository.GetByIdAsync(accountId);
               
                if (account == null)
                {
                    return new ApiResponse<AccountDto>
                    {
                        Success = false,
                        Message = "Account not found"
                    };
                }
 
                // Check access: user must be account manager or project admin
                var project = await _unitOfWork.ProjectRepository.GetByIdAsync(account.ProjectId);
                if (account.AccountManagerId != currentUserId && project?.ProjectAdminId != currentUserId)
                {
                    return new ApiResponse<AccountDto>
                    {
                        Success = false,
                        Message = "Access denied"
                    };
                }
 
                // Update account properties
                account.AccountName = updateDto.AccountName;
                account.AccountManagerId = updateDto.AccountManagerId;
                account.AccountManagerName = updateDto.AccountManagerName;
                account.LastModifiedDate = DateTime.UtcNow;
                account.LastModifiedByUserId = currentUserId;
 
                await _unitOfWork.AccountRepository.UpdateAsync(account);
                await _unitOfWork.SaveChangesAsync();
 
                var accountDto = MapToAccountDto(account, project?.Name ?? "", project?.ProjectAdminId ?? "", project?.ProjectAdminName ?? "");
               
                return new ApiResponse<AccountDto>
                {
                    Success = true,
                    Data = accountDto,
                    Message = "Account updated successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating account {AccountId}", accountId);
                return new ApiResponse<AccountDto>
                {
                    Success = false,
                    Message = "An error occurred while updating the account"
                };
            }
        }
 
        public async Task<ApiResponse> DeleteAccountAsync(int accountId, string currentUserId)
        {
            try
            {
                var account = await _unitOfWork.AccountRepository.GetByIdAsync(accountId);
               
                if (account == null)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Account not found"
                    };
                }
 
                // Check access: Only the Project Owner (who created the project) can delete accounts
                // ProjectAdminId represents the project owner, not just any user with ProjectAdmin role
                var project = await _unitOfWork.ProjectRepository.GetByIdAsync(account.ProjectId);
                if (project?.ProjectAdminId != currentUserId)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Access denied. Only the project owner can delete accounts"
                    };
                }
 
                // Cannot delete master account
                if (account.IsMasterAccount)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Cannot delete master account (project budget)"
                    };
                }
 
                // Check if account has non-zero balance - offer to transfer to master account
                if (account.Balance > 0)
                {
                    // Get master account for this project
                    var masterAccount = await _unitOfWork.AccountRepository.GetMasterAccountAsync(account.ProjectId);
                    if (masterAccount == null)
                    {
                        return new ApiResponse
                        {
                            Success = false,
                            Message = $"Cannot delete account with balance ${account.Balance:F2}. No master account found to transfer balance to"
                        };
                    }
 
                    // Transfer balance to master account
                    var transferDescription = $"Balance transfer from deleted account {account.AccountName}";
                   
                    // Create a transaction record for the transfer
                    var transaction = new Transaction
                    {
                        Type = TransactionType.Transfer,
                        Amount = account.Balance,
                        Description = transferDescription,
                        FromAccountId = account.Id,
                        ToAccountId = masterAccount.Id,
                        Status = TransactionStatus.Completed,
                        CreatedDate = DateTime.UtcNow,
                        CompletedDate = DateTime.UtcNow,
                        InitiatedByUserId = currentUserId,
                        InitiatedByUserName = project?.ProjectAdminName ?? "System",
                        Reference = $"DELETE-TRANSFER-{account.Id}"
                    };
 
                    // Update account balances
                    masterAccount.Balance += account.Balance;
                    var transferredAmount = account.Balance;
                    account.Balance = 0;
 
                    // Save the transaction and update accounts
                    await _unitOfWork.TransactionRepository.AddAsync(transaction);
                    await _unitOfWork.AccountRepository.UpdateAsync(masterAccount);
 
                    _logger.LogInformation($"Transferred ${transferredAmount:F2} from account {account.AccountName} to master account before deletion");
                }
 
                // Check if account has pending transactions
                var transactions = await _unitOfWork.TransactionRepository.GetTransactionsByAccountIdAsync(accountId);
                var pendingTransactions = transactions.Where(t => t.Status == TransactionStatus.Pending);
                if (pendingTransactions.Any())
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Cannot delete account with pending transactions"
                    };
                }
 
                // Soft delete by setting IsActive to false
                account.IsActive = false;
                account.LastModifiedDate = DateTime.UtcNow;
                account.LastModifiedByUserId = currentUserId;
 
                await _unitOfWork.AccountRepository.UpdateAsync(account);
                await _unitOfWork.SaveChangesAsync();
               
                _logger.LogInformation("Account {AccountId} deleted by Project Admin {UserId}", accountId, currentUserId);
               
                var message = "Account deleted successfully";
                // Check if any balance was transferred
                var transferTransaction = await _unitOfWork.TransactionRepository.GetTransactionsByAccountIdAsync(accountId);
                var lastTransfer = transferTransaction
                    .Where(t => t.Type == TransactionType.Transfer && t.FromAccountId == accountId)
                    .OrderByDescending(t => t.CreatedDate)
                    .FirstOrDefault();
               
                if (lastTransfer != null && lastTransfer.CreatedDate > DateTime.UtcNow.AddMinutes(-1))
                {
                    message = $"Account deleted successfully. Balance of ${lastTransfer.Amount:F2} was transferred to project budget";
                }
               
                return new ApiResponse
                {
                    Success = true,
                    Message = message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting account {AccountId}", accountId);
                return new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while deleting the account"
                };
            }
        }
 
        public async Task<ApiResponse> ChangeAccountOwnerAsync(int accountId, ChangeAccountOwnerDto changeOwnerDto, string currentUserId)
        {
            try
            {
                var account = await _unitOfWork.AccountRepository.GetByIdAsync(accountId);
               
                if (account == null)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Account not found"
                    };
                }
 
                // Check access: user must be project admin
                var project = await _unitOfWork.ProjectRepository.GetByIdAsync(account.ProjectId);
                if (project?.ProjectAdminId != currentUserId)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Access denied"
                    };
                }
 
                // Update account ownership
                account.AccountManagerId = changeOwnerDto.NewAccountManagerId;
                account.AccountManagerName = changeOwnerDto.NewAccountManagerName;
                account.LastModifiedDate = DateTime.UtcNow;
                account.LastModifiedByUserId = currentUserId;
 
                await _unitOfWork.AccountRepository.UpdateAsync(account);
                await _unitOfWork.SaveChangesAsync();
               
                return new ApiResponse
                {
                    Success = true,
                    Message = "Account ownership changed successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing account ownership for {AccountId}", accountId);
                return new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while changing account ownership"
                };
            }
        }
 
        public async Task<ApiResponse<AccountDto>> GetMasterAccountByProjectIdAsync(int projectId, string currentUserId)
        {
            try
            {
                var masterAccount = await _unitOfWork.AccountRepository.GetMasterAccountAsync(projectId);
               
                if (masterAccount == null)
                {
                    return new ApiResponse<AccountDto>
                    {
                        Success = false,
                        Message = "Master account not found for this project"
                    };
                }
 
                // Check access
                var project = await _unitOfWork.ProjectRepository.GetByIdAsync(projectId);
                if (project?.ProjectAdminId != currentUserId && masterAccount.AccountManagerId != currentUserId)
                {
                    return new ApiResponse<AccountDto>
                    {
                        Success = false,
                        Message = "Access denied"
                    };
                }
 
                var accountDto = MapToAccountDto(masterAccount, project?.Name ?? "", project?.ProjectAdminId ?? "", project?.ProjectAdminName ?? "");
               
                return new ApiResponse<AccountDto>
                {
                    Success = true,
                    Data = accountDto,
                    Message = "Master account retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving master account for project {ProjectId}", projectId);
                return new ApiResponse<AccountDto>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the master account"
                };
            }
        }
 
        public async Task<ApiResponse<List<AccountSummaryDto>>> GetUserManagedAccountsAsync(string currentUserId)
        {
            try
            {
                var accounts = await _unitOfWork.AccountRepository.GetAccountsByManagerIdAsync(currentUserId);
               
                // Get unique project IDs and load project details
                var projectIds = accounts.Select(a => a.ProjectId).Distinct().ToList();
                var projects = new Dictionary<int, (string Name, string AdminId, string AdminName)>();
               
                foreach (var projectId in projectIds)
                {
                    var project = await _unitOfWork.ProjectRepository.GetByIdAsync(projectId);
                    if (project != null)
                    {
                        projects[projectId] = (project.Name, project.ProjectAdminId, project.ProjectAdminName);
                    }
                }
               
                var accountSummaries = accounts.Select(account =>
                {
                    var projectInfo = projects.GetValueOrDefault(account.ProjectId, ("Unknown Project", "", ""));
                    return MapToAccountSummaryDto(account, projectInfo.Item1, projectInfo.Item2, projectInfo.Item3);
                }).ToList();
               
                return new ApiResponse<List<AccountSummaryDto>>
                {
                    Success = true,
                    Data = accountSummaries,
                    Message = "User managed accounts retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user managed accounts for {UserId}", currentUserId);
                return new ApiResponse<List<AccountSummaryDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving user managed accounts"
                };
            }
        }
 
        public async Task<ApiResponse> ValidateAccountAccessAsync(int accountId, string userId, string requiredRole)
        {
            try
            {
                var account = await _unitOfWork.AccountRepository.GetByIdAsync(accountId);
               
                if (account == null)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Account not found"
                    };
                }
 
                var project = await _unitOfWork.ProjectRepository.GetByIdAsync(account.ProjectId);
               
                // For ProjectAdmin role, check if user is the project admin
                if (requiredRole == "ProjectAdmin" && project?.ProjectAdminId != userId)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Access denied"
                    };
                }
 
                // For AccountManager role, check if user is the account manager
                if (requiredRole == "AccountManager" && account.AccountManagerId != userId)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Access denied"
                    };
                }
 
                return new ApiResponse
                {
                    Success = true,
                    Message = "Access granted"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating account access for account {AccountId} and user {UserId}", accountId, userId);
                return new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while validating access"
                };
            }
        }
 
        private async Task<string> GenerateAccountNumberAsync(int projectId)
        {
            var accounts = await _unitOfWork.AccountRepository.GetAccountsByProjectIdAsync(projectId);
            var nextNumber = accounts.Count() + 1;
            return $"ACC-{projectId:D3}-{nextNumber:D3}";
        }
 
        private AccountDto MapToAccountDto(Account account, string projectName, string projectAdminId = "", string projectAdminName = "")
        {
            return new AccountDto
            {
                Id = account.Id,
                AccountName = account.AccountName,
                AccountNumber = account.AccountNumber,
                ProjectId = account.ProjectId,
                ProjectName = projectName,
                ProjectAdminId = projectAdminId,
                ProjectAdminName = projectAdminName,
                AccountManagerId = account.AccountManagerId,
                AccountManagerName = account.AccountManagerName,
                Balance = account.Balance,
                IsMasterAccount = account.IsMasterAccount,
                IsActive = account.IsActive,
                CreatedDate = account.CreatedDate,
                LastModifiedDate = account.LastModifiedDate
            };
        }
 
        private AccountSummaryDto MapToAccountSummaryDto(Account account, string projectName, string projectAdminId = "", string projectAdminName = "")
        {
            return new AccountSummaryDto
            {
                Id = account.Id,
                AccountName = account.AccountName,
                AccountNumber = account.AccountNumber,
                ProjectId = account.ProjectId,
                Balance = account.Balance,
                IsMasterAccount = account.IsMasterAccount,
                IsActive = account.IsActive,
                AccountManagerId = account.AccountManagerId, // Added missing field
                AccountManagerName = account.AccountManagerName,
                ProjectName = projectName,
                ProjectAdminId = projectAdminId,
                ProjectAdminName = projectAdminName,
                CreatedDate = account.CreatedDate
            };
        }
 
        public async Task<ApiResponse> CreateMissingMasterAccountsAsync()
        {
            try
            {
                // Get all projects
                var allProjects = await _unitOfWork.ProjectRepository.GetAllAsync();
                int createdCount = 0;
 
                foreach (var project in allProjects)
                {
                    // Check if project already has a master account
                    var existingMasterAccount = await _unitOfWork.AccountRepository.GetMasterAccountAsync(project.Id);
                   
                    if (existingMasterAccount == null)
                    {
                        // Create master account for this project
                        var masterAccount = new Account
                        {
                            AccountName = $"{project.Name} - Project Budget",
                            AccountNumber = $"MASTER-{project.Id:D6}",
                            ProjectId = project.Id,
                            AccountManagerId = project.ProjectAdminId,
                            AccountManagerName = project.ProjectAdminName,
                            Balance = project.Budget, // Set initial balance to project budget
                            IsMasterAccount = true,
                            IsActive = true,
                            CreatedDate = DateTime.UtcNow
                        };
 
                        await _unitOfWork.AccountRepository.AddAsync(masterAccount);
                        createdCount++;
                       
                        _logger.LogInformation("Created master account for project {ProjectId} - {ProjectName}", project.Id, project.Name);
                    }
                }
 
                if (createdCount > 0)
                {
                    await _unitOfWork.SaveChangesAsync();
                }
 
                return new ApiResponse
                {
                    Success = true,
                    Message = $"Created {createdCount} missing master accounts"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating missing master accounts");
                return new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while creating missing master accounts"
                };
            }
        }
    }
}