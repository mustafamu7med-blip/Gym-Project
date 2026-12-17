using Gym_Project.Entites;
using System.Linq.Expressions;

namespace Gym_Project.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAysnc(CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(TEntity entity, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default);
        Task<TEntity?> GetFirstOrDefault(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct);
        Task<int> DeleteAsync(TEntity member, CancellationToken ct = default);
        Task<int> CountAsync(Expression<Func<TEntity, bool>>? exp, CancellationToken ct = default);
    }
}
