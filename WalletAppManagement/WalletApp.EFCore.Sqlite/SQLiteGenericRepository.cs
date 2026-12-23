using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WalletApp.Domain.DataContracts;
 
namespace WalletApp.EFCore.Sqlite
{
    public class SQLiteGenericRepository<T> : IRepository<T> where T : class
    {
       protected readonly WalletProjectDbContext _context;
        protected readonly DbSet<T> _dbSet;
 
        public SQLiteGenericRepository(IAppDbContext context)
        {
            if (context is not WalletProjectDbContext)
                throw new ArgumentException("Invalid context type. Expected WalletProjectDbContext.");
            _context = (WalletProjectDbContext)context;
            _dbSet = _context.Set<T>();
        }
 
        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }
 
        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }
 
        public virtual async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }
 
        public virtual async Task UpdateAsync(T entity)
        {
            _dbSet.Attach(entity);
            (_context as DbContext)!.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }
 
        public virtual async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await Task.CompletedTask;
        }
 
        public virtual async Task<IEnumerable<T>> FindAsync(Func<T, bool> predicate)
        {
            var result = _dbSet.Where(predicate).ToList();
            return await Task.FromResult(result);
        }
     }
}