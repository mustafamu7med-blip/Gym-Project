using Gym_Project.Context;
using Gym_Project.Entites;
using Gym_Project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Linq.Expressions;

namespace Gym_Project.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly GymDbContext dbContext;

        public GenericRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Set<TEntity>().Add(entity);
            return await SaveAsync(ct);
        }
        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AnyAsync(exp, ct);
        }
        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? exp, CancellationToken ct = default)
        {
            return exp is null ? await dbContext.Set<TEntity>().CountAsync(ct) :
                await dbContext.Set<TEntity>().CountAsync(exp, ct);
        }
        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Set<TEntity>().Remove(entity);
            return await SaveAsync(ct);
        }
        public async Task<IEnumerable<TEntity>> GetAllAysnc(CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }
        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().FindAsync(id, ct);
        }
        public async Task<TEntity?> GetFirstOrDefault(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().FirstOrDefaultAsync(exp, ct);
        }
        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            return await SaveAsync(ct);
        }
        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
