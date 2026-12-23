using WalletApp.Domain.DataContracts;
using WalletApp.Domain.ServiceContracts;
using WalletApp.Domain.Entities;
using Microsoft.Extensions.Logging;
using WalletApp.Domain.ServiceContracts.Dto;
 
namespace WalletApp.Domain.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IAppUnitOfWork _unitOfWork;
        private readonly ILogger<ProjectService> _logger;
 
        public ProjectService(IAppUnitOfWork unitOfWork, ILogger<ProjectService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
 
        public async Task<ApiResponse<ProjectDto>> CreateProjectAsync(ProjectCreateDto createDto, string currentUserId, string currentUserName)
        {
            try
            {
                // Validate dates
                if (createDto.EndDate <= createDto.StartDate)
                {
                    return new ApiResponse<ProjectDto>
                    {
                        Success = false,
                        Message = "End date must be after start date"
                    };
                }
 
                var project = new Project
                {
                    Name = createDto.Name,
                    Description = createDto.Description,
                    Budget = createDto.Budget,
                    StartDate = createDto.StartDate,
                    EndDate = createDto.EndDate,
                    ProjectAdminId = currentUserId,
                    ProjectAdminName = currentUserName,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                };
 
                await _unitOfWork.ProjectRepository.AddAsync(project);
                await _unitOfWork.SaveChangesAsync();
 
                // Create master account for the project
                var masterAccount = new Account
                {
                    AccountName = $"{project.Name} - Project Budget",
                    AccountNumber = $"MASTER-{project.Id:D6}",
                    ProjectId = project.Id,
                    AccountManagerId = currentUserId,
                    AccountManagerName = currentUserName,
                    Balance = project.Budget, // Set initial balance to project budget
                    IsMasterAccount = true,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                };
 
                await _unitOfWork.AccountRepository.AddAsync(masterAccount);
                await _unitOfWork.SaveChangesAsync();
 
                _logger.LogInformation("Created master account {AccountId} for project {ProjectId}", masterAccount.Id, project.Id);
 
                var projectDto = MapToProjectDto(project);
               
                return new ApiResponse<ProjectDto>
                {
                    Success = true,
                    Data = projectDto,
                    Message = "Project created successfully with master account"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating project");
                return new ApiResponse<ProjectDto>
                {
                    Success = false,
                    Message = "An error occurred while creating the project"
                };
            }
        }
 
        public async Task<ApiResponse<ProjectDto>> GetProjectByIdAsync(int projectId, string currentUserId)
        {
            try
            {
                var project = await _unitOfWork.ProjectRepository.GetProjectWithAccountsAsync(projectId);
               
                if (project == null)
                {
                    return new ApiResponse<ProjectDto>
                    {
                        Success = false,
                        Message = "Project not found"
                    };
                }
 
                // Check if user has access to this project
                if (project.ProjectAdminId != currentUserId)
                {
                    return new ApiResponse<ProjectDto>
                    {
                        Success = false,
                        Message = "Access denied"
                    };
                }
 
                var projectDto = MapToProjectDto(project);
               
                return new ApiResponse<ProjectDto>
                {
                    Success = true,
                    Data = projectDto,
                    Message = "Project retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving project {ProjectId}", projectId);
                return new ApiResponse<ProjectDto>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the project"
                };
            }
        }
 
        public async Task<ApiResponse<List<ProjectSummaryDto>>> GetProjectsAsync(string currentUserId, PaginationRequest pagination)
        {
            try
            {
                var projects = await _unitOfWork.ProjectRepository.GetProjectsByUserIdAsync(currentUserId, pagination);
               
                var projectSummaries = projects.Select(MapToProjectSummaryDto).ToList();
               
                return new ApiResponse<List<ProjectSummaryDto>>
                {
                    Success = true,
                    Data = projectSummaries,
                    Message = "Projects retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving projects for user {UserId}", currentUserId);
                return new ApiResponse<List<ProjectSummaryDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving projects"
                };
            }
        }
 
        public async Task<ApiResponse<ProjectDto>> UpdateProjectAsync(int projectId, ProjectUpdateDto updateDto, string currentUserId, string currentUserName)
        {
            try
            {
                var project = await _unitOfWork.ProjectRepository.GetByIdAsync(projectId);
               
                if (project == null)
                {
                    return new ApiResponse<ProjectDto>
                    {
                        Success = false,
                        Message = "Project not found"
                    };
                }
 
                // Check if user has access to update this project
                if (project.ProjectAdminId != currentUserId)
                {
                    return new ApiResponse<ProjectDto>
                    {
                        Success = false,
                        Message = "Access denied"
                    };
                }
 
                // Validate dates
                if (updateDto.EndDate <= updateDto.StartDate)
                {
                    return new ApiResponse<ProjectDto>
                    {
                        Success = false,
                        Message = "End date must be after start date"
                    };
                }
 
                // Update project properties
                project.Name = updateDto.Name;
                project.Description = updateDto.Description;
                project.Budget = updateDto.Budget;
                project.StartDate = updateDto.StartDate;
                project.EndDate = updateDto.EndDate;
                project.LastModifiedDate = DateTime.UtcNow;
                project.LastModifiedByUserId = currentUserId;
 
                await _unitOfWork.ProjectRepository.UpdateAsync(project);
                await _unitOfWork.SaveChangesAsync();
 
                var projectDto = MapToProjectDto(project);
               
                return new ApiResponse<ProjectDto>
                {
                    Success = true,
                    Data = projectDto,
                    Message = "Project updated successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating project {ProjectId}", projectId);
                return new ApiResponse<ProjectDto>
                {
                    Success = false,
                    Message = "An error occurred while updating the project"
                };
            }
        }
 
        public async Task<ApiResponse> DeleteProjectAsync(int projectId, string currentUserId)
        {
            try
            {
                var project = await _unitOfWork.ProjectRepository.GetByIdAsync(projectId);
               
                if (project == null)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Project not found"
                    };
                }
 
                // Check if user has access to delete this project
                if (project.ProjectAdminId != currentUserId)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Access denied"
                    };
                }
 
                // Check if project has non-master accounts or accounts with transactions
                var accounts = await _unitOfWork.AccountRepository.GetAccountsByProjectIdAsync(projectId);
                var nonMasterAccounts = accounts.Where(a => !a.IsMasterAccount).ToList();
               
                if (nonMasterAccounts.Any())
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Cannot delete project with existing team accounts. Please delete team accounts first."
                    };
                }
 
                // Check if master account has any transactions (indicating project activity)
                var masterAccount = accounts.FirstOrDefault(a => a.IsMasterAccount);
                if (masterAccount != null)
                {
                    var hasTransactions = await _unitOfWork.TransactionRepository.GetTransactionsByAccountAsync(masterAccount.Id);
                    if (hasTransactions.Any())
                    {
                        return new ApiResponse
                        {
                            Success = false,
                            Message = "Cannot delete project with transaction history."
                        };
                    }
                   
                    // Delete the master account first
                    await _unitOfWork.AccountRepository.DeleteAsync(masterAccount);
                }
 
                // Hard delete the project
                await _unitOfWork.ProjectRepository.DeleteAsync(project);
                await _unitOfWork.SaveChangesAsync();
               
                return new ApiResponse
                {
                    Success = true,
                    Message = "Project deleted successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting project {ProjectId}", projectId);
                return new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while deleting the project"
                };
            }
        }
 
        public async Task<ApiResponse<List<ProjectSummaryDto>>> GetUserProjectsAsync(string currentUserId)
        {
            try
            {
                var pagination = new PaginationRequest { Page = 1, PageSize = 100 }; // Get all projects
                var projects = await _unitOfWork.ProjectRepository.GetProjectsByUserIdAsync(currentUserId, pagination);
               
                var projectSummaries = projects.Select(MapToProjectSummaryDto).ToList();
               
                return new ApiResponse<List<ProjectSummaryDto>>
                {
                    Success = true,
                    Data = projectSummaries,
                    Message = "User projects retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user projects for {UserId}", currentUserId);
                return new ApiResponse<List<ProjectSummaryDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving user projects"
                };
            }
        }
 
        public async Task<ApiResponse> ValidateProjectAccessAsync(int projectId, string userId, string requiredRole)
        {
            try
            {
                var project = await _unitOfWork.ProjectRepository.GetByIdAsync(projectId);
               
                if (project == null)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Project not found"
                    };
                }
 
                // For ProjectAdmin role, check if user is the project admin
                if (requiredRole == "ProjectAdmin" && project.ProjectAdminId != userId)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "Access denied"
                    };
                }
 
                // For AccountManager role, check if user has any accounts in this project
                if (requiredRole == "AccountManager")
                {
                    var userAccounts = await _unitOfWork.AccountRepository.GetAccountsByManagerIdAsync(userId);
                    if (!userAccounts.Any(a => a.ProjectId == projectId))
                    {
                        return new ApiResponse
                        {
                            Success = false,
                            Message = "Access denied"
                        };
                    }
                }
 
                return new ApiResponse
                {
                    Success = true,
                    Message = "Access granted"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating project access for project {ProjectId} and user {UserId}", projectId, userId);
                return new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while validating access"
                };
            }
        }
 
        private ProjectDto MapToProjectDto(Project project)
        {
            // Get master account (project budget)
            var masterAccount = project.Accounts?.FirstOrDefault(a => a.IsMasterAccount);
           
            var teamAccounts = project.Accounts?.Where(a => !a.IsMasterAccount).ToList() ?? new List<Account>();
           
            // Calculate ALLOCATED: Money currently allocated to team accounts
            decimal allocatedAmount = teamAccounts.Sum(a => a.Balance);
           
            // Calculate SPENT: Money actually spent/withdrawn FROM team accounts
            decimal spentAmount = 0;
            foreach (var teamAccount in teamAccounts)
            {
                // Sum all outgoing transactions from team accounts (actual spending)
                var teamSpending = teamAccount.FromTransactions?
                    .Where(t => t.Status == TransactionStatus.Completed && t.Type == TransactionType.Withdrawal)
                    .Sum(t => t.Amount) ?? 0;
               
                spentAmount += teamSpending;
            }
           
            // Available Balance = Master Account Balance (should equal Budget - Allocated)
            var availableBalance = masterAccount?.Balance ?? 0;
           
            // If master account balance doesn't match expected calculation, use calculated value
            var expectedAvailableBalance = project.Budget - allocatedAmount;
            if (Math.Abs(availableBalance - expectedAvailableBalance) > 0.01m)
            {
                // Log discrepancy and use expected calculation
                availableBalance = expectedAvailableBalance;
            }
           
            var transactionCount = project.Accounts?.Sum(a =>
                (a.FromTransactions?.Count ?? 0) + (a.ToTransactions?.Count ?? 0)) ?? 0;
            var pendingRequestsCount = project.PaymentRequests?.Count(pr => pr.Status == PaymentRequestStatus.Pending) ?? 0;
           
            return new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Budget = project.Budget, // Original budget amount
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                ProjectAdminId = project.ProjectAdminId,
                ProjectAdminName = project.ProjectAdminName,
                OwnerEmail = "", // This would need to be populated from user data
                OwnerId = project.ProjectAdminId,
                IsActive = project.IsActive,
                CreatedDate = project.CreatedDate,
                LastModifiedDate = project.LastModifiedDate,
                AccountsCount = project.Accounts?.Count ?? 0,
                TotalBalance = availableBalance, // Available balance to allocate (Budget - Allocated)
                MasterAccountId = masterAccount?.Id ?? 0,
                TransactionCount = transactionCount,
                PendingRequests = pendingRequestsCount,
                Allocated = allocatedAmount, // Current money in team accounts
                Spent = spentAmount // Money withdrawn/spent by team accounts
            };
        }
 
        private ProjectSummaryDto MapToProjectSummaryDto(Project project)
        {
            return new ProjectSummaryDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Budget = project.Budget,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                ProjectAdminName = project.ProjectAdminName,
                OwnerEmail = "", // This would need to be populated from user data
                OwnerId = project.ProjectAdminId,
                AccountsCount = project.Accounts?.Count ?? 0,
                TotalBalance = project.Accounts?.Sum(a => a.Balance) ?? 0,
                CreatedDate = project.CreatedDate,
                IsActive = project.IsActive
            };
        }
    }
}