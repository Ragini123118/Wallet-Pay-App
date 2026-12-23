using WalletApp.Domain.DataContracts;
using WalletApp.Domain.ServiceContracts.Dto;
 
namespace WalletApp.Domain.ServiceContracts
{
    public interface IProjectService
    {
        Task<ApiResponse<ProjectDto>> CreateProjectAsync(ProjectCreateDto createDto, string currentUserId, string currentUserName);
        Task<ApiResponse<ProjectDto>> GetProjectByIdAsync(int projectId, string currentUserId);
        Task<ApiResponse<List<ProjectSummaryDto>>> GetProjectsAsync(string currentUserId, PaginationRequest pagination);
        Task<ApiResponse<ProjectDto>> UpdateProjectAsync(int projectId, ProjectUpdateDto updateDto, string currentUserId, string currentUserName);
        Task<ApiResponse> DeleteProjectAsync(int projectId, string currentUserId);
        Task<ApiResponse<List<ProjectSummaryDto>>> GetUserProjectsAsync(string currentUserId);
        Task<ApiResponse> ValidateProjectAccessAsync(int projectId, string userId, string requiredRole);
    }
}