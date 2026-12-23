using Microsoft.EntityFrameworkCore;
using WalletApp.Domain.DataContracts;
using WalletApp.Domain.Entities;
 
namespace WalletApp.EFCore.Sqlite
{
    public class SQLiteProjectRepository : SQLiteGenericRepository<Project>, IProjectRepository
    {
        public SQLiteProjectRepository(IAppDbContext context) : base(context)
        {
        }
 
        public async Task<IEnumerable<Project>> GetActiveProjectsAsync()
        {
            return await _dbSet.Where(p => p.IsActive).ToListAsync();
        }
 
        public async Task<Project?> GetProjectWithAccountsAsync(int projectId)
        {
            return await _dbSet
                .Include(p => p.Accounts)
                    .ThenInclude(a => a.FromTransactions)
                .Include(p => p.Accounts)
                    .ThenInclude(a => a.ToTransactions)
                .Include(p => p.PaymentRequests)
                .FirstOrDefaultAsync(p => p.Id == projectId);
        }
 
        public async Task<IEnumerable<Project>> GetProjectsByAdminAsync(string adminId)
        {
            return await _dbSet
                .Where(p => p.ProjectAdminId == adminId)
                .ToListAsync();
        }
 
        public async Task<IEnumerable<Project>> GetProjectsByUserIdAsync(string userId, PaginationRequest pagination)
        {
            // Return all projects (remove IsActive filtering for simplicity)
            var query = _dbSet.AsQueryable();
           
            // If userId is provided, filter by user (but allow empty for debug purposes)
            if (!string.IsNullOrEmpty(userId))
            {
                query = query.Where(p => p.ProjectAdminId == userId);
            }
 
            if (!string.IsNullOrEmpty(pagination.SearchTerm))
            {
                query = query.Where(p => p.Name.Contains(pagination.SearchTerm) ||
                                        p.Description.Contains(pagination.SearchTerm));
            }
 
            if (!string.IsNullOrEmpty(pagination.SortBy))
            {
                switch (pagination.SortBy.ToLower())
                {
                    case "name":
                        query = pagination.SortDescending ?
                            query.OrderByDescending(p => p.Name) :
                            query.OrderBy(p => p.Name);
                        break;
                    case "createdate":
                        query = pagination.SortDescending ?
                            query.OrderByDescending(p => p.CreatedDate) :
                            query.OrderBy(p => p.CreatedDate);
                        break;
                    case "budget":
                        query = pagination.SortDescending ?
                            query.OrderByDescending(p => p.Budget) :
                            query.OrderBy(p => p.Budget);
                        break;
                    default:
                        query = query.OrderByDescending(p => p.CreatedDate);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(p => p.CreatedDate);
            }
 
            return await query
                .Skip((pagination.Page - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();
        }
    }
}