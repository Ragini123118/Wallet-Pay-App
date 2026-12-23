using WalletApp.Domain.Entities;
 
namespace WalletApp.Domain.DataContracts;
 
public interface IProjectRepository : IRepository<Project>
{
     Task<IEnumerable<Project>> GetActiveProjectsAsync();
    Task<Project?> GetProjectWithAccountsAsync(int projectId);
    Task<IEnumerable<Project>> GetProjectsByAdminAsync(string adminId);
    Task<IEnumerable<Project>> GetProjectsByUserIdAsync(string userId, PaginationRequest pagination);
 
}